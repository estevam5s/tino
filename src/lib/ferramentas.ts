/** Atalhos da tela inicial. Cada um é um modo com instruções próprias no motor (deploy/ttyai.json). */
export type Ferramenta = { id: string; nome: string; curto: string; dica: string; icone: string; maquina?: boolean; exemplos: [string, string][] };
export const FERRAMENTAS: Ferramenta[] = [
  { id: "tresd", nome: "3D", curto: "Cena em 3D que gira na tela", dica: "Descreva o objeto ou a cena que você quer ver em 3D", icone: "cubo", exemplos: [
    ["Farol na ilha", "Um farol numa ilha pequena, com mar em volta, pedras e a luz girando à noite."],
    ["Sistema solar", "O sistema solar com os planetas em órbita, nomes ao tocar e velocidade ajustável."],
    ["Cadeira de madeira", "Uma cadeira de madeira simples, com medidas de uma cadeira de verdade, para eu girar e ver por baixo."],
    ["Barco de pesca", "Um barco de pesca artesanal de Florianópolis, colorido, balançando na água."]] },
  { id: "slides", nome: "Slides", curto: "Apresentação pronta para mostrar", dica: "Sobre o que é a apresentação, para quem e quantos slides", icone: "slides", exemplos: [
    ["Aula", "Uma aula de 8 slides sobre como funciona a fotossíntese, para alunos do nono ano."],
    ["Proposta", "Uma proposta comercial de 6 slides para um sistema de agendamento em clínicas."],
    ["Resultado do mês", "Um modelo de apresentação de resultados do mês, com espaço para eu trocar os números."],
    ["História", "A história do computador em 10 slides, um marco por slide, com a data grande."]] },
  { id: "profunda", nome: "Pesquisa aprofundada", curto: "Lê várias fontes e entrega um relatório", dica: "O que você quer investigar a fundo?", icone: "lupa", exemplos: [
    ["Comparar produtos", "Compare as bombas de calor de piscina vendidas no Brasil: consumo, preço e garantia."],
    ["Lei e prazos", "O que mudou na LGPD para pequenas empresas e quais são os prazos em vigor."],
    ["Saúde", "O que os estudos recentes dizem sobre trabalhar em pé o dia todo."],
    ["Mercado", "Tamanho e principais empresas do mercado de sistemas para restaurantes no Brasil."]] },
  { id: "app", nome: "Criar app", curto: "Programa completo numa página", dica: "Que aplicativo você quer? Diga o que ele precisa fazer", icone: "martelo", exemplos: [
    ["Controle de gastos", "Um controle de gastos por categoria, com total do mês, gráfico e dados guardados no arquivo que eu baixar."],
    ["Divisor de conta", "Um divisor de conta de restaurante: pessoas, itens de cada um, taxa de serviço e o valor do Pix."],
    ["Cronômetro de estudo", "Um cronômetro de estudo com pausas, metas do dia e som baixinho no fim."],
    ["Jogo da cobrinha", "O jogo da cobrinha com fases, placar e controle por toque."]] },
  { id: "documento", nome: "Documentos", curto: "Arquivo do Word de verdade", dica: "Que documento você precisa?", icone: "documento", maquina: true, exemplos: [
    ["Contrato simples", "Um contrato de prestação de serviço de TI, com campos para eu preencher."],
    ["Ata de reunião", "Um modelo de ata de reunião com pauta, decisões, responsáveis e prazos."],
    ["Procedimento", "Um procedimento passo a passo para abrir e fechar um restaurante."],
    ["Currículo", "Um currículo de uma página. Me pergunte o que faltar antes de escrever."]] },
  { id: "planilha", nome: "Planilhas", curto: "Arquivo do Excel com fórmulas", dica: "O que a planilha deve calcular ou organizar?", icone: "planilha", maquina: true, exemplos: [
    ["Fluxo de caixa", "Um fluxo de caixa de 12 meses com entradas, saídas, saldo e gráfico."],
    ["Escala de trabalho", "Uma escala mensal para 8 pessoas em turnos 6 por 1, que avisa quando alguém passa das horas."],
    ["Estoque", "Um controle de estoque com entrada, saída, saldo e aviso de estoque mínimo."],
    ["Ficha técnica", "Uma ficha técnica de prato com custo por porção e preço sugerido."]] },
  { id: "dados", nome: "Analisar dados", curto: "Lê a sua planilha e responde com gráfico", dica: "Anexe a planilha e diga o que quer descobrir", icone: "grafico", maquina: true, exemplos: [
    ["Três achados", "Leia a planilha que anexei, confira se os dados fazem sentido e me diga as três coisas mais importantes."],
    ["Comparar meses", "Compare os meses da planilha que anexei e mostre num gráfico o que subiu e o que caiu."],
    ["Limpar", "Limpe a planilha que anexei: tire repetidos, acerte datas e valores e me devolva o arquivo corrigido."]] },
  { id: "aft", nome: "Programar em Aft", curto: "Escreve, confere e roda na linguagem Aft", dica: "O que você quer fazer ou entender na Aft?", icone: "aft", maquina: true, exemplos: [
    ["Começar do zero", "Me ensine a Aft em cinco passos, com um programa pequeno em cada um. Rode cada programa e mostre a saída."],
    ["Uma API com testes", "Crie uma API em Aft com o Kiln para cadastrar e listar produtos, com testes, e rode os testes."],
    ["Entender um erro", "Explique o erro AFT0103 da Aft, mostre um código que causa e o conserto."],
    ["Um agente em Aft", "Faça em Aft um agente com uma ferramenta que soma despesas, usando o modelo simulado para testar sem chave."]] },
  { id: "traduz", nome: "Traduzir", curto: "Natural, com o que ficou em dúvida", dica: "Cole o texto e diga para qual língua", icone: "lingua", exemplos: [
    ["E-mail em inglês", "Traduza para o inglês, com tom de trabalho, mantendo o sentido:\n\n"],
    ["Explicar expressões", "Traduza para o português do Brasil e explique as expressões difíceis:\n\n"]] },
];
export const ferramenta = (id?: string) => FERRAMENTAS.find((f) => f.id === id);
/** Pergunta sobre a linguagem Aft na conversa comum: o motor atende com a documentação dela à mão. */
export const falaDeAft = (t: string) => /\.aft\b|\baft\.toml\b|\bArcane\.[A-Z]|\bAFT\d{4}\b|(^|[\s"'`(])aft-lang\b|\b(linguagem|em|na|da|de|com|o que é|sobre|a) (a )?["'`]?aft\b|```aft|\baft (run|check|test|new|fmt|guia|mcp|explain|praticar|build)\b/i.test(t);
