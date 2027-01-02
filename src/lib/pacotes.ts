/** Os aplicativos para baixar. Serve à tela e ao servidor: nada de segredo aqui. */
export type Pacote = { alvo: string; arquivo: string; sha256: string; bytes: number };
export type Apps = { versao: string; data: string; notas: string[]; pacotes: Pacote[] };
export const mega = (b: number) => `${Math.round(b / 1048576)} MB`;
export type Sistema = "windows" | "macos" | "linux" | "android" | "ios";
export const SISTEMAS: { id: Sistema; nome: string; precisa: string; alvos: [string, string][]; passos: string[] }[] = [
  { id: "windows", nome: "Windows", precisa: "Windows 10 ou 11", alvos: [["windows-x64", "Intel e AMD"], ["windows-arm64", "ARM"]], passos: ["Abra o arquivo baixado.", "Se o Windows avisar que não conhece o aplicativo, toque em Mais informações e em Executar assim mesmo. O aviso aparece porque o Tino não tem um certificado pago.", "Siga o instalador. Ele não pede senha de administrador."] },
  { id: "macos", nome: "macOS", precisa: "macOS 12 ou mais novo", alvos: [["macos-arm64", "Chip Apple (M1 em diante)"], ["macos-x64", "Chip Intel"]], passos: ["Abra o .dmg e arraste o Tino para Aplicativos.", "Na primeira vez, o macOS bloqueia, porque o Tino não passou pela conta paga da Apple. Abra Ajustes do Sistema, Privacidade e Segurança, e toque em Abrir Mesmo Assim.", "Da segunda vez em diante ele abre direto."] },
  { id: "linux", nome: "Linux", precisa: "Ubuntu, Debian, Fedora, Arch e outros", alvos: [["linux-x64-deb", ".deb, Intel e AMD"], ["linux-arm64-deb", ".deb, ARM"], ["linux-x64", "AppImage, Intel e AMD"], ["linux-arm64", "AppImage, ARM"]], passos: ["No Ubuntu e no Debian: sudo apt install ./arquivo.deb", "Nos outros: dê permissão de execução ao AppImage e abra.", "Para ver as páginas criadas dentro do aplicativo, tenha o WebKitGTK 4.1 instalado."] },
  { id: "android", nome: "Android", precisa: "Android 7 ou mais novo", alvos: [["android", "APK"]], passos: ["Baixe pelo próprio celular e toque no arquivo.", "Permita que o navegador instale aplicativos, quando o Android pedir.", "Versão nova instala por cima, sem perder nada."] },
  { id: "ios", nome: "iPhone e iPad", precisa: "iOS 15 ou mais novo", alvos: [["ios", "IPA, para assinar você mesmo"]], passos: ["Sem computador: abra este site no Safari, toque em Compartilhar e em Adicionar à Tela de Início. Fica com ícone e janela própria.", "Com o aplicativo em C#: a Apple só aceita arquivo assinado pelo dono do aparelho. Abra o IPA no AltStore ou no Sideloadly e entre com o seu ID Apple.", "Com ID Apple gratuito, a assinatura vale sete dias e precisa ser renovada por esses programas."] },
];
/** Adivinha o sistema da pessoa. Serve só para pôr o botão certo na frente. */
export function qualSistema(ua: string, toque = 0): Sistema { return /iPhone|iPad|iPod/.test(ua) || (/Macintosh/.test(ua) && toque > 1) ? "ios" : /Android/.test(ua) ? "android" : /Windows/.test(ua) ? "windows" : /Mac/.test(ua) ? "macos" : "linux"; }
export const link = (p: Pacote) => `/baixar-app/${p.arquivo}`;
