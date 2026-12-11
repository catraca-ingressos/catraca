# ADR-001: Divisao do backend em servicos .NET

**Status:** Proposto  
**Data:** 08/12/2026  
**Decisor:** Guilherme Verrone  
**Revisao:** Yasmin Bastista

## 1. Contexto

O Catraca precisa vender ingressos sem overbooking, mesmo quando ate 50 mil pessoas tentam acessar o mesmo assento.

O backend sera desenvolvido em .NET, dentro de um monorepo.

O sistema possui dois tipos de carga diferentes:

- **Fila:** recebe milhares de requisicoes por segundo, precisa controlar o acesso e responder rapidamente.
- **Venda:** trabalha com menos requisicoes, mas exige consistencia para controlar reservas, pagamentos e emissao de ingressos.

O projeto possui as seguintes restricoes:

- Prazo de quatro semanas, ate 05/01/2027.
- Ambiente local utilizando Docker.
- Objetivo de aprender sistemas distribuidos na pratica.

## 2. Direcionadores

A divisao dos servicos deve priorizar:

1. Garantir zero overbooking.
2. Isolar o pico de acessos da fila.
3. Permitir o desenvolvimento dentro de quatro semanas.
4. Praticar sistemas distribuidos.
5. Permitir evolucao futura da arquitetura.

## 3. Opcoes consideradas

Foram consideradas tres possibilidades:

**Opcao A - Monolito modular**

Um unico servico .NET com os modulos de Fila, Reservas e Pagamento separados por projetos.

**Opcao B - Dois servicos**

A Fila funciona separadamente e controla o acesso dos compradores. O servico de Vendas concentra Catalogo, Reservas, Pagamento e Ingressos.

**Opcao C - Quatro servicos**

Separacao em Catalogo, Fila, Reservas e Pagamento, cada um com seus proprios dados e deploy.

A recomendacao tecnica inicial era a opcao B, por equilibrar os direcionadores do projeto.

## 4. Decisao

Foi escolhida a opcao C: quatro servicos .NET independentes.

A equipe aceita o custo maior de infraestrutura em troca de praticar sistemas distribuidos de ponta a ponta.

Os servicos serao:

- **Catalogo:** eventos, setores e mapa de assentos.
- **Fila:** fila virtual, posicao, rate limit e emissao do token de vez.
- **Reservas:** disponibilidade dos assentos, reservas, vendas e ingressos.
- **Pagamento:** cobrancas, webhooks do Stripe e resultados dos pagamentos.

Apenas o servico de Reservas decide quem fica com cada assento.

## 5. Decisoes tecnicas complementares

### Banco de dados

- Uma instancia de PostgreSQL.
- Um schema por servico.
- Nenhum servico pode ler ou escrever no schema de outro servico.

Schemas previstos:

- catalogo
- reservas
- pagamentos

### Fila e token

A Fila emite um token de vez assinado, utilizando JWT de vida curta.

Reservas valida a assinatura do token sem precisar chamar a Fila durante o pico.

### Comunicacao entre Reservas e Pagamento

Os dois servicos se comunicam por eventos no Kafka, utilizando uma saga com outbox.

Nao havera chamadas sincronas entre Reservas e Pagamento.

### Ambiente local

O Docker Compose sera utilizado para subir os quatro servicos, PostgreSQL, Redis e Kafka.

## 6. Consequencias

### Beneficios

- O pico de acessos fica isolado na Fila.
- Cada servico possui responsabilidades bem definidas.
- Reservas e o unico responsavel pela propriedade dos assentos.
- O projeto permite praticar saga, outbox, idempotencia e rastreamento entre servicos.

### Desafios

- Maior complexidade de infraestrutura.
- Necessidade de quatro projetos, Dockerfiles e configuracoes de CI.
- Comunicacao distribuida entre Reservas e Pagamento.
- Necessidade de controlar o tempo de reserva enquanto o pagamento esta pendente.
- O frontend precisa combinar informacoes de Catalogo e Reservas.

## 7. Regras da arquitetura

1. Nenhum servico pode ler ou escrever no schema de outro servico.
2. Reservas e Pagamento se comunicam somente por eventos no Kafka, publicados via outbox.
3. Todo consumidor de eventos deve ser idempotente.
4. Codigo compartilhado fica somente em BuildingBlocks e Contracts.
5. Um teste de arquitetura deve impedir que um servico referencie o Domain de outro.
6. O token de vez utiliza JWT de vida curta, com a chave fora do repositorio.
7. Todos os servicos devem propagar o contexto de trace do OpenTelemetry nas chamadas HTTP e nos eventos Kafka.

## 8. Impacto no planejamento

A decisao exige ajustes no planejamento:

- Criar uma tarefa de saga minima entre Reservas e Pagamento na S02.
- Antecipar a parte de outbox da CATRACA-40 para a S02.
- Reestimar as tarefas do M0, da CATRACA-15 a CATRACA-18, considerando os quatro servicos.

## 9. Quando revisar esta decisao

A decisao devera ser revisada caso:

- Os quatro servicos nao consigam subir juntos, com CI verde, ate o fim do M0 (13/12).
- A saga entre Reservas e Pagamento ameace a conclusao do M1 (21/12).

**Plano B:** Pagamento volta a ser um modulo dentro de Reservas, adotando a opcao B. Essa mudanca devera ser registrada em um novo ADR, substituindo este documento.