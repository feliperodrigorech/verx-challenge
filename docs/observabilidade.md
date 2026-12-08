# Observabilidade e monitoramento

## Stack atual

- OpenTelemetry SDK
- Exportador OTLP gRPC
- Grafana LGTM
- RabbitMQ Management

## Telemetria disponível

### Logs

O OpenTelemetry inclui logs com mensagem formatada e scopes. Erros dos controllers e serviços são registrados por middlewares ou loggers específicos.

### Métricas

Ativadas pela instrumentação de:

- ASP.NET Core
- HTTP Client
- Runtime .NET
- Exportador OTLP

### Traces

Ativados para:

- Requisições HTTP
- SQL Server
- RabbitMQ
- chamadas HTTP

## Dashboards mínimos

1. Saúde da API
   - taxa de requisições
   - taxa de 2xx/4xx/5xx
   - p95/p99

2. SQL Server
   - conexões
   - erros
   - duração das consultas

3. RabbitMQ
   - ready/unacked
   - publish rate
   - consume rate
   - tamanho da DLQ

4. Consolidação
   - processamento por segundo
   - atraso da fila
   - erro por tipo

## Alertas sugeridos

| Alerta | Condição inicial |
|---|---|
| API indisponível | Sem 2xx por 1 minuto |
| Erro elevado | 5xx acima de 5% por 5 minutos |
| Fila crescendo | Ready acima de capacidade por 10 minutos |
| Mensagens não processadas | DLQ acima de zero por 5 minutos |
| Latência alta | p95 acima do objetivo por 10 minutos |
| SQL degradado | Erros ou pool saturado acima da meta |

## SLI/SLO

SLI inicial:

- Disponibilidade = requisições bem-sucedidas / requisições válidas.
- Latência = proporção das requisições abaixo do objetivo.
- Integridade = eventos processados uma vez / eventos publicados válidos.

SLO inicial:

- API de lançamentos: 99,9% disponível mensalmente.
- Pico: até 5% de perda de requisições.

## Execução local

```powershell
docker compose -f scripts/dockers/stack-developer.yml up -d
dotnet run --project src/API/API.csproj --launch-profile https
```

Abra `http://localhost:3000` para o Grafana LGTM.
