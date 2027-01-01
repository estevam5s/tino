import "server-only";
/** O motor é a ttyai, num contêiner só do Tino. Só atende na rede interna. */
export const MOTOR = process.env.TTYAI_URL || "http://tino-motor:4096";
export const AUTH = `Basic ${Buffer.from(`opencode:${process.env.TTYAI_SENHA ?? ""}`).toString("base64")}`;
export const OLLAMA = process.env.OLLAMA_URL || "http://ollama:11434";
/** Maior modelo que cabe na memória reservada ao Ollama neste servidor. */
export const MAIOR = 4.6e9;
export async function motor<T>(p: string): Promise<T | null> { try { const r = await fetch(MOTOR + p, { cache: "no-store", signal: AbortSignal.timeout(12_000), headers: { authorization: AUTH } }); return r.ok ? ((await r.json()) as T) : null; } catch { return null; } }
