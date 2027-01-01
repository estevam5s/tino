export const PERGUNTAS: [string, string][] = [
  ["O que é o Tino?", "Uma tela de conversa com inteligência artificial em português. Você escolhe o modelo: um que roda no próprio servidor, pelo Ollama, ou um da nuvem, como NVIDIA, Gemini, Grok, OpenAI e Claude, com a sua chave."],
  ["Posso criar uma conta?", "Não. O Tino é de uso particular de quem o mantém e não tem cadastro. Este site mostra o que ele faz."],
  ["Qual a diferença entre Conversa, Pesquisa e Agente?", "Em Conversa, o modelo responde com o que sabe. Em Pesquisa, ele procura na internet e cita as páginas. Em Agente, ele cria arquivos e roda comandos num contêiner separado, sem acesso aos outros sistemas do servidor."],
  ["Ele faz arquivo do Word e do Excel?", "Faz. As ferramentas Documentos e Planilhas gravam .docx e .xlsx de verdade, abrem de novo para conferir e deixam para baixar. Revise o texto e as fórmulas antes de usar."],
  ["As tarefas agendadas rodam com a página fechada?", "Rodam. Quem trabalha é o servidor, na hora marcada. A resposta fica na conversa da tarefa."],
  ["Os modelos do servidor são rápidos?", "Não muito. O servidor não tem placa de vídeo. Nas medições de 31 de dezembro de 2026, o qwen3.5:2b escreveu cerca de 9 pedaços de palavra por segundo e o lfm2.5-thinking, cerca de 18. Com modelos da nuvem a resposta sai muito mais depressa."],
  ["A conversa sai do servidor?", "Com um modelo do Ollama no modo Conversa, não. Com um modelo da nuvem, a mensagem e os anexos vão para o provedor escolhido. No modo Pesquisa, os termos da busca vão para o serviço de busca."],
  ["Ele guarda a minha chave de API?", "Sim, no servidor do Tino. Depois de guardada, ela não volta para a tela. Dá para apagar a qualquer momento em Modelos e chaves."],
  ["Ele abre o que cria?", "Páginas, jogos e desenhos abrem ao lado da conversa, num quadro isolado, sem acesso à internet nem à conta. Dá para ver o código, copiar, baixar e guardar na Biblioteca."],
  ["Ele entende imagem e PDF?", "Depende do modelo. Na lista, os que entendem imagem têm um olho. Arquivos de texto, planilhas CSV e código servem em qualquer um."],
  ["Posso confiar nas respostas?", "Confira o que for importante. Modelos erram, inclusive com voz de quem tem certeza."],
  ["Quem faz?", "Estevam Souza, em Florianópolis. Por trás está a ttyai, o agente de IA do mesmo autor, feito sobre o opencode. O movimento do personagem usa a biblioteca aberta bible-strong avatar; o desenho é próprio."],
];
