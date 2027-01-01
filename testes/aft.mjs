// A linguagem Aft com o motor ligado. node testes/aft.mjs conversa|modo
import { abre } from "./comum.mjs";
const q = process.argv[2], t = await abre({ tema: "escuro" }), { p } = t; let maus = 0; const ok = (c, x) => { if (!c) maus++; console.log(c ? "ok " : "MAU", q, x); };
const fim = (ms) => p.waitForFunction(() => document.querySelector(".tn-acoes [aria-label='Copiar a resposta']") && !document.querySelector("[aria-label='Parar a resposta']"), null, { timeout: ms, polling: 500 });
const a = Date.now();
try {
  if (q === "modo") await p.locator(".tn-fila button", { hasText: "Programar em Aft" }).first().click();
  await p.locator("textarea[aria-label=Mensagem]").fill(q === "modo" ? "Escreva em Aft um programa que soma os números de 1 a 10, rode e mostre a saída. Curto." : "Na linguagem Aft, como escrevo uma função e um laço? Um exemplo curto de cada.");
  await p.click("[aria-label=Enviar]"); await p.waitForURL(/\/c\/ses_/); await fim(170000); const x = (await p.locator("main").innerText());
  ok(q === "modo" ? /55/.test(x) : /action\s+\w+/.test(x) && /cycle\s+\w+\s+(in|from)/.test(x), x.slice(-900)); await t.foto(`aft-${q}`);
  await p.click("[aria-label='Apagar a conversa']"); await p.click("header button:has-text('Apagar') >> nth=0"); await p.waitForURL(/\/novo/);
} catch (e) { maus++; console.log("MAU", q, e.message.slice(0, 300)); await t.foto(`falha-aft-${q}`); }
console.log(Math.round((Date.now() - a) / 1000), "s", t.erros.slice(0, 3)); await t.b.close(); process.exit(maus ? 1 : 0);
