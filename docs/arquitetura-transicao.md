# Arquitetura de Transição

## Cenário considerado

Esta arquitetura considera a evolução de um sistema legado ou desta versão MVP para a arquitetura alvo. Caso não exista um legado real no desafio, este documento define um plano seguro de migração incremental.

## Estado atual

- API única processa lançamentos e consultas.
- SQL Server é o persistente principal.
- RabbitMQ desacopla parcialmente as partes.
- Consumidor está hospedado no mesmo processo da API.
- Não há API Gateway, cache, DLQ ou autenticação.

## Estado intermediário

```mermaid
flowchart LR
    API[API modular atual] --> DB[(SQL Server)]
    API --> MQ[(RabbitMQ)]
    MQ --> WORKER[Worker consolidacao no mesmo processo]
    WORKER --> DB

    NEW[API de Lancamentos] --> DB
    NEW --> MQ
    MQ --> NEWWORKER[Worker de Consolidacao]
    NEWWORKER --> DB
```

## Fases

| Fase | Objetivo | Estratégia |
|---|---|---|
| 1 | Endurecer MVP | Health checks, retry, DLQ, secrets e observabilidade |
| 2 | Extrair worker | Implantar consumidor como processo separado |
| 3 | Extrair consulta | Separar endpoints de saldo e consulta |
| 4 | Extrair API de lançamento | Habilitar escala independente |
| 5 | Migrar infraestrutura | HA do banco/broker e cache |
| 6 | Migrar operação | Canary, rollback e desligamento gradual |

## Estratégias de migração

### Strangler Fig

- Novas funcionalidades seguem a arquitetura alvo.
- Rotas existentes são encaminhadas gradualmente pelo gateway.
- Comparação em shadow mode é feita antes da mudança de tráfego.

### Migração de dados

- Preservar IDs das transações.
- Migrar no horário de menor uso.
- Executar sincronização incremental de registros novos.
- Comparar contagem e soma por dia.
- Guardar relatório de diferenças.
- Não liberar o corte até atingir divergência zero.

### Rollback

- Retenção dos componentes legados durante a janela de estabilidade.
- Reversão de rota no gateway.
- Preservação do broker e do banco.
- Restaurar apenas snapshots validados, evitando perda de lançamentos posteriores.

## Critérios de entrada e saída

Entrada:

- Backup validado.
- Testes de carga aprovados.
- Métricas e alertas ativos.
- Plano de comunicação e janela de mudança.

Saída:

- Taxa de erro compatível com o SLO.
- Nenhuma divergência no saldo migrado.
- DLQ com volume dentro da meta.
- Rollback testado.
