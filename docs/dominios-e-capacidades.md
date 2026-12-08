# Domínios e capacidades de negócio

## Mapa de domínio

```mermaid
flowchart TB
    subgraph Lancamentos["Domínio: Lançamentos"]
        L1[Registrar crédito]
        L2[Registrar débito]
        L3[Validar movimentação]
    end

    subgraph Consolidacao["Domínio: Consolidação"]
        C1[Processar transação]
        C2[Criar resumo diário]
        C3[Atualizar saldo diário]
        C4[Consultar saldo]
    end

    subgraph Operacao["Capacidade transversal"]
        O1[Observabilidade]
        O2[Segurança]
        O3[Recuperação]
    end

    Lancamentos -->|Evento de transação| Consolidacao
    Operacao -. suporta .-> Lancamentos
    Operacao -. suporta .-> Consolidacao
```

## Contextos

### Contexto de lançamento

Responsável pela entrada e integridade mínima da transação.

Dados principais:

- ID
- Crédito ou débito
- Data/hora da criação

### Contexto de consolidação

Responsável pelo saldo diário derivado das transações, agrupado por data da transação e exposto como lista consolidada por dia.

Dados principais:

- ID
- Saldo
- Data da transação
- Data/hora da última alteração

## Limites e responsabilidade

| Etapa | Responsável |
|---|---|
| Validar o valor enviado | Serviço de aplicação |
| Persistir o lançamento | Repositório de transações |
| Publicar evento | Fila de transações |
| Converter lançamento em saldo | Consumidor |
| Atualizar resumo diário | Serviço de consolidação |

A consolidação é derivada do histórico de lançamentos e não é considerada fonte primária para novos débitos ou créditos.
