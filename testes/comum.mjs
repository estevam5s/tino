import { createRequire } from "module"; const { chromium } = createRequire("/Users/estevamsouza/.cache/pw-claude/x")("playwright");
export const B = process.env.BASE ?? "http://localhost:3040", F = process.env.FOTOS ?? "/Volumes/obra31/tmp/tf";
export async function abre({ l = 1440, a = 900, tema = "claro", entra = true } = {}) {
  const b = await chromium.launch({ channel: "chrome" }), c = await b.newContext({ viewport: { width: l, height: a }, locale: "pt-BR", reducedMotion: "reduce", hasTouch: l < 600, permissions: ["clipboard-read", "clipboard-write"] }), p = await c.newPage(), erros = []; p.setDefaultTimeout(12000);
  await c.addInitScript((t) => { try { localStorage.setItem("tino_tema", t); } catch {} }, tema); p.on("pageerror", (e) => erros.push(String(e.message).slice(0, 300))); p.on("console", (m) => m.type() === "error" && !/sistemas\.estevamsouza|Failed to load resource|eval\(\)/.test(m.text()) && erros.push(m.text().slice(0, 300)));
  if (entra) { await p.goto(`${B}/login`); await p.fill("#email", "teste@exemplo.com"); await p.fill("#password", "senha-local-de-teste"); await p.click("button:has-text('Entrar')"); await p.waitForURL(/\/novo/, { timeout: 20000 }); await p.waitForSelector("textarea"); }
  return { b, c, p, erros, foto: (n) => p.screenshot({ path: `${F}/${n}.png` }), sobra: () => p.evaluate(() => document.documentElement.scrollWidth - innerWidth) };
}
