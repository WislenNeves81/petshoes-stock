# ADR-0002: PostgreSQL como armazenamento do Stock

- **Estado:** Aceito como direcao; biblioteca pendente de verificacao
- **Data:** 2026-12-28

## Contexto

Reservas alteram quantidades sob concorrencia e precisam de transacoes locais confiaveis. O servico de estoque deve possuir os proprios dados e nao compartilhar tabelas com Order ou Catalog.

## Decisao

Stock usara PostgreSQL, com banco proprio. `Marraia.Postgres` e a candidata para o adaptador de Infrastructure, mantendo tipos e APIs da biblioteca fora do Domain e da Application. A solucao mirara .NET 10 LTS para alinhar a versao alvo aos READMEs das bibliotecas Marraia fornecidos. A adocao do pacote continua condicionada a revisao de API, manutencao, seguranca e adequacao; a compatibilidade do framework, por si so, nao valida a biblioteca.

## Consequencias

- O adaptador MongoDB existente e transitorio nesta etapa; a implementacao ainda nao migrou para PostgreSQL.
- O desenho de reserva deve usar uma transacao local e uma estrategia explicita de concorrencia.
- A tabela/registro de Outbox deve compartilhar a transacao que grava a reserva e registra mensagens a publicar.
- O projeto deve poder substituir a biblioteca sem alterar regras de dominio.
- Nao usar leitura de replica para decidir disponibilidade sem considerar atraso de replicacao.

## Alternativas

- MySQL: banco relacional valido, mas nao escolhido para este servico; o portfolio usara PostgreSQL nos servicos transacionais para reduzir variacao operacional e comparar com MongoDB em Identity.
- Driver/Npgsql e Dapper diretamente: alternativa a revisitar se a biblioteca nao for compativel, ocultar recursos necessarios ou dificultar manutencao/testes.
