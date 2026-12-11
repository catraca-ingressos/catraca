# CATRACA
## Termo de Abertura do Projeto

**Status:** Em desenvolvimento  
**Periodo:** 07/12/2026 a 05/01/2027  
**Equipe:** Yasmin Bastista e Guilherme Verrone

---

## 1. Apresentacao

O Catraca e um projeto de desenvolvimento de uma plataforma de venda de ingressos online.

A plataforma tem como objetivo permitir que compradores visualizem eventos, consultem mapas de assentos, acessem uma fila virtual e realizem reservas e compras de ingressos.

O projeto sera desenvolvido como um monorepo, utilizando tecnologias modernas e uma arquitetura baseada em quatro servicos .NET.

## 2. Problema

Plataformas de venda de ingressos podem receber milhares de acessos simultaneos, principalmente durante a abertura das vendas de eventos populares.

Esse volume de acessos pode causar lentidao, instabilidade e problemas na disponibilidade dos assentos.

Um dos principais problemas que o Catraca pretende evitar e o overbooking, quando o mesmo assento e vendido para mais de uma pessoa.

## 3. Objetivo geral

Desenvolver uma plataforma de venda de ingressos capaz de lidar com alta concorrencia, utilizando fila virtual, reservas temporarias de assentos e controle de pagamentos.

O sistema devera garantir que cada assento seja reservado e vendido de forma consistente, evitando vendas duplicadas.

## 4. Objetivos especificos

- Desenvolver uma plataforma para consulta de eventos e assentos.
- Implementar uma fila virtual para organizar o acesso dos compradores.
- Criar um sistema de reservas temporarias de assentos.
- Implementar o processamento de pagamentos.
- Evitar que um mesmo assento seja vendido mais de uma vez.
- Utilizar comunicacao entre servicos por meio de eventos.
- Praticar conceitos de sistemas distribuidos.

## 5. Escopo inicial

O projeto sera organizado em quatro servicos:

- **Catalogo:** responsavel pelos eventos, setores e mapa de assentos.
- **Fila:** responsavel pela fila virtual, controle de requisicoes e emissao do token de vez.
- **Reservas:** responsavel pela disponibilidade dos assentos, reservas, vendas e ingressos.
- **Pagamento:** responsavel pelas cobrancas, integracao com Stripe e resultados dos pagamentos.

Tambem fazem parte da estrutura inicial o frontend web, os testes, a infraestrutura e a documentacao.

## 6. Tecnologias e arquitetura

As tecnologias e ferramentas previstas para o projeto incluem:

- .NET 10 para o backend.
- Next.js para o frontend.
- PostgreSQL para persistencia de dados.
- Redis para fila, locks e controle de requisicoes.
- Kafka para comunicacao por eventos.
- Stripe em modo de teste para pagamentos.
- Docker para executar o ambiente localmente.
- Git e GitHub para controle de versao e colaboracao.

A arquitetura sera baseada em quatro servicos independentes, com separacao de responsabilidades e dados.

## 7. Equipe

- **Guilherme Verrone:** PM / Tech Lead.
- **Yasmin Bastista:** Engenharia.

O desenvolvimento sera realizado em equipe, com divisao de responsabilidades, revisao de codigo e colaboracao por meio de Pull Requests.

## 8. Prazo

O periodo planejado para o desenvolvimento do projeto e de 7 de dezembro de 2026 a 5 de janeiro de 2027.

## 9. Resultado esperado

Ao final do projeto, espera-se ter uma plataforma de venda de ingressos funcional, com os principais componentes implementados e integrados.

O projeto tambem tem como resultado esperado o aprendizado pratico de desenvolvimento de software, arquitetura de sistemas distribuidos, controle de concorrencia e trabalho colaborativo.

## 10. Consideracoes finais

O Catraca e um projeto de estudo e portfolio, desenvolvido com o objetivo de aplicar conhecimentos de engenharia de software em um sistema que simula desafios reais de uma plataforma de venda de ingressos.

As decisoes tecnicas e arquiteturais serao documentadas e revisadas ao longo do desenvolvimento.