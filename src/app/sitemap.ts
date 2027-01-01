import type { MetadataRoute } from "next";
import { LEGAL, LEGAL_ISO } from "@/lib/legal";
import { URL_SITE } from "@/lib/marca";
export default function sitemap(): MetadataRoute.Sitemap { return ["", "/recursos", "/catalogo", "/guia", "/novidades", "/baixar", "/seguranca", "/perguntas", "/suporte", "/legal", ...LEGAL.map((d) => `/legal/${d.slug}`)].map((p) => ({ url: URL_SITE + p, lastModified: LEGAL_ISO })); }
