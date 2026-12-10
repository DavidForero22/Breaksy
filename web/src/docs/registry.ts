import type { Lang } from "../content";
import { links } from "../lib/links";

/**
 * Documentos de la web. El contenido sale de docs/{es,en}/*.md del repositorio:
 * la web no guarda copias, así que actualizar un .md actualiza la web.
 */
export interface DocEntry {
  slug: string;
  file: string;
  group: "use" | "develop";
  title: Record<Lang, string>;
}

export const docs: DocEntry[] = [
  { slug: "guia-de-usuario", file: "user-guide", group: "use", title: { es: "Guía de usuario", en: "User guide" } },
  { slug: "personalizacion", file: "customization-guide", group: "use", title: { es: "Personalización", en: "Customization" } },
  { slug: "niveles-de-interrupcion", file: "interruption-levels", group: "use", title: { es: "Niveles de interrupción", en: "Interruption levels" } },
  { slug: "desarrollo-local", file: "local-development", group: "develop", title: { es: "Desarrollo local", en: "Local development" } },
  { slug: "arquitectura", file: "architecture", group: "develop", title: { es: "Arquitectura", en: "Architecture" } },
  { slug: "maquina-de-estados", file: "state-machine", group: "develop", title: { es: "Máquina de estados", en: "State machine" } },
];

const loaders = import.meta.glob("../../../docs/*/*.md", { query: "?raw", import: "default" }) as Record<
  string,
  () => Promise<string>
>;

export function findDoc(slug: string | undefined): DocEntry | undefined {
  return docs.find((d) => d.slug === slug);
}

export async function loadDoc(doc: DocEntry, lang: Lang): Promise<string> {
  const key = Object.keys(loaders).find((k) => k.endsWith(`/docs/${lang}/${doc.file}.md`));
  if (!key) throw new Error(`No existe docs/${lang}/${doc.file}.md`);
  return cleanMarkdown(await loaders[key]());
}

/**
 * Quita lo que solo tiene sentido en GitHub: el selector de idioma,
 * el enlace "Volver al README" y el índice (la web lo muestra al lado).
 */
export function cleanMarkdown(md: string): string {
  const lines = md.replace(/\r\n/g, "\n").split("\n");
  const out: string[] = [];
  let skipping = false;
  for (const line of lines) {
    if (/^##\s+(Índice|Contents|Table of contents)\s*$/i.test(line)) { skipping = true; continue; }
    if (skipping && /^#{1,2}\s/.test(line)) skipping = false;
    if (skipping) continue;
    if (/^🌐\s/.test(line)) continue;
    if (/^\[←[^\]]*\]\([^)]*README[^)]*\)\s*$/.test(line)) continue;
    out.push(line);
  }
  return out.join("\n").replace(/\n{3,}/g, "\n\n").trim() + "\n";
}

/** Traduce un enlace de un .md al equivalente en la web. */
export function resolveDocLink(href: string, lang: Lang): { internal: boolean; href: string } {
  if (/^[a-z]+:/i.test(href) || href.startsWith("#")) return { internal: false, href };
  const m = href.match(/^(?:\.\/)?([\w-]+)\.md(#.*)?$/);
  if (m) {
    const doc = docs.find((d) => d.file === m[1]);
    if (doc) return { internal: true, href: `/docs/${doc.slug}${m[2] ?? ""}` };
  }
  // Cualquier otra ruta relativa (README, código...) apunta al repositorio.
  const path = new URL(href, `https://x/docs/${lang}/`).pathname.replace(/^\//, "");
  return { internal: false, href: `${links.repo}/blob/master/${path}` };
}
