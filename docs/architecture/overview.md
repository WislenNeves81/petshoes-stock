# PetShoes Stock — visao arquitetural

**Estado:** documento inicial de arquitetura-alvo. A implementacao atual ainda nao corresponde integralmente a este desenho.

## Responsabilidade

Stock e dono da quantidade disponivel e das reservas de cada SKU/variante. Catalog e dono dos dados de apresentacao e do preco. Order coordena o processo de compra; Stock nao decide o estado do pagamento.

Uma reserva com varios SKUs e atomica dentro do servico: ou todos os itens sao reservados, ou nenhum fica reservado. A reserva dura cinco minutos a partir da confirmacao pelo Stock. Pagamento recusado ou timeout leva Order a pedir liberacao. Pagamento aprovado leva Order a pedir confirmacao da reserva. Resultado de pagamento tardio e compensado pelo fluxo coordenado por Order.

## Dependencias-alvo

```mermaid
flowchart LR
    API[HTTP API] --> App[Application]
    App --> Domain[Domain]
    Infra[Infrastructure] --> App
    Infra --> DB[(PostgreSQL do Stock)]
    Infra --> MQ[RabbitMQ]
    Order[Order / Saga] -->|comandos de reserva e confirmacao| MQ
    MQ --> Infra
    Infra -->|resultados de reserva| Order
```

As dependencias de banco e mensageria ficam em Infrastructure. O projeto `PetShoes.Stock.Domain` inicia a separacao real do dominio; Application, Infrastructure e API ainda estao hospedados no projeto da API e serao extraidos em etapas posteriores. Os nomes das pastas, sozinhos, nao garantem essas fronteiras.

## Persistencia e mensagens

- PostgreSQL e a base relacional candidata do Stock; cada servico tera seu proprio banco.
- `Marraia.Postgres` e candidato para Infrastructure, condicionado a revisao do pacote e confirmacao de compatibilidade com .NET 10.
- RabbitMQ e o broker. O fluxo novo usara o cliente oficial `RabbitMQ.Client`, sem `Marraia.Queue`.
- Mensagens iniciais usam JSON com contratos versionados e metadados de correlacao.
- A publicacao usa Outbox transacional; consumidores devem tolerar entrega repetida. Confirmacoes do publisher, ack manual, retry e dead-letter queue fazem parte do desenho de confiabilidade.

## Questoes ainda abertas

- Modelo de persistencia de estoque e reservas e estrategia de concorrencia para evitar oversell.
- Contratos e nomes finais das mensagens.
- Revisao dos pacotes Marraia candidatos antes da adocao; os READMEs fornecidos documentam suporte ate .NET 10.
- Limites de API HTTP do Stock e autorizacao para chamadas internas.

## Documentos relacionados

- [ADR-0001 — reserva de inventario](decisions/ADR-0001-inventory-reservation.md)
- [ADR-0002 — PostgreSQL e biblioteca de acesso](decisions/ADR-0002-storage.md)
- [ADR-0003 — RabbitMQ e confiabilidade](decisions/ADR-0003-messaging.md)
- [Fluxo da Saga de pedido, estoque e pagamento](flows/order-payment-inventory-saga.md)
- [Desenvolvimento assistido por IA](../engineering/ai-assisted-development.md)
- [ADR-0004: identidade de inventario por SKU](decisions/ADR-0004-stock-sku-contract.md)
