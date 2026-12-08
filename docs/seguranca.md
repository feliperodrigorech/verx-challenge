# Segurança da integração

## Estado atual

O MVP não possui autenticação ou autorização implementada. Isso é aceitável apenas em ambiente local controlado.

## Critérios para produção

### Autenticação

- Usar OIDC/OAuth2.
- Validar issuer, audience, assinatura e expiração.
- Usar credenciais por workload, não usuário humano.
- Rotacionar chaves e secrets.

### Autorização

Permissões mínimas sugeridas:

| Operação | Permissão |
|---|---|
| Registrar débito | `transactions.write` |
| Registrar crédito | `transactions.write` |
| Consultar saldo | `balance.read` |

### Transporte

- HTTPS/TLS na API.
- TLS para banco e broker em produção.
- Comunicação externa apenas por gateway.
- Bloqueio de portas administrativas por rede.

### Dados

- Não registrar tokens, senhas ou dados sensíveis.
- Aplicar mascaramento a logs.
- Criptografar backups.
- Restringir acesso ao SQL Server.
- Definir retenção e direito de exclusão.

### Broker

- Usuários separados por serviço.
- Permissão mínima de publish/consume.
- Virtual hosts separados por ambiente.
- DLQ protegida.
- Mensagens assinadas ou com identificador de origem quando necessário.

### Resiliência contra ataques

- Rate limiting por identidade/IP.
- Limite de tamanho do JSON.
- Timeout em chamadas externas.
- Validação de decimais e limites.
- Proteção contra injeção por parâmetros Dapper.
- Revisão periódica de vulnerabilidades de pacotes.

## Modelo de risco

| Risco | Mitigação |
|---|---|
| Requisição não autorizada | OIDC + policy |
| Credencial vazada | Secrets manager + rotação |
| SQL injection | Dapper com parâmetros |
| Replay de mensagem | Identificador único + deduplicação |
| Tráfico interceptado | TLS |
| Fila saturada | Rate limit + backpressure |
| Dados expostos em logs | Filtros e mascaramento |
