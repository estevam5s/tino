import "server-only";
import { open, readFile, stat } from "node:fs/promises";
import path from "node:path";
import type { Apps, Pacote } from "./pacotes";
/** Os aplicativos ficam num volume da VPS, fora da imagem: APPS/<arquivo> e APPS/apps.json, feito por apps/publicar.sh. */
const PASTA = process.env.APPS || "/apps";
const VAZIO: Apps = { versao: "", data: "", notas: [], pacotes: [] };
let g: { em: number; v: Apps } | null = null;
export async function versaoApps(): Promise<Apps> {
  if (g && Date.now() - g.em < 30_000) return g.v;
  let v = VAZIO;
  try { const j = JSON.parse(await readFile(path.join(PASTA, "apps.json"), "utf8")) as Apps, l: Pacote[] = []; for (const p of j.pacotes) if (/^[\w.-]+$/.test(p.arquivo)) try { l.push({ ...p, bytes: (await stat(path.join(PASTA, p.arquivo))).size }); } catch {} v = { ...j, pacotes: l }; } catch {}
  g = { em: Date.now(), v }; return v;
}
export const abre = (arquivo: string) => open(path.join(PASTA, arquivo), "r");
