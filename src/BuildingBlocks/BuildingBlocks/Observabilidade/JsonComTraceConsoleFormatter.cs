using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;

namespace BuildingBlocks.Observabilidade;

/// <summary>
/// Escreve cada log como uma linha JSON com trace_id e span_id no nivel de cima,
/// para filtrar os logs de uma requisicao pelo mesmo id que aparece no Jaeger.
/// O JsonConsoleFormatter padrao so expoe o trace dentro de "Scopes".
/// </summary>
public sealed class JsonComTraceConsoleFormatter() : ConsoleFormatter(Nome)
{
    public const string Nome = "json-com-trace";

    private const string ChaveDoTemplate = "{OriginalFormat}";

    // Mantem acentos legiveis no log (o encoder padrao escapa tudo que nao e ASCII).
    private static readonly JsonWriterOptions OpcoesDoWriter = new()
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public override void Write<TState>(
        in LogEntry<TState> logEntry,
        IExternalScopeProvider? scopeProvider,
        TextWriter textWriter)
    {
        var mensagem = logEntry.Formatter(logEntry.State, logEntry.Exception);
        if (string.IsNullOrEmpty(mensagem) && logEntry.Exception is null)
            return;

        var buffer = new ArrayBufferWriter<byte>();
        using (var json = new Utf8JsonWriter(buffer, OpcoesDoWriter))
        {
            json.WriteStartObject();
            json.WriteString("timestamp", DateTimeOffset.UtcNow);
            json.WriteString("level", logEntry.LogLevel.ToString());
            json.WriteString("category", logEntry.Category);
            json.WriteString("message", mensagem);

            // O ConsoleLogger formata na thread de quem logou, entao Activity.Current
            // e o span da requisicao em andamento.
            if (Activity.Current is { } activity)
            {
                json.WriteString("trace_id", activity.TraceId.ToHexString());
                json.WriteString("span_id", activity.SpanId.ToHexString());
            }

            if (logEntry.EventId.Id != 0)
                json.WriteNumber("event_id", logEntry.EventId.Id);

            if (logEntry.Exception is not null)
                json.WriteString("exception", logEntry.Exception.ToString());

            EscreverAtributos(json, logEntry.State);

            json.WriteEndObject();
        }

        textWriter.Write(Encoding.UTF8.GetString(buffer.WrittenSpan));
        textWriter.Write(Environment.NewLine);
    }

    private static void EscreverAtributos<TState>(Utf8JsonWriter json, TState state)
    {
        if (state is not IReadOnlyList<KeyValuePair<string, object?>> propriedades)
            return;

        var abriu = false;
        foreach (var (chave, valor) in propriedades)
        {
            if (chave == ChaveDoTemplate)
                continue;

            if (!abriu)
            {
                json.WriteStartObject("attributes");
                abriu = true;
            }

            json.WritePropertyName(chave);
            EscreverValor(json, valor);
        }

        if (abriu)
            json.WriteEndObject();
    }

    private static void EscreverValor(Utf8JsonWriter json, object? valor)
    {
        switch (valor)
        {
            case null: json.WriteNullValue(); break;
            case bool b: json.WriteBooleanValue(b); break;
            case int i: json.WriteNumberValue(i); break;
            case long l: json.WriteNumberValue(l); break;
            case double d when double.IsFinite(d): json.WriteNumberValue(d); break;
            case decimal m: json.WriteNumberValue(m); break;
            case DateTimeOffset dto: json.WriteStringValue(dto); break;
            case DateTime dt: json.WriteStringValue(dt); break;
            case Guid g: json.WriteStringValue(g); break;
            case IFormattable f: json.WriteStringValue(f.ToString(null, CultureInfo.InvariantCulture)); break;
            default: json.WriteStringValue(valor.ToString()); break;
        }
    }
}
