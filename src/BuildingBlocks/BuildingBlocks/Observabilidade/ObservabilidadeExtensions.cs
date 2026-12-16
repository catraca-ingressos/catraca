using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Console;

using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

namespace BuildingBlocks.Observabilidade;

public static class ObservabilidadeExtensions
{
    // Variaveis padrao do OpenTelemetry. Lidas do IConfiguration, entao valem como
    // variavel de ambiente, launchSettings ou appsettings.
    private const string ChaveNomeDoServico = "OTEL_SERVICE_NAME";
    private const string ChaveEndpointOtlp = "OTEL_EXPORTER_OTLP_ENDPOINT";
    private const string ChaveIntervaloDeMetricas = "OTEL_METRIC_EXPORT_INTERVAL";
    private const string IntervaloDeMetricasPadraoMs = "5000";

    /// <summary>
    /// Configura traces, metricas e logs do servico:
    /// - traces de requisicoes HTTP recebidas e feitas, com propagacao W3C (traceparent);
    /// - metricas de latencia e volume do ASP.NET Core, do HttpClient e do runtime;
    /// - logs no console em JSON, uma linha por evento, com trace_id e span_id.
    /// Traces e metricas so sao exportados (OTLP) quando OTEL_EXPORTER_OTLP_ENDPOINT esta definido.
    /// </summary>
    public static TBuilder AddObservabilidade<TBuilder>(this TBuilder builder)
        where TBuilder : IHostApplicationBuilder
    {
        var nomeDoServico = builder.Configuration[ChaveNomeDoServico] is { Length: > 0 } nome
            ? nome
            : builder.Environment.ApplicationName;

        builder.Logging.AddConsole();
        builder.Logging.AddConsoleFormatter<JsonComTraceConsoleFormatter, ConsoleFormatterOptions>();
        builder.Services.Configure<ConsoleLoggerOptions>(o => o.FormatterName = JsonComTraceConsoleFormatter.Nome);

        var otel = builder.Services.AddOpenTelemetry()
            .ConfigureResource(r => r.AddService(nomeDoServico))
            .WithTracing(tracing => tracing
                .AddSource(nomeDoServico)
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation())
            .WithMetrics(metrics => metrics
                .AddMeter(nomeDoServico)
                .AddAspNetCoreInstrumentation()
                .AddHttpClientInstrumentation()
                .AddRuntimeInstrumentation());

        if (!string.IsNullOrWhiteSpace(builder.Configuration[ChaveEndpointOtlp]))
        {
            // O padrao do SDK e 60s, grosso demais para acompanhar um teste de carga.
            if (string.IsNullOrWhiteSpace(builder.Configuration[ChaveIntervaloDeMetricas]))
                builder.Configuration[ChaveIntervaloDeMetricas] = IntervaloDeMetricasPadraoMs;

            otel.UseOtlpExporter();
        }

        return builder;
    }
}