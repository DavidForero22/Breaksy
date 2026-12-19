// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// La documentación se lee de ../docs/<idioma>/*.md al compilar: se edita solo allí.
// Para publicar un documento nuevo, créalo en los dos idiomas y añade su nombre a GROUPS.
import { parseDoc, type Doc } from "../lib/markdown";

export type Lang = "es" | "en";
export const LANGS: readonly Lang[] = ["es", "en"];
export const isLang = (v: string | undefined): v is Lang => v === "es" || v === "en";

export const GROUPS = [
  { id: "use", docs: ["user-guide", "customization-guide", "interruption-levels"] },
  { id: "dev", docs: ["local-development", "architecture", "state-machine"] },
] as const;

export const DOC_IDS: readonly string[] = GROUPS.flatMap((g) => g.docs);

export const UI = {
  es: {
    docs: "Documentación", use: "Usar Breaksy", dev: "Desarrollar", onPage: "En esta página",
    allDocs: "Documentos", search: "Buscar", searchAll: "Buscar en toda la documentación…",
    noHits: "Sin resultados.", prev: "Anterior", next: "Siguiente", diagram: "Diagrama",
  },
  en: {
    docs: "Documentation", use: "Using Breaksy", dev: "Developing", onPage: "On this page",
    allDocs: "Documents", search: "Search", searchAll: "Search all documentation…",
    noHits: "No results.", prev: "Previous", next: "Next", diagram: "Diagram",
  },
} as const;

const files = import.meta.glob<string>("../../../docs/{es,en}/*.md", { query: "?raw", import: "default", eager: true });

// Las capturas de ../docs/img: Vite las publica y aquí se obtiene su dirección final.
const images = import.meta.glob<string>("../../../docs/img/{es,en}/*.png", { query: "?url", import: "default", eager: true });
const image = (path: string) => images[`../../../docs/${path}`];

const cache = new Map<string, Doc>();

export function getDoc(lang: Lang, id: string): Doc {
  const key = `${lang}/${id}`;
  let doc = cache.get(key);
  if (!doc) {
    const source = files[`../../../docs/${key}.md`];
    if (source === undefined) throw new Error(`Falta docs/${key}.md`);
    doc = parseDoc(source, lang, id, DOC_IDS, image);
    cache.set(key, doc);
  }
  return doc;
}
