/** Documentos legais do Tino. [nome](endereço) vira link e `isto` vira código.
 *  Só descreve o que existe hoje: mudou o sistema, mude aqui. Não é parecer jurídico. */
export type Secao = { h: string; p?: string[]; l?: string[] };
export type DocLegal = { slug: string; titulo: string; resumo: string; secoes: Secao[] };
export const LEGAL_DATA = "1º de janeiro de 2027";
export const LEGAL_ISO = "2027-01-01";
const CONTATO = "[página de suporte](/suporte)";
export const LEGAL: DocLegal[] = [
  { slug: "termos", titulo: "Termos de Uso", resumo: "O que é o Tino, quem pode usar e o que não fazer.", secoes: [
    { h: "1. O que é", p: ["O Tino é uma tela de conversa com modelos de inteligência artificial, mantida por Estevam Souza, pessoa física, no Brasil. Por trás dele roda a [ttyai](https://ttyai.77-216-203-35.sslip.io), feita sobre o opencode, e o Ollama. Não há vínculo com quem mantém esses programas."] },
    { h: "2. Quem pode usar", p: ["O site é aberto. O aplicativo é de uso particular, sem cadastro e sem cobrança. Quem recebeu acesso responde pela própria senha, pelas chaves que guardar e pelo que pedir."] },
    { h: "3. Os modelos", p: ["As respostas vêm do modelo escolhido. Os da nuvem têm termos, preço e limites próprios. Modelos erram, inclusive com segurança na voz. Confira antes de usar em decisão jurídica, médica ou financeira."] },
    { h: "4. O modo Agente", p: ["Nesse modo o modelo cria arquivos e roda comandos num contêiner separado. Revise o que ele fez antes de levar para outro lugar."] },
    { h: "5. O que não pode", l: ["Usar o Tino para invadir, derrubar, enganar ou prejudicar alguém.", "Tentar entrar sem autorização ou procurar falhas sem combinar antes.", "Colocar dados de outras pessoas sem ter direito a isso."] },
    { h: "6. Garantia e responsabilidade", p: ["O serviço é entregue como está. Isso não afasta a responsabilidade por dolo ou culpa nem os direitos que a lei brasileira não permite retirar."] },
    { h: "7. Mudanças, lei e foro", p: ["Mudou o texto, muda a data no topo. Vale a lei brasileira. O foro é o de Florianópolis, Santa Catarina, sem tirar do consumidor o direito de usar o da própria cidade."] } ] },
  { slug: "privacidade", titulo: "Política de Privacidade", resumo: "O que o site e o aplicativo fazem com dados.", secoes: [
    { h: "1. Quem é responsável", p: [`Estevam Souza, desenvolvedor, pessoa física, no Brasil. Fale pela ${CONTATO}.`] },
    { h: "2. Quem visita o site", p: ["O site conta páginas vistas com um medidor próprio, sem cookie e sem identificar a pessoa. O servidor registra IP, horário e endereço pedido, para segurança e para resolver defeitos. Base legal: legítimo interesse (LGPD, art. 7º, IX).", "O que você escreve na caixa da página inicial fica só no seu navegador até você entrar e enviar."] },
    { h: "3. Quem escreve", p: ["Formulário: nome, e-mail, assunto e mensagem, para responder.", "Chat: o que você escrever, os arquivos que mandar e o e-mail, se deixar. Fica no servidor de atendimento do responsável (Chatwoot, na Contabo). Não mande senha, chave nem documento."] },
    { h: "4. Quem usa o aplicativo", l: ["Nome, e-mail, o resumo da senha e, se você puser, a foto da conta.", "Endereços IP que você mandar bloquear.", "Sessões e tentativas de login: IP, navegador, data e hora (Marco Civil da Internet, art. 15).", "Registro de ações como apagar conversa, baixar modelo e guardar chave.", "Conversas, anexos, projetos, tarefas agendadas e arquivos criados, guardados no contêiner do motor.", "Chaves de API dos provedores que você ligar.", "Aplicativo de computador ou celular: o nome do aparelho, o sistema, o IP e a data em que foi ligado. O passe e as últimas conversas ficam guardados no próprio aparelho, e saem quando você sai da conta nele.", "Downloads do aplicativo: só a quantidade por dia e por sistema, sem ligar a quem baixou."] },
    { h: "5. Para onde vai a conversa", l: ["Modelo do Ollama, no modo Conversa: fica no servidor.", "Modelo da nuvem: a mensagem, o histórico da conversa e os anexos vão para o provedor escolhido.", "Plugins: o serviço que você ligar recebe o que a ferramenta dele pedir e a chave de acesso que você informou.", "Modos Pesquisa e Agente: os termos da busca e o endereço das páginas abertas saem para a internet.", "Ditado: a transcrição é feita pelo navegador, que pode mandar o áudio ao serviço de voz dele. O Tino recebe só o texto."] },
    { h: "6. Com quem os dados passam", p: ["Nada é vendido, usado para anúncio ou para treinar modelo por nós. O servidor é da Contabo, empresa alemã, e fica na Europa."] },
    { h: "7. Fora do Brasil", p: ["O servidor fica na Europa e provedores de modelo podem estar em outros países. A transferência segue os arts. 33 a 36 da LGPD."] },
    { h: "8. Por quanto tempo", p: ["Os prazos estão em [Retenção e Descarte](/legal/retencao)."] },
    { h: "9. Seus direitos", p: [`Confirmação, acesso, correção, exclusão e oposição pela ${CONTATO}, com resposta em até 15 dias. Se não ficar satisfeito, procure a [ANPD](https://www.gov.br/anpd).`] } ] },
  { slug: "cookies", titulo: "Política de Cookies", resumo: "O que fica guardado no seu navegador.", secoes: [
    { h: "1. No site", p: ["As páginas públicas não gravam cookie. O tema claro ou escuro, o aviso de que a abertura já tocou e o texto que você começou a escrever ficam no armazenamento do próprio navegador.", "Se você mandar mensagem no chat, o navegador guarda o código da conversa, para continuar de onde parou."] },
    { h: "2. No aplicativo", p: ["São necessários para funcionar. Nenhum é de publicidade."], l: ["`tino_sessao`: mantém você conectado, pelo tempo escolhido em Ajustes (12 horas, se nada for mudado).", "`tino_sessao_etapa`: a segunda etapa do login, por 10 minutos.", "`tino_menu`: se o menu fica fixo ou solto.", "No armazenamento do navegador: o modelo escolhido, o tema, a cor do personagem e os rascunhos."] },
    { h: "3. Como apagar", p: ["Limpe os dados do site nas configurações do navegador."] } ] },
  { slug: "lgpd", titulo: "LGPD: como cumprimos", resumo: "Como a Lei Geral de Proteção de Dados é seguida na prática.", secoes: [
    { h: "1. Papéis", p: ["Estevam Souza é o controlador dos dados de contato, de acesso e dos registros do site. Sobre os dados de outras pessoas que alguém colocar numa conversa, o controlador é quem colocou."] },
    { h: "2. Na prática", l: ["Necessidade: visitar o site não pede conta nem e-mail.", "Transparência: estas páginas dizem o que é tratado e onde fica.", "Segurança: medidas na [Política de Segurança](/legal/seguranca-informacao).", "Escolha: dá para usar só modelos que rodam no servidor."] },
    { h: "3. Bases legais", l: ["Legítimo interesse: segurança e contagem de audiência.", "Execução de contrato ou procedimentos a pedido da pessoa: responder mensagens e dar acesso.", "Obrigação legal: guarda dos registros de acesso."] },
    { h: "4. Cuidado com dado de terceiro", p: ["Mandar dado pessoal a um modelo da nuvem é compartilhar esse dado com o provedor. Para conteúdo sensível, use um modelo do servidor, no modo Conversa."] },
    { h: "5. Encarregado", p: [`Estevam Souza recebe os pedidos pela ${CONTATO} e responde em até 15 dias.`] },
    { h: "6. Incidente", p: ["Se houver risco ou dano relevante, a ANPD e as pessoas afetadas são avisadas em até 3 dias úteis (Resolução CD/ANPD nº 15/2024)."] } ] },
  { slug: "licenca", titulo: "Licença de Uso do Software", resumo: "De quem é cada parte e o que se pode fazer com ela.", secoes: [
    { h: "1. O Tino", p: ["O site, o aplicativo, o nome e o símbolo são de Estevam Souza. Quem recebeu acesso pode usar o aplicativo; não pode revender nem publicar cópia com o mesmo nome."] },
    { h: "2. O que vem de outros", l: ["Motor: ttyai, sobre o opencode, licença MIT (copyright 2025 opencode).", "Ollama: licença MIT.", "Movimento do personagem (@bible-strong/avatar) e cenas 3D (three.js): licença MIT. O desenho do personagem é do Tino.", "Modelos: cada um tem a licença de quem o publicou. Leia a do modelo antes de usar em trabalho pago."] },
    { h: "3. O que você cria", p: ["O Tino não pede direito nenhum sobre as respostas e os arquivos. O provedor do modelo pode ter regras próprias."] },
    { h: "4. Nomes", p: ["Os nomes de provedores e modelos são dos seus donos e aparecem só para identificar."] } ] },
  { slug: "dados", titulo: "Acordo de Tratamento de Dados", resumo: "Quando o aplicativo trata dados em nome de quem usa.", secoes: [
    { h: "1. Quando vale", p: ["Para quem tem acesso e coloca dados pessoais em conversas, projetos ou arquivos."] },
    { h: "2. Papéis", p: ["Quem usa é o controlador. Estevam Souza é o operador e guarda os dados só para o aplicativo funcionar (LGPD, art. 39)."] },
    { h: "3. Obrigações do operador", l: ["Usar os dados só para essa finalidade.", "Manter sigilo.", "Avisar em até 48 horas depois de confirmar um incidente.", "Ajudar a responder titulares e a ANPD."] },
    { h: "4. Suboperadores", l: ["Contabo: servidor, na Europa.", "O provedor do modelo da nuvem escolhido na conversa. Com modelo do Ollama, no modo Conversa, não há outro."] },
    { h: "5. Fim", p: ["Apagada a conversa, ela sai do motor na hora. Os arquivos de um projeto ou tarefa ficam até serem apagados a pedido."] } ] },
  { slug: "retencao", titulo: "Política de Retenção e Descarte de Dados", resumo: "Por quanto tempo cada dado fica.", secoes: [
    { h: "1. Prazos", l: ["Mensagens do formulário: 12 meses.", "Conversas do chat de atendimento: até serem apagadas pelo responsável ou a pedido.", "Sessões e tentativas de login: 6 meses.", "Registro de ações: 12 meses.", "Conversas, projetos e arquivos do aplicativo: até serem apagados por quem usa.", "Chaves de API: até serem apagadas em Modelos e chaves."] },
    { h: "2. Como é apagado", p: ["Uma limpeza automática apaga do banco o que passou do prazo."] },
    { h: "3. Cópias de segurança", p: ["O banco com contas e registros é copiado toda noite e cada cópia dura 14 dias."] } ] },
  { slug: "sla", titulo: "Acordo de Nível de Serviço (SLA)", resumo: "Disponibilidade e atendimento, sem promessa que não dá para cumprir.", secoes: [
    { h: "1. O que cobre", p: ["O site, o aplicativo e as respostas do suporte. Como é gratuito e particular, não há porcentagem garantida nem crédito por parada."] },
    { h: "2. Objetivos", l: ["Site fora do ar: correção no mesmo dia, sempre que possível.", "Mensagem de suporte: resposta em até 5 dias úteis.", "Pedido sobre dados pessoais: até 15 dias.", "Falha de segurança confirmada: tratada antes de tudo."] },
    { h: "3. Velocidade", p: ["Os modelos do servidor usam só o processador, com um limite reservado, para não atrapalhar os outros sistemas. Um pedido por vez; os outros esperam na fila."] },
    { h: "4. Fora deste acordo", p: ["Provedores de modelo, serviço de busca, a sua internet e parada do fornecedor de servidor."] } ] },
  { slug: "seguranca-informacao", titulo: "Política de Segurança da Informação", resumo: "Como as conversas, as chaves e o servidor são protegidos.", secoes: [
    { h: "1. Na entrada", l: ["Sem cadastro aberto. Senha guardada como resumo (scrypt), com bloqueio depois de 5 erros por e-mail ou 20 por IP em 15 minutos.", "Segunda etapa com chave de segurança, biometria, autenticador ou código de recuperação, para quem ligar."] },
    { h: "2. Nas conversas e nas chaves", l: ["O navegador só alcança o motor pelo site, que confere a sessão e uma lista de pedidos permitidos.", "A chave de API guardada não volta para a tela.", "Páginas e desenhos criados pelo modelo abrem num quadro isolado, sem a sessão e sem internet."] },
    { h: "3. No motor", l: ["Roda num contêiner separado, sem privilégio de administrador, sem acesso ao Docker nem aos bancos dos outros sistemas, e com limite de memória e processador.", "O Ollama não tem porta aberta para a internet.", "Modelo maior que a memória reservada é recusado antes de baixar."] },
    { h: "4. No servidor", l: ["HTTPS, HSTS e política de conteúdo (CSP).", "Entrada no servidor só por chave."] },
    { h: "5. Achou uma falha?", p: [`Avise pela ${CONTATO} antes de publicar. Você recebe resposta e crédito, se quiser.`] } ] },
];
export const docLegal = (slug: string) => LEGAL.find((d) => d.slug === slug);
