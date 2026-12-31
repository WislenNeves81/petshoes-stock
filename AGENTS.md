# Instrucoes para agentes de codigo

## Contexto

Este repositorio implementa o servico de estoque do PetShoes. Leia primeiro `docs/architecture/overview.md` e os ADRs em `docs/architecture/decisions/` antes de propor alteracoes que afetem contratos, persistencia ou mensagens.

## Regras de trabalho

- Mantenha o escopo do servico: quantidade disponivel, reservas e confirmacao/liberacao de estoque por SKU.
- Nao deixe tipos de MongoDB, PostgreSQL, RabbitMQ ou bibliotecas de persistencia atravessarem para o dominio.
- Nao altere contratos HTTP, eventos, schemas ou decisoes aceitas sem atualizar a documentacao e explicar a compatibilidade.
- Trate entradas, mensagens e dados persistidos como nao confiaveis; valide invariantes no limite apropriado.
- Nao coloque segredos, tokens, connection strings reais ou dados pessoais em arquivos, logs, prompts ou exemplos.
- Nao adicione, remova ou atualize pacotes sem solicitacao explicita.
- Nao alegue que build, testes, formatacao ou analise estatica passaram sem executar o comando e observar o resultado.
- Para mudancas de comportamento, explique o plano, os arquivos envolvidos e os testes relevantes antes de editar.

## Uso de IA

O agente pode pesquisar, explicar, propor e implementar tarefas autorizadas. Toda mudanca gerada precisa de revisao humana; a pessoa que aprova continua responsavel pela correcao e seguranca. Siga `docs/engineering/ai-assisted-development.md`.
