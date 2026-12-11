# Glossario - Catraca

| Termo | Definicao | No codigo |
|---|---|---|
| Evento | Show ou jogo com data, local e mapa de assentos | Event |
| Setor | Grupo de assentos com o mesmo preco | Sector |
| Assento | Lugar numerado e unico dentro de um setor | Seat |
| Fila virtual | Ordem de chegada dos compradores antes de acessarem a compra | Queue |
| Vez | Momento em que o comprador sai da fila e pode comprar | Turn |
| Token de vez | Credencial temporaria que prova que e a vez do comprador | TurnToken |
| Reserva (hold) | Bloqueio temporario de um assento para um comprador. Ainda nao e uma venda | Reservation |
| TTL | Tempo de vida da reserva. Quando vence, o assento volta a ficar livre | ExpiresAt |
| Venda | Reserva confirmada com pagamento aprovado | Order |
| Ingresso | Comprovante de uma venda, com QR code, para um assento | Ticket |
| Overbooking | O mesmo assento vendido mais de uma vez. Nunca pode acontecer | - |
| Idempotencia | Repetir a mesma requisicao nao muda o resultado nem cobra duas vezes | IdempotencyKey |
| Outbox | Tabela onde o evento e gravado na mesma transacao da venda e depois publicado no Kafka | OutboxMessage |
| Saga | Sequencia de passos entre servicos em que cada falha tem uma compensacao, como liberar a reserva quando o pagamento e recusado | - |
| Rate limit | Limite de requisicoes por usuario ou por IP num intervalo de tempo | - |
| Lock distribuido | Trava compartilhada entre instancias, para que so uma altere um recurso por vez | - |
| Cambista | Quem compra para revender mais caro, muitas vezes com bots | - |
| Epico | Bloco grande da jornada, dividido em historias | tipo Epic no Jira |
| Historia | Algo que o usuario consegue fazer, com criterios de aceite | tipo Story no Jira |
| ADR | Registro curto de uma decisao de arquitetura: contexto, decisao e consequencias | docs/adr/ |
| RFC | Proposta de design escrita antes de implementar algo grande | docs/rfc/ |
