// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useMemo, useRef, useState, type MouseEvent } from "react";
import { Link, useLocation, useNavigate, useParams } from "react-router-dom";
import { usePrefs } from "../app/prefs";
import { DocsSearch } from "../components/DocsSearch";
import { DOC_IDS, getDoc, GROUPS, isLang, LANGS, UI, type Lang } from "../content/docs";
import { storage } from "../lib/storage";
import { useTitle } from "../lib/useTitle";
import { NotFound } from "./NotFound";
import "../styles/docs.css";

export default function Docs() {
  const { lang, slug } = useParams();
  if (!isLang(lang) || !slug || !DOC_IDS.includes(slug)) return <NotFound />;
  return <DocPage lang={lang} id={slug} />;
}

// El apartado visible es el último encabezado que ya pasó bajo la cabecera.
function useScrollSpy(ids: readonly string[]): number {
  const [active, setActive] = useState(0);
  useEffect(() => {
    const update = () => {
      let current = 0;
      ids.forEach((id, i) => {
        const el = document.getElementById(id);
        if (el && el.getBoundingClientRect().top < 160) current = i;
      });
      // El último apartado puede ser demasiado corto para llegar arriba.
      const atEnd = window.innerHeight + window.scrollY >= document.documentElement.scrollHeight - 2;
      setActive(atEnd && window.scrollY > 0 ? ids.length - 1 : current);
    };
    update();
    window.addEventListener("scroll", update, { passive: true });
    window.addEventListener("resize", update);
    return () => {
      window.removeEventListener("scroll", update);
      window.removeEventListener("resize", update);
    };
  }, [ids]);
  return active;
}

// Los diagramas se dibujan en el navegador; mermaid solo se descarga si hacen falta.
function useDiagrams(root: React.RefObject<HTMLElement | null>, html: string, label: string) {
  const { theme } = usePrefs();
  useEffect(() => {
    const blocks = [...(root.current?.querySelectorAll<HTMLElement>(".md-mermaid") ?? [])];
    if (!blocks.length) return;
    let stale = false;
    void (async () => {
      const { default: mermaid } = await import("mermaid");
      if (stale) return;
      const css = getComputedStyle(document.documentElement);
      const v = (name: string) => css.getPropertyValue(name).trim();
      mermaid.initialize({
        startOnLoad: false,
        theme: "base",
        fontFamily: v("--body"),
        themeVariables: {
          darkMode: theme === "dark",
          background: v("--bg"),
          primaryColor: v("--surface"),
          primaryTextColor: v("--ink"),
          primaryBorderColor: v("--far3"),
          lineColor: v("--muted"),
          textColor: v("--ink"),
          edgeLabelBackground: v("--bg"),
        },
      });
      for (const [i, block] of blocks.entries()) {
        const { svg } = await mermaid.render(`diagrama-${theme}-${i}`, block.dataset.src ?? "");
        if (stale) return;
        block.innerHTML = svg;
        // Los diagramas muy anchos se desplazan en vez de encogerse hasta no leerse.
        const drawing = block.querySelector("svg");
        const natural = drawing?.viewBox.baseVal.width ?? 0;
        if (drawing && natural) drawing.style.minWidth = `${Math.round(natural * 0.75)}px`;
        block.setAttribute("role", "img");
        block.setAttribute("aria-label", label);
      }
    })().catch(() => { /* se queda el código del diagrama */ });
    return () => { stale = true; };
  }, [root, html, theme, label]);
}

