/** Pedidos prontos. Aparecem na tela inicial e quando se escreve "/" na caixa. O traço marca onde a pessoa completa. */
export type Pedido = { nome: string; titulo: string; texto: string; modo?: "conversa" | "pesquisa" | "agente" };
export const GRUPOS: { nome: string; icone: string; pedidos: Pedido[] }[] = [
  { nome: "Escrever", icone: "pena", pedidos: [
    { nome: "email", titulo: "Escrever um e-mail", texto: "Escreva um e-mail curto e educado para ___ sobre ___. Me dê duas versões, uma formal e uma próxima." },
    { nome: "revisar", titulo: "Revisar um texto", texto: "Revise o texto abaixo. Corrija os erros, mantenha o meu jeito de escrever e liste o que mudou.\n\n" },
    { nome: "resumir", titulo: "Resumir", texto: "Resuma o texto abaixo em cinco linhas e destaque prazos, valores e decisões.\n\n" },
    { nome: "traduzir", titulo: "Traduzir", texto: "Traduza para o português do Brasil, com naturalidade, e explique as expressões difíceis.\n\n" } ] },
  { nome: "Aprender", icone: "livro", pedidos: [
    { nome: "explicar", titulo: "Explicar do zero", texto: "Explique ___ para quem nunca ouviu falar. Comece por um exemplo do dia a dia e termine com três perguntas para eu testar se entendi." },
    { nome: "estudar", titulo: "Montar um plano de estudo", texto: "Monte um plano de quatro semanas para eu aprender ___ estudando ___ minutos por dia. Uma tarefa prática por semana." },
    { nome: "perguntar", titulo: "Me faça perguntas", texto: "Quero estudar ___. Faça uma pergunta por vez, espere a minha resposta, corrija e siga aumentando a dificuldade." } ] },
  { nome: "Código", icone: "codigo", pedidos: [
    { nome: "codigo", titulo: "Entender um código", texto: "Explique o que este código faz, linha a linha onde for difícil, e aponte erros e riscos.\n\n```\n\n```" },
    { nome: "erro", titulo: "Resolver um erro", texto: "Estou com o erro abaixo. Diga a causa mais provável, como confirmar e como corrigir.\n\n" },
    { nome: "sql", titulo: "Escrever uma consulta SQL", texto: "Escreva uma consulta SQL para ___. As tabelas são: ___. Explique em uma frase cada parte." } ] },
  { nome: "Criar", icone: "tela", pedidos: [
    { nome: "pagina", titulo: "Página da web", texto: "Crie uma página da web completa, em um único arquivo HTML, bonita no computador e no celular, sobre ___." },
    { nome: "slides", titulo: "Apresentação", texto: "Crie uma apresentação em um único arquivo HTML, com setas do teclado para trocar de slide, sobre ___. Oito slides, pouco texto em cada um." },
    { nome: "jogo", titulo: "Jogo pequeno", texto: "Crie um jogo da memória com animais em um único arquivo HTML, que funcione com mouse, toque e teclado." },
    { nome: "desenho", titulo: "Desenho em SVG", texto: "Desenhe em SVG, com formas simples e poucas cores, ___." } ] },
  { nome: "Pesquisar", icone: "lupa", pedidos: [
    { nome: "pesquisa", titulo: "Pesquisar com fontes", texto: "Pesquise ___ e escreva um resumo com as fontes, as datas e o que ainda é dúvida.", modo: "pesquisa" },
    { nome: "comparar", titulo: "Comparar opções", texto: "Compare ___ e ___ em uma tabela: preço, vantagens, limites e para quem serve. Cite as fontes.", modo: "pesquisa" } ] },
  { nome: "Fazer", icone: "maquina", pedidos: [
    { nome: "planilha", titulo: "Analisar uma planilha", texto: "Leia a planilha que anexei, confira se os dados fazem sentido e me diga as três coisas mais importantes. Salve um resumo em arquivo.", modo: "agente" },
    { nome: "programa", titulo: "Fazer um programa e testar", texto: "Escreva um programa em Python que ___. Rode, teste com exemplos e corrija até funcionar.", modo: "agente" } ] },
];
export const PEDIDOS = GRUPOS.flatMap((g) => g.pedidos);
