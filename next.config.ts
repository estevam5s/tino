import type { NextConfig } from "next";

const csp = (extra = "") => [
  "default-src 'self'",
  `script-src 'self' 'unsafe-inline'${extra}`,
  "style-src 'self' 'unsafe-inline'",
  "img-src 'self' data: blob:",
  "font-src 'self' data:",
  `connect-src 'self'${extra}`,
  "frame-ancestors 'none'",
  "base-uri 'self'",
  "form-action 'self'",
  "object-src 'none'",
].join("; ");

const config: NextConfig = {
  output: "standalone",
  poweredByHeader: false,
  compress: false, // o Traefik comprime; aqui tiraria o tamanho do download
  turbopack: { root: __dirname },
  outputFileTracingRoot: __dirname,
  serverExternalPackages: ["pg"],
  experimental: { serverActions: { bodySizeLimit: "2mb" } },
  images: { unoptimized: true },
  async headers() {
    const base = [
      { key: "Content-Security-Policy", value: csp(" https://sistemas.estevamsouza.com.br") },   // o chat de atendimento, só fora do painel
      { key: "Strict-Transport-Security", value: "max-age=63072000; includeSubDomains" },
      { key: "X-Content-Type-Options", value: "nosniff" },
      { key: "Referrer-Policy", value: "strict-origin-when-cross-origin" },
      { key: "Permissions-Policy", value: "camera=(), microphone=(self), geolocation=()" },
    ];
    return [
      { source: "/:path*", headers: base },
      // aplicativo e login fora dos buscadores
      ...["/novo", "/c/:path*", "/conversas", "/projetos/:path*", "/criacoes", "/modelos", "/ajustes", "/login"].map((source) => ({ source, headers: [{ key: "Content-Security-Policy", value: csp() }, { key: "X-Robots-Tag", value: "noindex, nofollow" }] })),
    ];
  },
};
export default config;
