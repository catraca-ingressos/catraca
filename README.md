# Catraca

Venda de ingressos com alta concorrencia: fila virtual, reserva com
tempo limite e zero overbooking, mesmo com 50 mil pessoas no mesmo assento.
Projeto de estudo · 7/dez/2026 a 5/jan/2027

Arquitetura: quatro servicos .NET (Catalogo, Fila, Reservas, Pagamento).
Por que: docs/adr/0001-divisao-do-backend.md

## Como rodar

Em breve (M0).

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

## Time

Guilherme Verrone (PM / Tech Lead) · Yasmin Batista (Engenharia)
