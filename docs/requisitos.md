# Requisitos

## Contexto de negócio

Um comerciante precisa registrar movimentações de caixa e obter o saldo consolidado por dia.

## Domínios funcionais

### Gestão de lançamentos

Capacidade de registrar débitos e créditos, validar os dados e manter o histórico.

Casos de uso:

- Registrar crédito.
- Registrar débito.
- Consultar os dados validados do lançamento.

### Consolidação diária

Capacidade de calcular e disponibilizar o saldo diário.

Casos de uso:

- Processar uma transação.
- Criar o resumo para a data da transação (quando ainda não existir).
- Somar o crédito ou subtrair o débito no consolidado da data da transação.
- Consultar a lista de saldos consolidados por dia.

## Capacidades de negócio

| Capacidade | Objetivo | Resultado |
|---|---|---|
| Registrar movimentação | Capturar entradas e saídas | Histórico persistido |
| Validar movimentação | Evitar valores negativos | Rejeição precoce |
| Consolidar caixa | Calcular saldo da data da transação | Resumo diário atualizado |
| Consultar saldo | Disponibilizar histórico consolidado por dia | Lista de saldos diários |
| Monitorar operação | Detectar falhas e lentidão | Evidência operacional |

## Requisitos funcionais

| ID | Requisito | Critério de aceite |
|---|---|---|
| RF-01 | Registrar crédito | Crédito não negativo gera transação persistida e publicação |
| RF-02 | Registrar débito | Débito não negativo gera transação persistida e publicação |
| RF-03 | Rejeitar valores negativos | API retorna erro e não persiste a transação |
| RF-04 | Consolidar saldo | Créditos somam e débitos subtraem no saldo da data da transação |
| RF-05 | Criar resumo diário | Primeiro lançamento da data cria o registro consolidado daquele dia |
| RF-06 | Atualizar resumo diário | Lançamentos posteriores da mesma data atualizam o registro existente |
| RF-07 | Consultar saldo | API retorna a lista dos saldos consolidados por dia |

## Requisitos não funcionais

| ID | Requisito | Meta |
|---|---|---|
| RNF-01 | Independência de indisponibilidade | Falha no consolidado não impede o serviço de lançar |
| RNF-02 | Pico do consolidado | Suportar 50 requisições por segundo |
| RNF-03 | Perda em pico | Máximo de 5% de requisições perdidas |
| RNF-04 | Disponibilidade | Definir SLO inicial de 99,9% mensal |
| RNF-05 | Segurança | TLS em trânsito, autenticação e autorização no alvo |
| RNF-06 | Desempenho | Acompanhar p95 e p99; metas calibradas após carga |
| RNF-07 | Observabilidade | Logs, métricas e traces correlacionados |
| RNF-08 | Recuperação | Retry e dead-letter para mensagens irrecuperáveis |
| RNF-09 | Integridade | Idempotência e atualização segura do saldo |
| RNF-10 | Auditoria | Registrar identidade, horário e operação sensível |

## Requisitos de segurança

- Nenhum segredo deve ser versionado.
- A comunicação entre clientes e API deve usar HTTPS.
- Serviços devem ser autenticados em ambientes produtivos.
- Operações devem ser autorizadas por identidade e política.
- Dados pessoais e credenciais devem ser mascarados em logs.
- Banco e broker devem limitar acesso por rede.

## Métricas e metas

| Indicador | Meta inicial |
|---|---|
| Taxa de sucesso HTTP | >= 95% em pico |
| Disponibilidade da API de lançamentos | 99,9% mensal |
| Perda de mensagens | 0 para mensagens válidas, exceto falha irreversível documentada |
| Tempo de processamento assíncrono | Definir p95 após teste de carga |
| Saldo divergente entre fontes | Zero |

## Fora do escopo do MVP

- Multiempresa/tenant.
- Extrato paginado de lançamentos.
- Fechamento contábil.
- Reconciliação externa.
- Interface web.
- Replicação geográfica.
