# Padroes de codigo - Catraca

Valem para todo o monorepo: servicos .NET, frontend web, testes e infra.

## Clean code

### Idioma

- Todo o codigo e escrito em ingles: variaveis, funcoes, metodos, classes,
  interfaces, propriedades, enums, arquivos, pastas, tabelas, colunas e eventos.
- Rotas HTTP tambem sao em ingles, no plural e em kebab-case:
  `/events/{eventId}/seats`, `/reservations`, `/queue-positions`.
- Os nomes do dominio seguem a coluna "No codigo" do [glossario](glossario.md).
- Documentacao, ADRs, PRs e mensagens para o usuario final continuam em portugues.

### Nomes

- Nomes claros e objetivos: dizem o que a coisa e ou faz, sem precisar de comentario.
- Nada de abreviacoes ou nomes genericos: `reservation`, nao `res`, `r`, `data` ou `obj`.
- Funcoes e metodos comecam com verbo: `ReserveSeat`, `ExpireReservation`, `GetAvailableSeats`.
- Booleanos leem como pergunta: `isExpired`, `hasTurnToken`, `canPurchase`.
- Unidade no nome quando nao for obvia: `ttlInSeconds`, `timeoutMs`.

| Evite | Prefira |
|---|---|
| `var d = DateTime.UtcNow.AddMinutes(10);` | `var expiresAt = DateTime.UtcNow.AddMinutes(10);` |
| `Process(r)` | `ConfirmReservation(reservation)` |
| `flag` | `isSeatAvailable` |
| `GET /eventos/{id}/assentos` | `GET /events/{eventId}/seats` |

### Comentarios

- Nao comente o que o codigo ja diz. Se precisa de comentario para entender,
  renomeie ou extraia uma funcao com nome melhor.
- Nao deixe codigo comentado: o historico fica no git.
- Nao deixe `TODO` sem card no Jira (`// TODO CATRACA-123: ...`).
- Comentario so quando explica o **porque** de algo que o codigo nao consegue
  mostrar: uma decisao nao obvia, uma restricao externa, um workaround com link.

```csharp
// Evite
// verifica se a reserva expirou
if (r.Exp < DateTime.UtcNow) { ... }

// Prefira
if (reservation.IsExpired(now)) { ... }
```
