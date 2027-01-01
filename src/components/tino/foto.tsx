"use client";
import { Camera, Loader2, Trash2 } from "lucide-react";
import { useEffect, useRef, useState } from "react";
import { removerFoto, trocarFoto } from "@/app/(app)/ajustes/acoes";

/** Foto da conta ou, sem ela, a inicial. `v` muda quando a foto muda, para o navegador não mostrar a antiga. */
export function Rosto({ nome, v, tam = 32 }: { nome: string; v: string | null; tam?: number }) {
  return v
    // eslint-disable-next-line @next/next/no-img-element
    ? <img src={`/api/conta/foto?v=${v}`} alt="" width={tam} height={tam} className="shrink-0 rounded-full object-cover" style={{ width: tam, height: tam }} />
    : <span className="grid shrink-0 place-items-center rounded-full bg-(--sol) font-semibold text-[#17161a]" style={{ width: tam, height: tam, fontSize: tam * .41 }}>{nome.slice(0, 1).toUpperCase()}</span>;
}

const LADO = 264;
export function FotoConta({ nome, v }: { nome: string; v: string | null }) {
  const arq = useRef<HTMLInputElement>(null), d = useRef<HTMLDialogElement>(null), tela = useRef<HTMLCanvasElement>(null), puxa = useRef<{ x: number; y: number } | null>(null);
  const [img, setImg] = useState<HTMLImageElement | null>(null), [z, setZ] = useState(1), [o, setO] = useState({ x: 0, y: 0 }), [erro, setErro] = useState(""), [indo, setIndo] = useState(false);
  const base = img ? LADO / Math.min(img.naturalWidth, img.naturalHeight) : 1;
  // a foto nunca deixa um vão dentro do círculo
  const prende = (p: { x: number; y: number }, k = z) => { if (!img) return p; const mx = Math.max(0, (img.naturalWidth * base * k - LADO) / 2), my = Math.max(0, (img.naturalHeight * base * k - LADO) / 2); return { x: Math.min(mx, Math.max(-mx, p.x)), y: Math.min(my, Math.max(-my, p.y)) }; };
  const pinta = (c: HTMLCanvasElement, lado: number) => { const g = c.getContext("2d")!, k = lado / LADO, w = img!.naturalWidth * base * z * k, h = img!.naturalHeight * base * z * k; c.width = c.height = lado; g.imageSmoothingQuality = "high"; g.drawImage(img!, (lado - w) / 2 + o.x * k, (lado - h) / 2 + o.y * k, w, h); };
  useEffect(() => { if (img && tela.current) pinta(tela.current, LADO * 2); }); // eslint-disable-line react-hooks/exhaustive-deps
  useEffect(() => { if (img) d.current?.showModal(); }, [img]);
  const abre = (f?: File) => { setErro(""); if (!f) return; if (!/^image\/(jpeg|png|webp|avif|gif)$/.test(f.type)) return setErro("Use uma imagem JPG, PNG ou WebP."); if (f.size > 20e6) return setErro("A imagem passa de 20 MB."); const u = URL.createObjectURL(f), i = new Image(); i.onload = () => { setZ(1); setO({ x: 0, y: 0 }); setImg(i); }; i.onerror = () => setErro("Não consegui abrir essa imagem."); i.src = u; };
  const fecha = () => { d.current?.close(); if (img) URL.revokeObjectURL(img.src); setImg(null); if (arq.current) arq.current.value = ""; };
  const grava = async () => { setIndo(true); const c = document.createElement("canvas"); pinta(c, 384); const b = await new Promise<Blob | null>((r) => c.toBlob(r, "image/webp", .88)), fd = new FormData(); if (b) fd.set("foto", b); const r = await trocarFoto(fd).catch(() => ({ error: "Sem resposta do servidor. Tente de novo." })); setIndo(false); if (r.error) setErro(r.error); fecha(); };
  return <div className="flex flex-wrap items-center gap-5"><button type="button" onClick={() => arq.current?.click()} aria-label="Trocar a foto" className="group relative rounded-full"><Rosto nome={nome} v={v} tam={84} /><span className="absolute inset-0 grid place-items-center rounded-full bg-black/55 text-white opacity-0 transition-opacity group-hover:opacity-100 group-focus-visible:opacity-100"><Camera className="size-6" /></span></button>
    <div className="min-w-0 flex-1"><div className="flex flex-wrap gap-2"><button type="button" className="tn-b" onClick={() => arq.current?.click()}><Camera className="size-4" />{v ? "Trocar a foto" : "Adicionar foto"}</button>{v && <button type="button" className="tn-b" disabled={indo} onClick={async () => { setIndo(true); await removerFoto(); setIndo(false); }}><Trash2 className="size-4" />Remover</button>}</div><p className="mt-2 text-[13px] text-(--t3)">JPG, PNG ou WebP. Você escolhe o corte antes de guardar.</p>{erro && <p role="alert" className="mt-2 text-[13.5px] text-(--alerta)">{erro}</p>}</div>
    <input ref={arq} type="file" accept="image/jpeg,image/png,image/webp,image/avif" hidden onChange={(e) => abre(e.target.files?.[0])} />
    {img && <dialog ref={d} onCancel={(e) => { e.preventDefault(); fecha(); }} aria-labelledby="corte" className="tn-solto m-auto w-[min(360px,calc(100vw-24px))] p-6 backdrop:bg-black/55"><h2 id="corte" className="text-[18px] font-medium">Ajustar a foto</h2><p className="mb-4 mt-1 text-[13.5px] text-(--t3)">Arraste para enquadrar.</p>
      <canvas ref={tela} tabIndex={0} aria-label="Enquadramento. Use as setas para mover." className="mx-auto cursor-grab touch-none rounded-full active:cursor-grabbing" style={{ width: LADO, height: LADO }} onPointerDown={(e) => { e.currentTarget.setPointerCapture(e.pointerId); puxa.current = { x: e.clientX - o.x, y: e.clientY - o.y }; }} onPointerMove={(e) => { if (puxa.current) setO(prende({ x: e.clientX - puxa.current.x, y: e.clientY - puxa.current.y })); }} onPointerUp={() => { puxa.current = null; }} onKeyDown={(e) => { const m: Record<string, [number, number]> = { ArrowLeft: [-8, 0], ArrowRight: [8, 0], ArrowUp: [0, -8], ArrowDown: [0, 8] }, x = m[e.key]; if (x) { e.preventDefault(); setO(prende({ x: o.x + x[0], y: o.y + x[1] })); } }} />
      <label className="mt-5 flex items-center gap-3 text-[13.5px]">Tamanho<input type="range" min={1} max={4} step={.02} value={z} onChange={(e) => { const k = Number(e.target.value); setZ(k); setO((p) => prende(p, k)); }} className="min-w-0 flex-1 accent-(--sol)" /></label>
      <div className="mt-6 flex justify-end gap-2"><button type="button" className="tn-b" onClick={fecha}>Cancelar</button><button type="button" className="tn-b tn-b1" disabled={indo} onClick={() => void grava()}>{indo && <Loader2 className="size-4 animate-spin" />}Guardar</button></div></dialog>}</div>;
}
