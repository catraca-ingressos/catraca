# Observabilidade

Traces, métricas e logs dos serviços do Catraca, para depurar e medir o teste de carga.

```
serviços .NET --OTLP--> otel-collector --> jaeger      (traces)
                                       \-> prometheus  (métricas) --> grafana (dashboard)
logs: console de cada serviço, em JSON, com trace_id
```

## Como subir

```bash
docker compose -f infra/observability/compose.yml up -d
```

Depois rode os serviços normalmente (`dotnet run` no projeto `*.Api`). O `launchSettings.json`
de cada um já aponta `OTEL_EXPORTER_OTLP_ENDPOINT` para `http://localhost:4317`.

| O quê      | Onde                                             |
| ---------- | ------------------------------------------------ |
| Jaeger     | http://localhost:16686                           |
| Prometheus | http://localhost:9090                            |
| Grafana    | http://localhost:3000 (dashboard "Catraca · HTTP") |

Para derrubar: `docker compose -f infra/observability/compose.yml down`.

## Como ver uma requisição passando por dois serviços

Com Catalogo e Reservas rodando:

```bash
curl http://localhost:5178/diagnostico/catalogo
```

O Reservas chama `GET /ping` no Catalogo. No Jaeger, escolha o serviço `Reservas.Api`: o trace
mostra o span do Reservas, a chamada HTTP e o span do Catalogo, todos com o mesmo trace id.
O mesmo `trace_id` aparece nos logs dos dois serviços:

```json
{"timestamp":"…","level":"Information","category":"Program","message":"Ping recebido no Catalogo","trace_id":"bc5f92e3…","span_id":"3f54f97c…"}
```

## Como os serviços são configurados

Tudo vem de `builder.AddObservabilidade()`, em `src/BuildingBlocks/BuildingBlocks/Observabilidade`.
Um teste de arquitetura falha se algum serviço deixar de chamar.

- **Traces:** requisições recebidas (ASP.NET Core) e feitas (HttpClient), com propagação W3C `traceparent`.
- **Métricas:** `http.server.request.duration`, `http.client.request.duration`, requisições ativas e runtime do .NET.
- **Logs:** formatter de console que escreve uma linha JSON por log, com `trace_id` e `span_id` no topo.

Variáveis aceitas (padrão do OpenTelemetry):

| Variável                      | Efeito                                                    |
| ----------------------------- | --------------------------------------------------------- |
| `OTEL_EXPORTER_OTLP_ENDPOINT` | Liga o envio de traces e métricas. Sem ela, nada é exportado. |
| `OTEL_SERVICE_NAME`           | Nome do serviço. Padrão: nome do projeto (`Reservas.Api`). |
| `OTEL_METRIC_EXPORT_INTERVAL` | Intervalo de envio das métricas em ms. Padrão aqui: 5000.  |

## Por que esta stack

- **Collector no meio:** os serviços só conhecem um endpoint OTLP. Trocar Jaeger por Tempo, ou
  mandar para outro lugar, muda só o `otel-collector.yaml`.
- **Jaeger:** um container, recebe OTLP direto e tem UI própria para procurar traces.
- **Prometheus raspando o Collector (5s):** resolução suficiente para enxergar picos do teste de carga.
