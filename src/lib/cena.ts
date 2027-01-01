/** Roda antes da página criada e avisa a tela quando algo quebra. Não entra no arquivo baixado. */
const AVISA = `<script>(function(){var n=0,m=function(t){if(n++<3)parent.postMessage({tino:"erro",texto:String(t||"Um script da página não carregou.").slice(0,400)},"*")};addEventListener("error",function(e){m(e.message&&e.message+(e.lineno?" (linha "+e.lineno+")":""))},true);addEventListener("unhandledrejection",function(e){m(e.reason&&(e.reason.message||e.reason))});var c=console.error;console.error=function(){var t=[].map.call(arguments,String).join(" ");if(/error|shader|failed/i.test(t))m(t);c.apply(console,arguments)}})()</script>`;
export const comAviso = (t: string) => (/<head[^>]*>/i.test(t) ? t.replace(/<head[^>]*>/i, (m) => m + AVISA) : AVISA + t);
/** Cenas 3D importam "three". Na tela, ele vem daqui mesmo; no arquivo baixado, da rede pública de pacotes. */
const V = "0.188.0";
const CDN = /https?:\/\/(?:unpkg\.com|cdn\.jsdelivr\.net\/npm|esm\.sh|cdn\.skypack\.dev)\/three(?:@[\w.-]+)?\/(?:build\/three\.(?:module(?:\.min)?|min)\.js|examples\/jsm\/)?/g;
export const usaTres = (t: string) => /from\s*["']three["']|from\s*["']https?:[^"']*three/.test(t);
export function comTres(t: string, origem?: string) {
  if (!usaTres(t)) return t;
  const mapa = origem ? { three: `${origem}/vendor/three.js`, "three/addons/controls/OrbitControls.js": `${origem}/vendor/orbita.js`, "three/examples/jsm/controls/OrbitControls.js": `${origem}/vendor/orbita.js` } : { three: `https://cdn.jsdelivr.net/npm/three@${V}/build/three.module.min.js`, "three/addons/": `https://cdn.jsdelivr.net/npm/three@${V}/examples/jsm/` };
  const x = t.replace(/<script[^>]*type=["']importmap["'][^>]*>[\s\S]*?<\/script>/gi, "").replace(CDN, (m) => (m.includes("examples/jsm") ? "three/addons/" : "three")), tag = `<script type="importmap">${JSON.stringify({ imports: mapa })}</script>`;
  return /<head[^>]*>/i.test(x) ? x.replace(/<head[^>]*>/i, (m) => m + tag) : tag + x;
}
