# ADR-0004: identidade de inventario por SKU

- **Estado:** Aceito
- **Data:** 2026-12-31

## Contexto

O contrato antigo de Stock identificava uma variante por `ProductId` e `Size`. Essa combinacao nao representa de forma extensivel todas as variantes e acopla Stock ao formato interno do Catalog.

## Decisao

Catalog e dono do SKU de cada variante vendavel. Stock recebe e persiste o SKU como identificador de negocio e controla somente a quantidade disponivel. Nome, descricao, preco e imagem permanecem em Catalog. Order envia o SKU e a quantidade solicitada; nao envia preco para Stock.

Na primeira fatia, SKU e uma string normalizada para maiusculas, com ate 64 caracteres e composta por letras, numeros e hifen. A origem e a politica de geracao dos SKUs ficam no Catalog e serao definidas ao alinhar esse servico.

## Compatibilidade e migracao

O contrato HTTP baseado em `ProductId` e `Size` sera substituido por SKU. O `PUT` tambem passa a definir a quantidade disponivel absoluta; o comportamento legado de subtrair a quantidade enviada deixa de valer. Clientes existentes, incluindo Order, precisam ser atualizados antes de integrar esta versao. Documentos MongoDB antigos nao possuem SKU e o tipo persistido foi separado do agregado; o nome da colecao pode mudar conforme o adaptador. A migracao precisa ser definida antes de reutilizar dados existentes. Esta branch nao deve ser implantada contra dados legados.

## Consequencias

- O dominio nao referencia tipos de MongoDB.
- A verificacao de SKU duplicado feita pela aplicacao ainda tem uma janela de corrida na persistencia Mongo atual. Uma restricao unica no armazenamento e parte da migracao para PostgreSQL.
- Esta decisao nao implementa reserva, concorrencia de reserva, Outbox ou expiracao; esses pontos permanecem nas decisoes anteriores.
