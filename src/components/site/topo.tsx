"use client";
import { Menu, X } from "lucide-react";
import Link from "next/link";
import { usePathname } from "next/navigation";
import { useEffect, useRef, useState } from "react";
import { Olho } from "@/components/marca";
import { MENU_SITE } from "@/lib/site";
/** "Painel" para quem já entrou; "Entrar" para quem não. As páginas continuam estáticas: só este botão pergunta ao servidor. */
export function useEntrou() { const [e, setE] = useState(false); useEffect(() => { let v = true; fetch("/api/conta/eu", { cache: "no-store" }).then((r) => r.json()).then((x) => v && setE(!!x.entrou)).catch(() => null); return () => { v = false; }; }, []); return e; }
export function LinkEntrar({ className }: { className?: string }) { const e = useEntrou(); return <Link href={e ? "/novo" : "/login"} prefetch={false} className={className}>{e ? "Painel" : "Entrar"}</Link>; }
export function Topo() {
  const p = usePathname(), [a, setA] = useState(false); useEffect(() => setA(false), [p]);
  useEffect(() => { if (!a) return; const k = (e: KeyboardEvent) => e.key === "Escape" && setA(false); document.body.style.overflow = "hidden"; addEventListener("keydown", k); return () => { document.body.style.overflow = ""; removeEventListener("keydown", k); }; }, [a]);
  return <><header className="st-nav"><div className="cx flex h-full items-center"><Link href="/" aria-label="Tino, começo" className="m flex items-center gap-2.5 text-[21px] font-medium tracking-[-.02em] text-white"><Olho className="size-7" />Tino</Link><nav aria-label="Site" className="mx-auto flex gap-8 max-lg:hidden">{MENU_SITE.map(([h, n]) => <Link key={h} href={h} aria-current={p === h ? "page" : undefined}>{n}</Link>)}</nav><LinkEntrar className="tn-b !h-10 !px-5 max-lg:ml-auto" /><button type="button" aria-label={a ? "Fechar o menu" : "Abrir o menu"} aria-expanded={a} onClick={() => setA(!a)} className="ml-2 grid size-11 place-items-center lg:hidden">{a ? <X className="size-5" /> : <Menu className="size-5" />}</button></div></header>
    {a && <nav aria-label="Menu" className="st-gaveta lg:hidden">{[...MENU_SITE, ["/perguntas", "Perguntas"], ["/suporte", "Suporte"]].map(([h, n]) => <Link key={h} href={h}>{n}</Link>)}</nav>}<Cursor /></>;
}
/** Anel que segue o ponteiro e cresce sobre o que dá para tocar. O ponteiro do sistema continua. */
function Cursor() {
  const r = useRef<HTMLDivElement>(null);
  useEffect(() => {
    if (!matchMedia("(hover: hover) and (pointer: fine) and (prefers-reduced-motion: no-preference)").matches) return;
    let x = 0, y = 0, a = 0, b = 0, q = 0; const e = r.current!;
    const anda = () => { a += (x - a) * .2; b += (y - b) * .2; e.style.transform = `translate(${a}px,${b}px)`; q = Math.abs(x - a) + Math.abs(y - b) > .3 ? requestAnimationFrame(anda) : 0; };
    const f = (v: PointerEvent) => { x = v.clientX; y = v.clientY; if (e.style.opacity !== "1") { a = x; b = y; e.style.opacity = "1"; } e.toggleAttribute("data-em", !!(v.target as Element).closest?.("a,button,summary,[role=tab]")); if (!q) q = requestAnimationFrame(anda); }, s = () => { e.style.opacity = "0"; };
    addEventListener("pointermove", f, { passive: true }); document.documentElement.addEventListener("pointerleave", s); return () => { removeEventListener("pointermove", f); document.documentElement.removeEventListener("pointerleave", s); cancelAnimationFrame(q); };
  }, []);
  return <div ref={r} className="st-cur" aria-hidden="true" />;
}
