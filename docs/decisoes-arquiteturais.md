# Registro de Decisões Arquiteturais

## ADR-001 - Monólito modular

**Status:** Aceita para o MVP

**Contexto:** O desafio é limitado a lançamentos, consolidação diária e requisitos de carga moderados.

**Decisão:** Implementar um monólito modular em camadas, com limites claros de Domain/Application/Infrastructure.

**Consequências:** Baixa complexidade inicial. Escala futura do consolidado exige extração ou implantação dedicada.

## ADR-002 - RabbitMQ para integração assíncrona

**Status:** Aceita para o MVP

**Contexto:** O consolidado não pode impedir o lançamento e o pico exige desacoplamento.

**Decisão:** Publicar transações em fila durável do tipo quorum.

**Consequências:** Lançamento continua disponível mesmo quando o consolidado perde capacidade temporariamente. A confiabilidade depende de retry, DLQ e confirmação adequada.

## ADR-003 - SQL Server

**Status:** Aceita

**Contexto:** Existe necessidade de persistência transacional e consistência do saldo.

**Decisão:** Usar SQL Server com Dapper.

**Consequências:** Forte consistência para operações simples e baixo custo de aprendizado no ecossistema .NET. Atualizações concorrentes exigem controle atômico.

## ADR-004 - OpenTelemetry

**Status:** Aceita

**Contexto:** O requisito diferencia observabilidade e monitoramento.

**Decisão:** Instrumentar logs, métricas e traces com OpenTelemetry OTLP.

**Consequências:** Stack portável e compatível com ferramentas gerenciadas ou open source.

## ADR-005 - Arquitetura alvo separada

**Status:** Proposta

**Contexto:** Crescimento pode exigir escala independente dos lançamentos, consultas e consolidação.

**Decisão:** Extrair gradualmente os serviços após evidência de capacidade ou falha.

**Consequências:** Maior resiliência e escala; maior complexidade operacional e necessidade de consistência distribuída.
