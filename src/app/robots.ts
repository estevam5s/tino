import type { MetadataRoute } from "next";
import { URL_SITE } from "@/lib/marca";
export default function robots(): MetadataRoute.Robots { return { rules: { userAgent: "*", allow: "/", disallow: ["/novo", "/c/", "/conversas", "/projetos", "/criacoes", "/modelos", "/ajustes", "/login", "/api/"] }, sitemap: `${URL_SITE}/sitemap.xml` }; }
