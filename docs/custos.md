# Estimativa de custos

Os valores abaixo são estimativas relativas para planejamento. Não são cotação comercial e dependem de região, contrato, uso real e preços vigentes.

## Ambiente local

O custo direto é limitado a recursos da máquina local:

| Recurso | Consumo estimativo |
|---|---|
| SQL Server Express em Docker | CPU/RAM local |
| RabbitMQ | CPU/RAM local |
| Grafana LGTM | CPU/RAM local |
| Disco Docker volumes | Conforme duração e volume |

## Ambiente de referência na nuvem

Arquitetura sugerida para um serviço gerenciado:

- 2 instâncias da API
- 2 instâncias de consulta
- 2 workers de consolidação
- Banco gerenciado com HA
- Broker gerenciado ou RabbitMQ em alta disponibilidade
- Observabilidade gerenciada
- Cache gerenciado opcional
- API Gateway

| Faixa | Perfil | Premissa |
|---|---|---|
| Econômica | Dev/Homologação | Instâncias pequenas, banco básico, observabilidade compartilhada |
| Normal | Produção leve | 2 réplicas pequenas, banco gerenciado básico, broker básico |
| Alta | Pico ou SLA elevado | 2+ réplicas, banco HA, broker HA, cache e observabilidade dedicada |

## Principais fatores de custo

- Instâncias de API e workers.
- IOPS, armazenamento e backup do banco.
- Throughput e retenção de mensagens.
- Traces, logs e métricas ingestados.
- Réplicas e cache.
- Transferência de dados.
- Redundância multi-região.

## Estratégias de otimização

- Iniciar com monólito modular em ambiente gerenciado.
- Dimensionar por teste de carga.
- Escala automática por CPU, latência e profundidade da fila.
- Definir retenção curta de logs/telemetria em ambiente não produtivo.
- Amostrar traces antes de alta escala.
- Usar cache somente quando consultas forem a principal carga.
- Utilizar banco gerenciado com HA após o MVP.

## Evoluções com impacto esperado

| Evolução | Impacto |
|---|---|
| Microsserviços físicos | Maior custo de operação e observabilidade |
| Cache Redis | Reduz carga no SQL, adiciona licença/instância |
| Alta disponibilidade banco/broker | Aumenta custo, melhora recuperação |
| Multi-região | Alto custo de replicação e operação |
