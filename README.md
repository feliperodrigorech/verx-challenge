# Verx Challenge - Controle de Fluxo de Caixa

Aplicação em ASP.NET Core para registrar débitos e créditos e disponibilizar o saldo consolidado do dia.

## Índice

- [Visão geral](#visão-geral)
- [Funcionalidades](#funcionalidades)
- [Arquitetura resumida](#arquitetura-resumida)
- [Pré-requisitos](#pré-requisitos)
- [Executando localmente](#executando-localmente)
- [Endpoints](#endpoints)
- [Testes](#testes)
- [Observabilidade](#observabilidade)
- [Estrutura do repositório](#estrutura-do-repositório)
- [Documentação arquitetural](#documentação-arquitetural)
- [Limitações conhecidas e evoluções](#limitações-conhecidas-e-evoluções)

## Visão geral

O sistema atende ao controle diário de caixa de um comerciante por meio de dois domínios:

1. **Lançamentos**: recebe créditos e débitos e persiste cada transação.
2. **Consolidação diária**: consome as transações, atualiza o resumo de saldo referente à data da transação e disponibiliza a lista dos consolidados diários.

A implementação adota uma arquitetura de monólito modular em camadas com comunicação assíncrona interna via RabbitMQ:

- API ASP.NET Core
- Application Services
- Domain
- Infrastructure
- SQL Server
- RabbitMQ
- OpenTelemetry + Grafana LGTM

## Funcionalidades

- Registrar crédito.
- Registrar débito.
- Impedir lançamento com valor negativo.
- Persistir a transação no SQL Server.
- Publicar a transação em uma fila durável.
- Consumir transações e atualizar o saldo consolidado da data da transação.
- Consultar a lista de consolidados diários.

## Arquitetura resumida

```mermaid
flowchart LR
    C[Cliente] -->|HTTPS JSON| API[API ASP.NET Core]
    API --> APP[Application Services]
    APP --> DB[(SQL Server)]
    APP --> MQ{RabbitMQ}
    MQ --> BG[Hosted Service]
    BG --> CONS[Balance Summary Service]
    CONS --> DB
    API --> OTEL[OTLP]
    MQ --> OTEL
    OTEL --> LGTM[Grafana LGTM]
```

### Fluxo de um lançamento

```mermaid
sequenceDiagram
    participant Cliente
    participant API
    participant Serviço
    participant SQL as SQL Server
    participant Rabbit
    participant Worker

    Cliente->>API: POST crédito ou débito
    API->>Serviço: InsertCreditAsync / InsertDebitAsync
    Serviço->>Serviço: Validar valor não negativo
    Serviço->>SQL: Inserir transação
    SQL-->>Serviço: ID da transação
    Serviço->>Rabbit: Publicar mensagem
    Rabbit-->>Worker: Entregar transação
    Worker->>SQL: Inserir ou atualizar saldo da data da transação
```

## Pré-requisitos

- Docker Desktop com Docker Compose
- SDK .NET 10
- Apache JMeter 5.6.3 ou superior para testes de carga

No Windows, verifique os comandos:

```powershell
dotnet --version
docker --version
docker compose version
```

## Executando localmente

### 1. Iniciar infraestrutura

Na raiz do repositório:

```powershell
docker compose -f scripts/dockers/stack-developer.yml up -d
```

Serviços disponíveis:

| Serviço | Endereço |
|---|---|
| SQL Server | `localhost:1433` |
| RabbitMQ AMQP | `localhost:5672` |
| RabbitMQ Management | `http://localhost:15672` |
| Grafana LGTM | `http://localhost:3000` |
| OTLP gRPC | `localhost:4317` |

Credenciais locais padrão estão em `scripts/dockers/stack-developer.yml` e em `appsettings.Development.json`. Não reutilize essas credenciais fora de ambiente de desenvolvimento.

### 2. Criar o banco

Execute o script:

```text
scripts/database/v1.0 - create database.sql
```

No SQL Server local, crie o banco `VerxChallenge` antes de executar o script. A criação pode ser feita no SQL Server Management Studio ou pela linha de comando.

### 3. Executar a API

```powershell
dotnet restore verx-challenge.slnx
dotnet run --project src/API/API.csproj --launch-profile https
```

URLs padrão do perfil HTTPS:

- `https://localhost:7148`
- `http://localhost:5062`

Para desenvolvimento HTTP:

```powershell
dotnet run --project src/API/API.csproj --launch-profile http
```

## Endpoints

| Método | Rota | Corpo | Resultado |
|---|---|---|---|
| `POST` | `/api/TransactionCredit` | `{"credit":150.00}` | `200 OK` |
| `POST` | `/api/TransactionDebit` | `{"debit":150.00}` | `200 OK` |
| `GET` | `/api/BalanceSummary` | - | Lista os saldos consolidados por dia |

Exemplo:

```powershell
Invoke-RestMethod -Method Post -Uri "http://localhost:5062/api/TransactionCredit" `
  -ContentType "application/json" `
  -Body '{"credit":150.00}'

Invoke-RestMethod -Uri "http://localhost:5062/api/BalanceSummary"
```

Os valores negativos são rejeitados pela camada de aplicação. A documentação OpenAPI pode ser acessada em ambiente de desenvolvimento quando habilitada pelo pipeline.

## Testes

Executar todos os testes unitários:

```powershell
dotnet test verx-challenge.slnx
```

Os testes cobrem validação de débitos/créditos negativos, criação de transações e criação/atualização do resumo diário.

### Teste de carga

Abra `tests/load-test.jmx` no JMeter e ajuste:

- `url`: host da API
- `port`: porta
- `threads`: concorrência
- `rump-up`: tempo de subida
- `duration`: duração

Critério do desafio:

- Consolidado diário: até 50 requisições por segundo.
- Perda máxima aceitável: 5%.

#### Resultados registrados (`tests/summary.csv`)

| Endpoint / Operação | Amostras | Média (ms) | Mín (ms) | Máx (ms) | Desvio Padrão | Erro (%) | Throughput (req/s) |
|---|---:|---:|---:|---:|---:|---:|---:|
| `Balance Summary` | 16.781 | 423 | 4 | 32.472 | 1.357,88 | 0,006% | 51,80 |
| `Transaction Credit` | 1.574 | 2.349 | 242 | 62.501 | 4.943,69 | 2,414% | 4,51 |
| `Transaction Debit` | 1.568 | 2.092 | 207 | 59.079 | 4.035,64 | 1,913% | 4,62 |
| **TOTAL** | **19.923** | **707** | **4** | **62.501** | **2.279,79** | **0,346%** | **56,93** |

- **Consolidado diário (`Balance Summary`):** atingiu **51,80 req/s** com **0,006% de erro**, atendendo aos critérios de até 50 req/s e perda máxima de 5% neste cenário.
- **Lançamentos (`Transaction Credit` e `Transaction Debit`):** apresentaram taxas de erro de **2,414%** e **1,913%**, respectivamente, com latência média maior e picos elevados sob carga concorrente (destacando a necessidade de evoluções de concorrência, resiliência e separação física previstas na arquitetura alvo).

## Observabilidade

A aplicação envia traces, métricas e logs para um coletor OTLP em `http://localhost:4317`.

Instrumentação atual:

- ASP.NET Core
- HTTP cliente
- SQL Server
- RabbitMQ
- runtime .NET

O stack local disponibiliza Grafana LGTM em `http://localhost:3000`.

Detalhes operacionais e metas estão em [observabilidade.md](docs/observabilidade.md).

## Estrutura do repositório

```text
src/
  API/             Controllers, serviços hospedados, composição e telemetry
  Application/     Casos de uso e regras de aplicação
  Domain/          Modelos, interfaces e contratos
  Infrastructure/  SQL Server, Dapper, RabbitMQ e OpenTelemetry
scripts/
  database/        Script de criação das tabelas
  dockers/         Infraestrutura local
tests/
  TestProject/     Testes unitários xUnit
  load-test.jmx    Plano de carga JMeter
docs/              Documentação de arquitetura e decisões
```

## Documentação arquitetural

- [Requisitos funcionais e não funcionais](docs/requisitos.md)
- [Arquitetura alvo](docs/arquitetura-alvo.md)
- [Arquitetura de transição](docs/arquitetura-transicao.md)
- [Domínios e capacidades](docs/dominios-e-capacidades.md)
- [Segurança da integração](docs/seguranca.md)
- [Observabilidade](docs/observabilidade.md)
- [Estimativa de custos](docs/custos.md)
- [Registro de decisões arquiteturais](docs/decisoes-arquiteturais.md)

## Limitações conhecidas e evoluções

- Não há autenticação ou autorização implementada.
- O consumidor usa confirmação automática da mensagem (`autoAck: true`).
- Não há idempotência explícita por identificador de transação.
- Não há retry com dead-letter queue.
- Se o consumidor/consolidado falhar ou cair, a fila absorve e o lançamento continua aceito (desde que o RabbitMQ esteja acessível), mas se o próprio RabbitMQ falhar no `Publish`após o `Insert` no SQL, hoje pode ocorrer divergência até haver outbox/retry. Ocorrendo a indisponibilidade do serviço, será necessário reprocessar o dia da transação para voltar a ficar consistente o consolidado.
- A atualização do saldo diário pode sofrer contenção ou sobrescrita em processamentos concorrentes.
- Não há cache para leitura do resumo.
- As credenciais locais estão no `appsettings`/Compose e devem ser substituídas por secrets em ambiente real.
- O banco possui um modelo mínimo; auditoria, tenant/cliente e soft delete não estão definidos.
- A API e o consolidado estão no mesmo processo no MVP, apesar da comunicação assíncrona.
- O endpoint de consulta retorna todos os consolidados diários sem paginação ou filtro por período, o que pode aumentar o tamanho da resposta conforme o histórico cresce.

Evoluções prioritárias:

1. Separação física dos serviços de lançamento e consolidação.
2. Confirmação manual, retry, DLQ e deduplicação.
3. Atualização concorrente segura no banco.
4. Autenticação OAuth2/OIDC, autorização por papel e TLS.
5. Health checks, SLO/SLI e alertas.
6. Testes de integração e contrato.
7. Paginação e filtro por período na consulta dos consolidados diários.
