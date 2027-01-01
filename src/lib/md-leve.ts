import { Marked } from "marked";
export const esc = (s: string) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");
/** Linguagens que o painel ao lado sabe mostrar funcionando. */
export const ABRE = ["html", "svg", "markdown", "md", "csv"];
const NOME: Record<string, string> = { html: "HTML", svg: "SVG", md: "Markdown", markdown: "Markdown", csv: "Tabela CSV", js: "JavaScript", javascript: "JavaScript", ts: "TypeScript", typescript: "TypeScript", python: "Python", py: "Python", bash: "Terminal", sh: "Terminal", json: "JSON", css: "CSS", sql: "SQL", text: "Texto", txt: "Texto" };
export const nomeLingua = (l: string) => NOME[l] ?? l;
/** Moldura do bloco de código. O texto dos botões é nosso; o que veio do modelo já chega escapado. */
export const caixaCodigo = (l: string, pre: string) => `<div class="cod" data-l="${esc(l)}"><div class="cod-topo"><span>${esc(nomeLingua(l))}</span>${ABRE.includes(l) ? '<button type="button" data-faz="abre">Abrir ao lado</button>' : ""}<button type="button" data-faz="copia">Copiar</button></div>${pre}</div>`;
/** Markdown leve, no navegador, enquanto a resposta chega. Nada de HTML, imagem ou link que rode script. */
const m = new Marked({ gfm: true, breaks: false }); m.use({ renderer: {
  code: ({ text, lang }) => caixaCodigo((lang ?? "").split(/\s+/)[0].toLowerCase() || "text", `<pre tabindex="0"><code>${esc(text)}</code></pre>`),
  table(tok) { const c = (x: { tokens: never[] }, t: string) => `<${t}>${this.parser.parseInline(x.tokens)}</${t}>`; return `<div class="rolar"><table><thead><tr>${tok.header.map((x) => c(x as never, "th")).join("")}</tr></thead><tbody>${tok.rows.map((r) => `<tr>${r.map((x) => c(x as never, "td")).join("")}</tr>`).join("")}</tbody></table></div>`; },
  link({ href, tokens }) { const t = this.parser.parseInline(tokens); return /^(https?:|mailto:)/i.test(href.trim()) ? `<a href="${esc(href)}" target="_blank" rel="noopener noreferrer">${t}</a>` : t; },
  image: ({ href, text }) => esc(text || href), html: ({ text }) => esc(text),
} });
/** Alguns modelos mandam a página solta, sem marcar como código. Aqui ela ganha a marca. */
export function cerca(t: string) {
  // etiqueta errada ou faltando: quem manda é o conteúdo
  t = t.replace(/^(`{3,})(?:markdown|md|text|txt|xml)?[ \t]*\n(?=\s*(<!doctype html|<html[\s>]|<svg[\s>]))/gim, (_, c: string, x: string) => `${c}${/^<svg/i.test(x) ? "svg" : "html"}\n`);
  const i = t.search(/<!doctype html|<html[\s>]|^\s*<svg[\s>]/im); if (i < 0 || (t.slice(0, i).match(/^\s*```/gm)?.length ?? 0) % 2) return t;
  const svg = /^\s*<svg/i.test(t.slice(i)), f = t.slice(i).search(svg ? /<\/svg>/i : /<\/html>/i), j = f < 0 ? t.length : i + f + (svg ? 6 : 7), c = t.slice(i, j), m = c.includes("```") ? "````" : "```"; return `${t.slice(0, i).trimEnd()}\n\n${m}${svg ? "svg" : "html"}\n${c.trim()}\n${m}\n\n${t.slice(j).trimStart()}`.trim();
}
export const leve = (t: string) => m.parse(cerca(t), { async: false }) as string;
/** Primeiro bloco que dá para abrir ao lado, com um título tirado do próprio conteúdo. */
export function achaCriacao(t: string): { tipo: string; texto: string; titulo: string } | null {
  const x = cerca(t).match(/(`{3,})(html|svg)[^\n]*\n([\s\S]*?)\n\1/i); if (!x || x[3].trim().length < 40) return null; return { tipo: x[2].toLowerCase(), texto: x[3], titulo: tituloDe(x[3], x[2].toLowerCase()) };
}
export const tituloDe = (t: string, tipo: string) => (t.match(/<title[^>]*>([^<]{2,80})<\/title>/i)?.[1] ?? t.match(/<h1[^>]*>([^<]{2,80})<\/h1>/i)?.[1] ?? t.match(/^#\s+(.{2,80})$/m)?.[1] ?? `Criação em ${nomeLingua(tipo)}`).trim();
