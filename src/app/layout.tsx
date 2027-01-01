import type { Metadata, Viewport } from "next";
import "@fontsource-variable/instrument-sans";
import "@fontsource-variable/geist-mono";
import "./globals.css";
import Abertura from "@/components/abertura";
import { URL_SITE } from "@/lib/marca";
const D = "Converse em português com modelos que rodam no próprio servidor, pelo Ollama, ou com NVIDIA, Gemini, Grok, OpenAI e Claude, usando a sua chave.";
export const metadata: Metadata = { metadataBase: new URL(URL_SITE), title: { default: "Tino: converse com a IA que você escolher", template: "%s | Tino" }, description: D, applicationName: "Tino", authors: [{ name: "Estevam Souza", url: "https://www.estevamsouza.com.br" }], alternates: { canonical: "/" }, openGraph: { type: "website", siteName: "Tino", locale: "pt_BR", title: "Tino: converse com a IA que você escolher", description: D, url: "/", images: [{ url: "/og.png", width: 1200, height: 630, alt: "Tino" }] }, twitter: { card: "summary_large_image", images: ["/og.png"] }, icons: { icon: "/icon.svg", apple: "/icone-180.png" }, manifest: "/manifest.webmanifest" };
export const viewport: Viewport = { width: "device-width", initialScale: 1, themeColor: [{ media: "(prefers-color-scheme: light)", color: "#fbfbfa" }, { media: "(prefers-color-scheme: dark)", color: "#161519" }] };
// o tema entra antes da primeira pintura, para a tela não piscar
const TEMA = `try{var t=localStorage.getItem("tino_tema")||(matchMedia("(prefers-color-scheme: dark)").matches?"escuro":"claro");document.documentElement.dataset.tema=t}catch(e){}`;
export default function Raiz({ children }: { children: React.ReactNode }) { return <html lang="pt-BR" suppressHydrationWarning><body><script dangerouslySetInnerHTML={{ __html: TEMA }} /><Abertura /><a className="pular" href="#conteudo">Pular para o conteúdo</a>{children}</body></html>; }
