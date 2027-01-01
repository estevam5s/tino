# Tino

Tela de conversa com IA em português: modelos do Ollama no próprio servidor ou da nuvem, com a chave de quem usa. Por trás roda a [ttyai](https://github.com/estevam5s/ttyai).

No ar: https://tino.77-216-203-35.sslip.io (uso particular, sem cadastro).

- `src/app/(site)`: páginas públicas, suporte e documentos legais.
- `src/app/(app)`: conversa, conversas, projetos, criações, modelos e chaves, ajustes.
- `src/app/api/motor`: ponte com o motor. Só passam as rotas da lista.
- `src/app/api/ollama`: listar, baixar e apagar modelos, com limite de tamanho.
- `deploy/motor.sh`: Ollama e motor na VPS. `deploy/deploy.sh`: o site.

Três modos: Conversa (sem ferramentas), Pesquisa (internet) e Agente (arquivos e comandos, em contêiner separado).

Provas: `npm run testes`; com o site e o motor ligados, `node testes/telas.mjs`, `node testes/menu.mjs` e `node testes/uso.mjs nuvem|local|arquivos|pesquisa|agente`.
