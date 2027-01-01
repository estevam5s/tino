"use client";
import { falaDeAft, ferramenta } from "@/lib/ferramentas";
import { createContext, useCallback, useContext, useEffect, useMemo, useRef, useState, type ReactNode } from "react";
/** Tudo que a tela pede ao motor passa por aqui. */
export async function pede<T = unknown>(p: string, o: { m?: string; j?: unknown; corpo?: BodyInit; onde?: "motor" | "ollama" } = {}): Promise<T> {
  const r = await fetch(`/api/${o.onde ?? "motor"}/${p}`, { method: o.m ?? (o.j !== undefined || o.corpo ? "POST" : "GET"), headers: { "x-tino": "1", ...(o.j !== undefined ? { "content-type": "application/json" } : o.corpo ? { "content-type": "application/octet-stream" } : {}) }, body: o.j !== undefined ? JSON.stringify(o.j) : o.corpo });
  if (r.status === 401) { location.href = `/login?next=${encodeURIComponent(location.pathname)}`; throw new Error("Sessão expirada."); }
  if (!r.ok) { const e = (await r.json().catch(() => null)) as { erro?: string; message?: string; data?: { message?: string } } | null; throw new Error(e?.erro ?? (r.status >= 500 ? "O motor não conseguiu fazer isso agora. Tente de novo." : e?.message ?? e?.data?.message ?? `Pedido recusado (${r.status}).`)); }
  return (r.status === 204 ? null : (r.headers.get("content-type") ?? "").includes("json") ? r.json() : r.text()) as Promise<T>;
}
export const em = (d: string) => `location%5Bdirectory%5D=${encodeURIComponent(d)}`;
export type Sessao = { id: string; parentID?: string; agent?: string; model?: { id: string; providerID: string; variant?: string }; tokens: { input: number; output: number; reasoning: number }; cost: number; outcome?: string; time: { created: number; updated: number; archived?: number }; title?: string; metadata?: Record<string, unknown>; location: { directory: string } };
export type Modelo = { id: string; providerID: string; name: string; type?: string; capabilities: { tools: boolean; input: string[] }; limit: { context: number }; enabled: boolean; status: string; variants?: { id: string }[] };
export type Evento = { type: string; data?: Record<string, unknown> & { sessionID?: string; delta?: string } };
/** Conversa, pesquisa, agente ou uma das ferramentas de lib/ferramentas. */
export type Modo = string;
export type Previa = { tipo: string; texto: string; titulo: string; imagem?: string; baixar?: string };
export const RAIZ = "/projetos", P_PROJETOS = `${RAIZ}/p`, P_TAREFAS = `${RAIZ}/tarefas`, P_CRIACOES = `${RAIZ}/criacoes`;
export const chave = (m: { providerID: string; id: string; variant?: string }) => `${m.providerID}/${m.id}${m.variant && m.variant !== "default" ? `#${m.variant}` : ""}`;
export const ref = (v: string) => { const [a, variant] = v.split("#"), i = a.indexOf("/"); return { providerID: a.slice(0, i), id: a.slice(i + 1), ...(variant ? { variant } : {}) }; };
export const slug = (t: string) => t.trim().toLowerCase().normalize("NFD").replace(/[\u0300-\u036f]/g, "").replace(/[^a-z0-9]+/g, "-").replace(/^-+|-+$/g, "").slice(0, 60);
export const quando = (t: number) => { const s = (Date.now() - t) / 1000; return s < 60 ? "agora" : s < 3600 ? `há ${Math.round(s / 60)} min` : s < 86400 ? `há ${Math.round(s / 3600)} h` : new Date(t).toLocaleDateString("pt-BR", { day: "2-digit", month: "short" }); };
export const curtoTitulo = (t: string) => { const l = t.replace(/```[\s\S]*?```/g, " ").replace(/\s+/g, " ").trim(); return (l.length > 56 ? `${l.slice(0, 56).replace(/\s\S*$/, "")}...` : l) || "Conversa"; };
export const conversaveis = (l: Modelo[]) => l.filter((m) => m.enabled && m.status !== "deprecated" && (!m.type || m.type === "chat") && !/guard|safety|translate|calibration/.test(m.id));
export const grava = (caminho: string, c: BodyInit) => pede(`experimental/fs/write?${em(RAIZ)}&path=${encodeURIComponent(caminho)}`, { corpo: c });
export type Plugin = { name: string; title?: string; status: { status: string; error?: string } };
type Ctx = { modelos: Modelo[]; lerModelos: () => Promise<void>; sessoes: Sessao[] | null; lerSessoes: () => Promise<void>; ativas: Set<string>; ouvir: (f: (e: Evento) => void) => () => void; modelo: string; setModelo: (v: string) => void; modo: Modo; setModo: (m: Modo) => void; previa: Previa | null; setPrevia: (p: Previa | null) => void; aviso: string; avisar: (t: string) => void; ligado: boolean };
const C = createContext<Ctx | null>(null);
export const useTino = () => useContext(C)!;
const PADRAO = "nvidia/nvidia/nemotron-3.5-lightning-30b-a3b";
export function Tino({ children }: { children: ReactNode }) {
  const [modelos, setModelos] = useState<Modelo[]>([]), [sessoes, setSessoes] = useState<Sessao[] | null>(null), [ativas, setAtivas] = useState<Set<string>>(new Set()), [modelo, sm] = useState(PADRAO), [modo, setModo] = useState<Modo>("conversa"), [previa, setPrevia] = useState<Previa | null>(null), [aviso, setAviso] = useState(""), [ligado, setLigado] = useState(true), ouvintes = useRef(new Set<(e: Evento) => void>());
  const avisar = useCallback((t: string) => setAviso(t), []); useEffect(() => { if (!aviso) return; const t = setTimeout(() => setAviso(""), 5200); return () => clearTimeout(t); }, [aviso]);
  const lerModelos = useCallback(async () => { try { setModelos(conversaveis((await pede<{ data: Modelo[] }>(`model?${em(RAIZ)}`)).data)); } catch (e) { avisar((e as Error).message); } }, [avisar]);
  const lerSessoes = useCallback(async () => { try { const [a, b] = await Promise.all([pede<{ data: Sessao[] }>("session?limit=100&order=desc"), pede<{ data: Record<string, unknown> }>("session/active")]); setSessoes(a.data.filter((s) => !s.parentID && !s.time.archived)); setAtivas(new Set(Object.keys(b.data))); } catch (e) { avisar((e as Error).message); setSessoes((x) => x ?? []); } }, [avisar]);
  const ouvir = useCallback((f: (e: Evento) => void) => { ouvintes.current.add(f); return () => { ouvintes.current.delete(f); }; }, []);
  useEffect(() => { try { const v = localStorage.getItem("tino_modelo"); if (v) sm(v); } catch {} void lerModelos(); void lerSessoes(); }, [lerModelos, lerSessoes]);
  useEffect(() => {
    let t: ReturnType<typeof setTimeout> | undefined; const s = new EventSource("/api/motor/event"); s.onopen = () => setLigado(true); s.onerror = () => setLigado(false);
    s.onmessage = (m) => { let e: Evento; try { e = JSON.parse(m.data); } catch { return; } ouvintes.current.forEach((f) => f(e)); if (/^session\.(created|deleted|updated|renamed|execution|metadata|archived)/.test(e.type)) { clearTimeout(t); t = setTimeout(() => void lerSessoes(), 400); } if (e.type === "model.updated") void lerModelos(); };
    return () => { s.close(); clearTimeout(t); };
  }, [lerModelos, lerSessoes]);
  const setModelo = useCallback((v: string) => { sm(v); try { localStorage.setItem("tino_modelo", v); } catch {} }, []);
  const v = useMemo(() => ({ modelos, lerModelos, sessoes, lerSessoes, ativas, ouvir, modelo, setModelo, modo, setModo, previa, setPrevia, aviso, avisar, ligado }), [modelos, lerModelos, sessoes, lerSessoes, ativas, ouvir, modelo, setModelo, modo, previa, aviso, avisar, ligado]);
  return <C.Provider value={v}>{children}</C.Provider>;
}
/** Fecha com Esc ou clique fora e devolve o foco a quem abriu. */
export function useSolto() {
  const [aberto, setAberto] = useState(false), caixa = useRef<HTMLDivElement>(null);
  useEffect(() => { if (!aberto) return; const c = (e: PointerEvent) => { if (!caixa.current?.contains(e.target as Node)) setAberto(false); }, k = (e: KeyboardEvent) => { if (e.key === "Escape") { e.stopPropagation(); setAberto(false); caixa.current?.querySelector<HTMLElement>("button")?.focus(); } }; addEventListener("pointerdown", c); addEventListener("keydown", k, true); return () => { removeEventListener("pointerdown", c); removeEventListener("keydown", k, true); }; }, [aberto]);
  return { aberto, setAberto, caixa };
}
export type Anexo = { nome: string; uri: string; tam: number; tipo: "imagem" | "pdf" | "texto" };
const TEXTO = /\.(txt|md|csv|tsv|json|jsonl|xml|html?|css|m?jsx?|tsx?|py|java|php|rb|go|rs|c|h|cpp|cs|sql|sh|ya?ml|toml|ini|log|aft|vue|svelte|tex|srt)$/i;
export async function lerAnexo(f: File): Promise<Anexo> {
  if (f.size > 6e6) throw new Error(`${f.name} passa de 6 MB.`);
  const tipo = /^image\/(png|jpe?g|gif|webp)$/.test(f.type) ? "imagem" : f.type === "application/pdf" || /\.pdf$/i.test(f.name) ? "pdf" : f.type.startsWith("text/") || TEXTO.test(f.name) ? "texto" : null; if (!tipo) throw new Error(`${f.name}: envie imagem, PDF ou arquivo de texto.`);
  const u = await new Promise<string>((ok, mau) => { const r = new FileReader(); r.onload = () => ok(String(r.result)); r.onerror = () => mau(new Error(`Não consegui ler ${f.name}.`)); r.readAsDataURL(f); });
  return { nome: f.name, tam: f.size, tipo, uri: tipo === "texto" ? u.replace(/^data:[^,]*,/, "data:text/plain;base64,") : tipo === "pdf" ? u.replace(/^data:[^,]*,/, "data:application/pdf;base64,") : u };
}
const bytes = (u: string) => { const b = atob(u.slice(u.indexOf(",") + 1)), r = new Uint8Array(b.length); for (let i = 0; i < b.length; i++) r[i] = b.charCodeAt(i); return r; };
/** Página, slide e cena saem de um molde: pensar antes só atrasa (minutos sem nada na tela). Quem escolheu quanto pensar continua mandando. */
export const direto = (v: string, modo: Modo, modelos: Modelo[]) => !v.includes("#") && ["slides", "tresd", "app"].includes(modo) && modelos.find((m) => chave(m) === v)?.variants?.some((x) => x.id === "none") ? `${v}#none` : v;
/** Cria a conversa e manda a primeira mensagem. O título sai do texto, sem gastar uma chamada ao modelo. */
export async function comeca(t: string, anexos: Anexo[], modelo: string, modo: Modo, pasta?: string, modelos: Modelo[] = []) {
  // A lista pode não ter chegado ainda: quem escreve logo que a tela abre não pode cair no modo demorado.
  modelo = direto(modelo, modo, modelos.length ? modelos : (await pede<{ data: Modelo[] }>(`model?${em(RAIZ)}`).catch(() => ({ data: [] }))).data);
  let dir = pasta ?? RAIZ; if (!pasta && (modo === "agente" || ferramenta(modo)?.maquina)) { dir = `${P_TAREFAS}/${new Date().toISOString().slice(0, 16).replace(/[T:]/g, "-")}-${slug(curtoTitulo(t)).slice(0, 28) || "tarefa"}`; await grava(`${dir}/.tino`, "\n"); if (anexos.length) for (const a of anexos) await grava(`${dir}/${a.nome.replace(/[^\p{L}\p{N}._ -]/gu, "_").replace(/^\.+/, "")}`, bytes(a.uri)); }
  const { data } = await pede<{ data: Sessao }>("session", { j: { title: curtoTitulo(t || anexos[0]?.nome || ""), agent: modo === "conversa" && falaDeAft(t) ? "aftdoc" : modo, model: ref(modelo), location: { directory: dir } } });
  await manda(data.id, t, anexos); return data.id;
}
export const manda = (id: string, t: string, anexos: Anexo[]) => pede(`session/${id}/prompt`, { j: { text: t.trim() || "Veja o anexo.", ...(anexos.length ? { files: anexos.map((a) => ({ uri: a.uri, name: a.nome })) } : {}) } });
