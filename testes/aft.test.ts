import test from "node:test"; import assert from "node:assert/strict"; import { readFileSync } from "node:fs";
import { falaDeAft, FERRAMENTAS } from "../src/lib/ferramentas";
test("reconhece pergunta sobre a Aft e não confunde com outra coisa", () => {
  for (const t of ["O que é a linguagem Aft?", "como faço um laço em Aft", "abra o main.aft", "erro AFT0103", "adopt Arcane.Math as Math", "rode aft check .", "diferença da Aft para Python", "o que é Aft?"]) assert.ok(falaDeAft(t), t);
  for (const t of ["Como ficou depois (after) da reforma?", "craft beer", "pegue a balsa: raft", "Qual a capital do Chile?", "draft do e-mail", "daft punk"]) assert.ok(!falaDeAft(t), t);
});
test("cada ferramenta da tela tem um modo no motor, e só quem trata de Aft usa a documentação dela", () => {
  const d = JSON.parse(readFileSync("deploy/ttyai.json", "utf8")); for (const f of FERRAMENTAS) assert.ok(d.agents[f.id], f.id);
  for (const [n, a] of Object.entries<{ permissions?: { action: string; effect: string }[] }>(d.agents)) { const p = a.permissions ?? [], ve = !p.length || p.some((x) => x.action === "aft-docs_*" && x.effect === "allow"); assert.equal(ve, ["aft", "aftdoc", "agente"].includes(n), n); }
  assert.ok(d.agents.aftdoc.permissions[0].effect === "deny" && d.agents.aftdoc.permissions.length === 2);
});
