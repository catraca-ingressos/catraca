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

## Padrões do Projeto

### 1.1 - Commits

Cada commit registra uma única mudança lógica, completa e que funciona sozinha e seguir a estrutura:

```
tipo: descrição
```

Sendo `tipo` um dos seguintes:

| Tipo       | Quando usar                                         |
| ---------- | --------------------------------------------------- |
| `feat`     | Nova funcionalidade                                 |
| `refactor` | Mudança de código sem alterar comportamento         |
| `fix`      | Correção de bug                                     |
| `chore`    | Tarefas de manutenção (build, dependências, config) |
| `docs`     | Alterações na documentação                          |

E `descrição` uma breve explicação, **em inglês**, do que foi feito.

Exemplos:

```
feat: add virtual queue endpoint
fix: prevent double booking on seat reservation
docs: add project standards to README
```

Os commits não devem ter Co-Author.

### 1.2 - Clean code

Todo o código é escrito **em inglês**: variáveis, funções, classes, arquivos,
tabelas, eventos e **rotas**. Os nomes do domínio seguem a coluna "No codigo"
do [glossário](docs/glossario.md).

- Nomes claros e objetivos, sem abreviações ou nomes genéricos: `reservation`, não `res` ou `data`.
- Funções começam com verbo (`ReserveSeat`) e booleanos leem como pergunta (`isExpired`).
- Rotas no plural e em kebab-case: `GET /events/{eventId}/seats`, não `/eventos/{id}/assentos`.

Comentários:

- Não comente o que o código já diz. Se precisa de comentário para entender,
  renomeie ou extraia uma função com nome melhor.
- Não deixe código comentado: o histórico fica no git.
- Não deixe `TODO` sem card no Jira (`// TODO CATRACA-123: ...`).
- Comentário só quando explica o **porquê** de algo que o código não consegue
  mostrar: uma decisão não óbvia, uma restrição externa, um workaround com link.

Detalhes e exemplos: [docs/padroes.md](docs/padroes.md).

## Time

Guilherme Verrone (PM / Tech Lead) · Yasmin Batista (Engenharia)
