# Arquitetura Alvo

## Decisão arquitetural

O MVP usa um monólito modular em camadas. Os limites de domínio existem no código por projetos e interfaces, mas o processo é implantado como uma única API com um consumidor hospedado.

Para produção e crescimento, a arquitetura alvo separa fisicamente os domínios de Lançamentos e Consolidação, mantendo comunicação assíncrona por broker.

## Arquitetura lógica alvo

```mermaid
flowchart LR
    Client[Cliente/Integração] --> LB[Balanceador / API Gateway]
    LB --> TX[Serviço de Lançamentos]
    TX --> SQLT[(SQL Transacional)]
    TX --> BUS[(Broker de Mensagens)]

    BUS --> CONS[Worker de Consolidação]
    CONS --> SQLC[(SQL Consolidado)]

    LB --> QC[Serviço de Consulta]
    QC --> CACHE[(Cache)]
    QC --> SQLC

    TX --> TEL[Coletor OTLP]
    CONS --> TEL
    QC --> TEL
    TEL --> OBS[Logs, Métricas e Traces]
```

## Componentes

| Componente | Responsabilidade | Escalabilidade |
|---|---|---|
| API Gateway | TLS, autenticação, limitação, roteamento | Horizontal |
| Serviço de Lançamentos | Validar e persistir créditos/débitos | Horizontal |
| SQL transacional | Fonte do histórico | Réplica/leitura e HA gerenciada |
| Broker | Desacoplamento e buffer de pico | Cluster redundante |
| Worker de Consolidação | Processar eventos e atualizar saldos | Competidores por fila |
| Serviço de Consulta | Expor saldo diário | Horizontal |
| Cache | Ler saldo com baixa latência | Redis gerenciado |
| Telemetria | Métricas, logs e traces | Coletor redundante |

## Fluxos

### Publicação

1. A API valida autenticação, autorização e payload.
2. A transação é gravada em uma unidade de trabalho.
3. O evento é publicado após a confirmação da transação.
4. A API responde ao cliente.
5. Em indisponibilidade do broker, aplica-se buffer/retry, sem falsamente declarar sucesso.

### Consolidação

1. O consumidor lê a mensagem.
2. A chave do evento é usada para deduplicação.
3. O saldo é atualizado de forma atomicamente segura.
4. O consumidor confirma a mensagem somente após persistir.
5. Falhas transitórias usam retry exponencial.
6. Falhas definitivas vão para DLQ.

## Padrões arquiteturais

| Padrão | Uso |
|---|---|
| Monólito modular | MVP atual, menor custo operacional |
| Mensageria | Desacoplamento entre lançamento e consolidação |
| Outbox | Evolução recomendada para consistência entre SQL e broker |
| DLQ | Isolamento de mensagens inválidas ou irrecuperáveis |
| CQRS leve | Consulta pode usar modelo otimizado, sem particionar prematuramente |
| Idempotência | Evita duplicar créditos/débitos por reentrega |
| Circuit breaker e retry | Proteção contra dependências instáveis |

## Trade-offs

### Monólito modular versus microsserviços

Escolha atual: monólito modular.

Vantagens:

- Menor complexidade operacional.
- Implantação e depuração simples.
- Transações locais mais simples.
- Adequado ao escopo e prazo do desafio.

Custos:

- Escala conjunta dos componentes.
- Falha no processo pode atingir lançamentos e consolidação.
- Separação física requer evolução posterior.

Microsserviços somente são adotados na arquitetura alvo, porque o volume apresentado não exige decomposição física imediata e a separação prematura aumentaria custo sem necessidade comprovada.

### SQL Server versus banco NoSQL

SQL Server é adequado por consistência transacional, consultas simples e suporte local.

O campo `decimal` é apropriado para valores monetários. A atualização concorrente do saldo deve usar controle otimista ou operações SQL atômicas.

### RabbitMQ versus broker gerenciado

RabbitMQ oferece roteamento, filas duráveis e operação local simples. Em nuvem, RabbitMQ gerenciado ou alternativas como Azure Service Bus são opções conforme suporte, custo e modelo operacional.

## Escalabilidade

- API: réplicas horizontais atrás de balanceador.
- Consumidores: mais instâncias reduz o tempo de drenagem da fila.
- Banco: HA gerenciada, pool de conexões e índices.
- Pico de leitura: cache e réplicas de leitura.
- Pico de escrita: particionamento futuro por trader/tenant e filas por prioridade.

## Alta disponibilidade

- Pelo menos duas réplicas da API em produção.
- Broker em cluster.
- Banco com alta disponibilidade gerenciada.
- Cache como otimização, nunca como única fonte.
- Health checks de prontidão e vivacidade.
