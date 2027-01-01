"use client";
import { GrainGradient } from "@paper-design/shaders-react";
import { useEffect, useState } from "react";
/** Fundo em movimento do login. Quem pediu menos movimento vê o mesmo desenho parado. */
export function Cena() {
  const [anda, setAnda] = useState(false);
  useEffect(() => { const m = matchMedia("(prefers-reduced-motion: reduce)"), f = () => setAnda(!m.matches); f(); m.addEventListener("change", f); return () => m.removeEventListener("change", f); }, []);
  return <GrainGradient speed={anda ? 1 : 0} scale={1} rotation={0} offsetX={0} offsetY={0} softness={0.5} intensity={0.5} noise={0.25} shape="corners" frame={2854.5} colors={["#FFF3CF", "#FFB800", "#FF8A00", "#FFF3CF"]} colorBack="#00000000" className="absolute inset-0 bg-[#121211]" />;
}
