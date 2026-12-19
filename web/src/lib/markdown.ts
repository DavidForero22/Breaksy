// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Convierte un documento de ../docs en HTML para la web. Lo que solo sirve en
// GitHub (selector de idioma, «volver al README» e índice manual) se quita.
// El HTML sale de archivos del propio repositorio, así que no se sanea.
import { Marked, type Token, type Tokens } from "marked";
import { links } from "./links";

export interface DocSection { id: string; depth: number; title: string; text: string }
export interface Doc { title: string; html: string; intro: string; sections: DocSection[] }

const esc = (s: string) => s.replace(/&/g, "&amp;").replace(/</g, "&lt;").replace(/>/g, "&gt;").replace(/"/g, "&quot;");

// Las mismas anclas que genera GitHub, para que los enlaces entre documentos sigan valiendo.
const slugify = (s: string) => s.toLowerCase().replace(/[^\p{L}\p{M}\p{N}\s_-]/gu, "").trim().replace(/\s/g, "-");

const plain = (markdown: string) =>
  markdown
    .replace(/\[([^\]]*)\]\([^)]*\)/g, "$1")
    .replace(/<img\b[^>]*>/g, " ")
    .replace(/^```.*$/gm, " ")
    .replace(/^[\s|:-]+$/gm, " ")
    .replace(/[`*]/g, "")
    .replace(/[#>|]/g, " ")
    .replace(/\s+/g, " ")
    .trim();

function clean(source: string): { title: string; body: string } {
  let title = "";
  let inToc = false;
  let inCode = false;
  const body: string[] = [];
  for (const line of source.replace(/\r/g, "").split("\n")) {
    if (line.startsWith("```")) inCode = !inCode;
    if (!inCode) {
      if (!title && line.startsWith("# ")) { title = line.slice(2).trim(); continue; }
      if (/^## /.test(line)) inToc = /^## (Índice|Table of contents)\s*$/i.test(line);
      if (line.startsWith("🌐") || line.startsWith("[←")) continue;
    }
    if (!inToc) body.push(line);
  }
  return { title, body: body.join("\n") };
}

// Enlaces entre documentos → rutas de la web; otros archivos del repositorio → GitHub.
function resolveHref(href: string, lang: string, id: string, ids: readonly string[]): { href: string; external: boolean } {
  if (href.startsWith("#")) return { href, external: false };
  if (/^[a-z]+:/i.test(href)) return { href, external: true };
  const url = new URL(href, `https://repo.invalid/docs/${lang}/${id}.md`);
  const doc = url.pathname.match(/^\/docs\/(es|en)\/([\w-]+)\.md$/);
  if (doc && ids.includes(doc[2]!)) return { href: `/docs/${doc[1]}/${doc[2]}${url.hash}`, external: false };
  return { href: `${links.repo}/blob/master${url.pathname}${url.hash}`, external: true };
}

export function parseDoc(
  source: string, lang: string, id: string, ids: readonly string[],
  image: (path: string) => string | undefined,
): Doc {
  const { title, body } = clean(source);
  const sections: DocSection[] = [];
  const used = new Map<string, number>();
  let intro = "";

  const marked = new Marked({
    renderer: {
      heading({ tokens, depth, text }: Tokens.Heading) {
        const base = slugify(plain(text));
        const n = used.get(base) ?? 0;
        used.set(base, n + 1);
        const anchor = n ? `${base}-${n}` : base;
        if (depth <= 3) sections.push({ id: anchor, depth, title: plain(text), text: "" });
        const inner = this.parser.parseInline(tokens);
        return `<h${depth} id="${anchor}">${inner}<a class="md-anchor" href="#${anchor}" aria-label="#">#</a></h${depth}>`;
      },
      link({ href, tokens }: Tokens.Link) {
        const to = resolveHref(href, lang, id, ids);
        const attrs = to.external ? ' target="_blank" rel="noreferrer"' : "";
        return `<a href="${esc(to.href)}"${attrs}>${this.parser.parseInline(tokens)}</a>`;
      },
      code({ text, lang: kind }: Tokens.Code) {
        const block = `<pre><code>${esc(text)}</code></pre>`;
        return kind === "mermaid" ? `<div class="md-mermaid" data-src="${esc(text)}">${block}</div>` : block;
      },
    },
  });

  const tokens = marked.lexer(body);
  const html = (marked.parser(tokens) as string)
    // Las rutas de las capturas son relativas al .md; en la web apuntan al archivo publicado.
    .replace(/<img src="\.\.\/(img\/[^"]+)"/g, (tag, path: string) => {
      const url = image(path);
      return url ? `<img loading="lazy" src="${url}"` : tag;
    })
    .replace(/<table>/g, '<div class="md-table"><table>')
    .replace(/<\/table>/g, "</table></div>");

  // Texto de cada apartado, para el buscador.
  let current = -1;
  for (const token of tokens as Token[]) {
    if (token.type === "heading" && (token as Tokens.Heading).depth <= 3) { current++; continue; }
    const text = plain(token.raw);
    if (!text) continue;
    if (current < 0) intro += `${text} `;
    else sections[current]!.text += `${text} `;
  }

  return { title, html, intro: intro.trim(), sections };
}