function DocPage({ lang, id }: { lang: Lang; id: string }) {
  const t = UI[lang];
  const doc = getDoc(lang, id);
  const navigate = useNavigate();
  const { pathname, hash } = useLocation();
  const article = useRef<HTMLDivElement>(null);
  const toc = useRef<HTMLElement>(null);
  const [panel, setPanel] = useState<"docs" | "toc" | null>(null);

  const ids = useMemo(() => doc.sections.map((s) => s.id), [doc]);
  const active = useScrollSpy(ids);
  const body = useMemo(() => ({ __html: doc.html }), [doc]);
  useTitle(`${doc.title} · ${t.docs} · Breaksy`);
  useDiagrams(article, doc.html, t.diagram);

  useEffect(() => { storage.set("breaksy.docsLang", lang); }, [lang]);

  // La página llega en un archivo aparte: al cargar, el ancla aún no existía.
  useEffect(() => {
    if (hash) document.getElementById(decodeURIComponent(hash.slice(1)))?.scrollIntoView();
  }, [pathname]); // eslint-disable-line react-hooks/exhaustive-deps

  useEffect(() => setPanel(null), [pathname, hash]);
  useEffect(() => {
    if (!panel) return;
    const onKey = (e: KeyboardEvent) => { if (e.key === "Escape") setPanel(null); };
    document.addEventListener("keydown", onKey);
    return () => document.removeEventListener("keydown", onKey);
  }, [panel]);

  // El índice se desplaza solo para que se vea el apartado actual.
  useEffect(() => {
    const box = toc.current;
    const link = box?.querySelector<HTMLElement>("[aria-current]");
    if (!box || !link) return;
    const top = link.offsetTop;
    if (top < box.scrollTop + 40) box.scrollTop = top - 40;
    else if (top > box.scrollTop + box.clientHeight - 60) box.scrollTop = top - box.clientHeight + 60;
  }, [active]);

  // Los enlaces internos del texto pasan por el enrutador, sin recargar la web.
  const onArticleClick = (e: MouseEvent) => {
    const href = (e.target as HTMLElement).closest("a")?.getAttribute("href");
    if (!href?.startsWith("/docs/") || e.button !== 0 || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
    e.preventDefault();
    navigate(href);
  };

  // Al cambiar de idioma se conserva el apartado: los dos tienen la misma estructura.
  const translated = (other: Lang) => {
    const section = window.scrollY > 0 || hash ? getDoc(other, id).sections[active] : undefined;
    return `/docs/${other}/${id}${section ? `#${section.id}` : ""}`;
  };

  const index = DOC_IDS.indexOf(id);
  const group = GROUPS.find((g) => (g.docs as readonly string[]).includes(id))!;
  const prev = DOC_IDS[index - 1];
  const next = DOC_IDS[index + 1];

  return (
    <div className="docs" lang={lang}>
      <div className="docs-bar">
        {(["docs", "toc"] as const).map((p) => (
          <button key={p} type="button" aria-expanded={panel === p} onClick={() => setPanel(panel === p ? null : p)}>
            {p === "docs" ? t.allDocs : t.onPage}
          </button>
        ))}
      </div>

      <div className={`docs-side${panel === "docs" ? " is-open" : ""}`}>
        <div className="docs-tools">
          <DocsSearch lang={lang} />
          <div className="docs-lang" role="group" aria-label={t.language}>
            {LANGS.map((l) => (
              <Link
                key={l}
                to={`/docs/${l}/${id}`}
                lang={l}
                aria-current={l === lang ? "true" : undefined}
                onClick={(e) => {
                  e.preventDefault();
                  if (l !== lang) navigate(translated(l));
                }}
              >
                {l.toUpperCase()}
              </Link>
            ))}
          </div>
        </div>
        <nav aria-label={t.allDocs}>
          {GROUPS.map((g) => (
            <div key={g.id}>
              <p className="docs-group">{t[g.id]}</p>
              <ul>
                {g.docs.map((d) => (
                  <li key={d}>
                    <Link to={`/docs/${lang}/${d}`} aria-current={d === id ? "page" : undefined}>{getDoc(lang, d).title}</Link>
                  </li>
                ))}
              </ul>
            </div>
          ))}
        </nav>
      </div>

      <article className="docs-article">
        <p className="docs-crumb">{t.docs} / {t[group.id]}</p>
        <h1>{doc.title}</h1>
        <div ref={article} className="md" onClick={onArticleClick} dangerouslySetInnerHTML={body} />
        <div className="docs-pager">
          {prev ? <Link to={`/docs/${lang}/${prev}`}><small>← {t.prev}</small>{getDoc(lang, prev).title}</Link> : <span />}
          {next ? <Link to={`/docs/${lang}/${next}`} className="is-next"><small>{t.next} →</small>{getDoc(lang, next).title}</Link> : <span />}
        </div>
      </article>

      <nav ref={toc} className={`docs-toc${panel === "toc" ? " is-open" : ""}`} aria-label={t.onPage}>
        <p className="docs-group">{t.onPage}</p>
        <ol>
          {doc.sections.map((s, i) => (
            <li key={s.id}>
              <a
                href={`#${s.id}`}
                className={s.depth === 3 ? "is-sub" : undefined}
                aria-current={i === active ? "location" : undefined}
                onClick={() => setPanel(null)}
              >
                {s.title}
              </a>
            </li>
          ))}
        </ol>
      </nav>
    </div>
  );
}
