# ADR-0001: reserva de inventario por SKU

- **Estado:** Aceito
- **Data:** 2026-12-28

## Contexto

Um pedido pode conter varios produtos/variantes e quantidades. O pagamento e assincrono e pode falhar ou demorar. Confirmar estoque apenas depois do pagamento permite que pedidos concorrentes disputem as mesmas unidades.

## Decisao

Stock e dono do inventario por SKU. Uma solicitacao reserva todos os itens ou rejeita o conjunto inteiro. A reserva expira cinco minutos depois de confirmada. Order coordena a Saga: pede a reserva, inicia o pagamento, confirma a reserva em caso de pagamento aprovado e solicita liberacao em caso de recusa ou timeout. Um pagamento aprovado depois de a reserva expirar leva Order a solicitar uma reversao simulada ao Payment Worker e aguardar sua confirmacao.

## Consequencias

- Stock precisa proteger atualizacoes concorrentes e manter identificador de reserva, estado e horario de expiracao.
- A expiracao precisa sobreviver a reinicios do processo; nao pode depender apenas de timer em memoria.
- Confirmar/liberar uma reserva e mensagens repetidas devem ser idempotentes.
- Order persiste o estado da Saga e o cliente acompanha o pedido de forma assincrona.
- O prazo de cinco minutos e uma regra inicial do portfolio, nao uma afirmacao universal de mercado.
- A reversao de pagamento e simulada; nao existe integracao com provedor financeiro real no MVP.
- A sequencia conceitual esta em [order-payment-inventory-saga.md](../flows/order-payment-inventory-saga.md); nomes de mensagens e estados ainda nao sao contratos finais.

## Alternativas consideradas

- Decrementar estoque so depois do pagamento: rejeitado para o fluxo inicial porque permite sobre-venda durante o processamento assincrono.
- Reservar parcialmente os itens: rejeitado; a primeira versao trata o conjunto como indivisivel.
