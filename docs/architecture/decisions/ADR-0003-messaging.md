# ADR-0003: RabbitMQ com cliente oficial e eventos JSON

- **Estado:** Aceito
- **Data:** 2026-12-28

## Contexto

Stock participa de um processo coordenado por Order. A equipe quer aprender o modelo de entrega do RabbitMQ sem depender da biblioteca corporativa `Marraia.Queue` nem de uma abstracao que esconda os conceitos do broker.

## Decisao

- Usar RabbitMQ e o pacote oficial `RabbitMQ.Client` diretamente em Infrastructure.
- Usar JSON com contratos explicitos e versionados no fluxo inicial.
- Registrar mudanca de estado e mensagem de saida pela Outbox na mesma transacao local.
- Consumidores devem ser idempotentes. O fluxo deve tratar publisher confirms, ack manual, retry e dead-letter queue.
- Configurar identidade e permissoes do RabbitMQ por servico; segredos ficam fora do repositorio. TLS e necessario fora do ambiente local.

## Consequencias

- O time aprende exchanges, queues, bindings, routing keys, confirmacoes, acks e redelivery.
- A implementacao tera mais codigo de infraestrutura que usando um framework de alto nivel.
- JSON facilita inspecao e depuracao, mas exige disciplina de compatibilidade de contratos.
- Protobuf continua uma alternativa documentada para futura comparacao; o formato, por si so, nao fornece autenticacao, confidencialidade ou integridade.

## Alternativas

- `Marraia.Queue`: nao usar no fluxo novo; pode ser estudada em comparacao separada.
- MassTransit: nao usar no fluxo inicial; foi uma fonte de atrito na experiencia anterior e nao e necessario para aprender o cliente/broker.
- Protobuf: nao escolhido para a primeira versao; pode ser reavaliado se houver necessidade de contratos gerados ou interoperabilidade binaria.
