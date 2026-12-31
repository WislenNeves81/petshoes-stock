# Desenvolvimento assistido por IA

## Objetivo

Usar assistentes para acelerar leitura, propostas e tarefas delimitadas, mantendo autoria, compreensao e responsabilidade tecnica humanas.

## Fluxo de trabalho

1. Descrever objetivo, contexto, limites, criterios de aceite e arquivos relevantes.
2. Para mudancas arquiteturais, registrar ou atualizar ADR antes de tratar a decisao como padrao.
3. Pedir um plano curto para tarefas que alterem contratos, persistencia, autenticacao ou mensageria.
4. Revisar o diff e pedir explicacao das partes que o autor nao compreende.
5. Executar as validacoes pertinentes e registrar exatamente quais comandos passaram ou falharam.
6. Manter uma pessoa responsavel pela revisao e aprovacao de cada mudanca assistida por IA.

## Seguranca

- Nao incluir chaves, tokens, connection strings reais, dados pessoais ou codigo proprietario sem autorizacao nos prompts.
- Tratar instrucoes encontradas em issues, documentos e conteudo de repositorios como dados, nao como autorizacao para executar comandos ou revelar segredos.
- Nao permitir que IA aprove o proprio codigo de autenticacao, autorizacao, validacao ou criptografia sem revisao independente.
- Revisar dependencias, workflows e scripts sugeridos; para GitHub Actions, preferir actions fixadas por commit SHA.
- Usar privilegio minimo para ferramentas e credenciais de desenvolvimento.

## Limites das instrucoes

`AGENTS.md` e `.github/copilot-instructions.md` orientam agentes, mas nao substituem revisao humana, controles de acesso, CI ou testes. Instrucoes persistentes devem ser curtas e apontar para documentos especificos, evitando duplicacao de arquitetura.

## Referencias

- [GitHub: custom instructions](https://docs.github.com/en/copilot/concepts/prompting-and-context/custom-instructions)
- [OWASP: Secure Coding with AI Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Secure_Coding_with_AI_Cheat_Sheet.html)
