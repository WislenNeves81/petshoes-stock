# Fluxo da Saga de pedido, estoque e pagamento

**Estado:** fluxo arquitetural aceito; nomes finais dos contratos e estados pendentes.

## Contexto

O MVP processa pedidos assincronamente. Order coordena o processo e e dono do estado da Saga. Stock controla reservas de inventario; Payment Worker simula autorizacao e reversao. Cada servico mantem seu proprio banco.

## Cotacao e criacao do pedido

1. O cliente escolhe SKUs e quantidades.
2. O cliente pede uma cotacao a Order.
3. Order consulta Catalog, grava os precos e quantidades da cotacao e devolve `quoteId` e `expiresAt`.
4. A cotacao vale cinco minutos. Se expirar, Order devolve `409 Conflict`; o cliente recebe os novos precos e precisa confirmar uma nova cotacao.
5. O cliente cria o pedido usando `quoteId` e `Idempotency-Key`. A mesma chave repetida retorna o resultado original, sem criar outro pedido.
6. Order persiste o pedido e uma mensagem de saida na Outbox na mesma transacao e responde `202 Accepted` com `orderId`.

## Reserva, pagamento e confirmacao

```mermaid
sequenceDiagram
    participant C as Cliente
    participant O as Order / Saga
    participant S as Stock
    participant P as Payment Worker
    participant R as RabbitMQ

    C->>O: Criar pedido (quoteId, Idempotency-Key)
    O-->>C: 202 Accepted (orderId)
    O->>R: ReserveStock (via Outbox)
    R->>S: ReserveStock
    alt Todos os SKUs reservados
        S->>R: StockReserved (expiresAt)
        R->>O: StockReserved
        O->>R: PaymentRequested (via Outbox)
        R->>P: PaymentRequested
        alt Pagamento aprovado
            P->>R: PaymentSucceeded
            R->>O: PaymentSucceeded
            O->>R: ConfirmStockReservation (via Outbox)
            R->>S: ConfirmStockReservation
            alt Reserva ainda confirmavel
                S->>R: StockReservationConfirmed
                R->>O: StockReservationConfirmed
                O-->>C: Pedido Confirmed em consulta
            else Reserva expirada
                S->>R: StockReservationExpired
                R->>O: StockReservationExpired
                O->>R: PaymentReversalRequested (via Outbox)
                R->>P: PaymentReversalRequested
                P->>R: PaymentReversed
                R->>O: PaymentReversed
                O-->>C: Pedido Pending durante compensacao; Cancelled apos conclusao
            end
        else Pagamento recusado
            P->>R: PaymentFailed
            R->>O: PaymentFailed
            O->>R: ReleaseStockReservation (via Outbox)
            R->>S: ReleaseStockReservation
            S->>R: StockReservationReleased
            R->>O: StockReservationReleased
            O-->>C: Pedido Cancelled em consulta
        end
    else Estoque insuficiente
        S->>R: StockRejected
        R->>O: StockRejected
        O-->>C: Pedido Rejected em consulta
    end
    opt Prazo da reserva vence sem resultado de pagamento
        O->>R: PaymentReversalRequested (via Outbox; cancelar ou reverter)
        R->>P: PaymentReversalRequested
        P->>R: PaymentReversalCompleted
        R->>O: PaymentReversalCompleted
        Note over O,S: Stock expira/libera a reserva e Order nunca confirma o pedido
    end
```

Os nomes acima descrevem intencoes e ainda podem mudar durante o desenho dos contratos. A confirmacao da reserva e uma etapa separada para tratar o intervalo entre a aprovacao do pagamento e a confirmacao final do inventario.

`PaymentFailed` e um resultado definitivo sem cobranca e leva a liberacao da reserva. Timeout e diferente: Order nao sabe se o processamento do worker terminou. Nesse caso, Order nao confirma o pedido, deixa Stock expirar/liberar a reserva e pede ao Payment Worker para cancelar uma tentativa ainda pendente ou reverter uma tentativa aprovada. Se `PaymentSucceeded` chegar depois do timeout, a Saga tambem pede a reversao antes de encerrar a compensacao.

## Regras de confiabilidade

- Order grava alteracoes de estado e mensagens de saida pela Outbox na mesma transacao.
- Stock e Payment Worker tambem precisam de Outbox quando alteram estado local e publicam uma resposta.
- Consumidores deduplicam por `messageId` ou chave de negocio e tornam comandos de confirmar/liberar seguros para repeticao.
- Publisher confirms confirmam que o broker aceitou a publicacao; ack manual ocorre depois do processamento e registro duravel.
- Falhas transientes podem ser repetidas; mensagens que excedem a politica seguem para dead-letter queue e alertam operacao.
- Um timeout nao prova que o pagamento falhou. Order registra resultado desconhecido, nao confirma o pedido e coordena cancelamento/reversao; um sucesso tardio tambem e revertido.
- A expiracao da reserva persiste no banco e precisa continuar funcionando depois de reinicio do processo.

## Estados

Os estados visiveis ao cliente sao `Pending`, `Confirmed`, `Rejected` e `Cancelled`. `Pending` cobre espera por estoque, pagamento e compensacao. Order so muda para `Cancelled` depois de a liberacao do estoque e, quando aplicavel, a reversao/cancelamento do pagamento estarem concluidos. Os estados internos da Saga (reserva, pagamento, confirmacao e compensacao pendente) ainda serao definidos em decisao propria.

## Fora do MVP

- Provedor de pagamento real, captura financeira real ou estorno financeiro real.
- Entrega, calculo de frete, notificacao por e-mail e interface web.
