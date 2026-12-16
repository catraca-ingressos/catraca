# Catraca

Venda de ingressos com alta concorrencia: fila virtual, reserva com
tempo limite e zero overbooking, mesmo com 50 mil pessoas no mesmo assento.
Projeto de estudo · 7/dez/2026 a 5/jan/2027

Arquitetura: quatro servicos .NET (Catalogo, Fila, Reservas, Pagamento).
Por que: docs/adr/0001-divisao-do-backend.md

## Como rodar

### Requisitos

- [.NET SDK](https://dotnet.microsoft.com/download) na versao do `global.json`
- [Docker](https://www.docker.com/products/docker-desktop/) com Docker Compose

### Subir as dependencias

Postgres, Redis e Kafka sobem com um comando, a partir da raiz do repositorio:

```bash
docker compose up -d --wait
```

O `--wait` so volta quando os tres estiverem saudaveis (healthcheck).

| Servico  | Porta local | Imagem               |
|----------|-------------|----------------------|
| Postgres | 5432        | postgres:17-alpine   |
| Redis    | 6379        | redis:7-alpine       |
| Kafka    | 9092        | apache/kafka:3.9.0   |

Para parar: `docker compose down`. Para parar e apagar os dados: `docker compose down -v`.

### Configuracao dos servicos

Os servicos .NET leem a conexao de variaveis de ambiente, sem nada fixo no codigo:

| Variavel                       | Valor local                                                                 |
|--------------------------------|-----------------------------------------------------------------------------|
| `ConnectionStrings__Postgres`  | `Host=localhost;Port=5432;Database=catraca;Username=catraca;Password=catraca_dev` |
| `ConnectionStrings__Redis`     | `localhost:6379`                                                            |
| `Kafka__BootstrapServers`      | `localhost:9092`                                                            |

Dentro da rede do compose, use `postgres:5432`, `redis:6379` e `kafka:29092`.

Os valores padrao funcionam sem configurar nada. Para mudar senha ou portas, copie
`.env.example` para `.env` (o `.env` nao e versionado). As senhas do repositorio
sao apenas de desenvolvimento local.

### Build e testes

```bash
dotnet build Catraca.slnx
dotnet test Catraca.slnx
```

## Time

Guilherme Verrone (PM / Tech Lead) · Yasmin Batista (Engenharia)
