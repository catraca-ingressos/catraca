using System.Diagnostics;
using System.Text.Json;

using BuildingBlocks.Observabilidade;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Logging.Console;

namespace BuildingBlocks.Tests.Observabilidade;

public class JsonComTraceConsoleFormatterTests
{
    [Fact]
    public void Log_dentro_de_um_span_sai_em_json_com_trace_id_e_span_id()
    {
        using var span = new Activity("teste").SetIdFormat(ActivityIdFormat.W3C).Start();

        var log = Formatar(logger => logger.LogInformation("Reserva {ReservaId} criada", 42));

        Assert.Equal(span.TraceId.ToHexString(), log.GetProperty("trace_id").GetString());
        Assert.Equal(span.SpanId.ToHexString(), log.GetProperty("span_id").GetString());
        Assert.Equal("Reserva 42 criada", log.GetProperty("message").GetString());
        Assert.Equal("Information", log.GetProperty("level").GetString());
        Assert.Equal("Teste.Categoria", log.GetProperty("category").GetString());
        Assert.Equal(42, log.GetProperty("attributes").GetProperty("ReservaId").GetInt32());
        Assert.False(log.GetProperty("attributes").TryGetProperty("{OriginalFormat}", out _));
    }

    [Fact]
    public void Log_fora_de_um_span_nao_tem_trace_id()
    {
        Assert.Null(Activity.Current);

        var log = Formatar(logger => logger.LogWarning("Sem requisicao em andamento"));

        Assert.False(log.TryGetProperty("trace_id", out _));
        Assert.False(log.TryGetProperty("span_id", out _));
    }

    [Fact]
    public void Excecao_continua_em_uma_unica_linha()
    {
        var saida = FormatarTexto(logger => logger.LogError(new InvalidOperationException("falhou\nem duas linhas"), "Erro ao reservar"));

        Assert.Single(saida.Split(Environment.NewLine, StringSplitOptions.RemoveEmptyEntries));
        using var json = JsonDocument.Parse(saida);
        Assert.Contains("falhou", json.RootElement.GetProperty("exception").GetString());
    }

    [Fact]
    public void Acentos_ficam_legiveis()
    {
        var saida = FormatarTexto(logger => logger.LogInformation("Sessão de pagamento iniciada"));

        Assert.Contains("Sessão de pagamento iniciada", saida);
    }

    private static JsonElement Formatar(Action<ILogger> logar) =>
        JsonDocument.Parse(FormatarTexto(logar)).RootElement.Clone();

    private static string FormatarTexto(Action<ILogger> logar)
    {
        using var saida = new StringWriter();
        logar(new LoggerDeTeste(new JsonComTraceConsoleFormatter(), saida));
        return saida.ToString();
    }

    // Repassa ao formatter exatamente o que o ConsoleLogger repassaria.
    private sealed class LoggerDeTeste(ConsoleFormatter formatter, TextWriter saida) : ILogger
    {
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> mensagem) =>
            formatter.Write(new LogEntry<TState>(logLevel, "Teste.Categoria", eventId, state, exception, mensagem), null, saida);

        public bool IsEnabled(LogLevel logLevel) => true;

        public IDisposable? BeginScope<TState>(TState state) where TState : notnull => null;
    }
}