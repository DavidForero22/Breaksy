// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useMemo, useRef, useState } from "react";
import { useNavigate } from "react-router-dom";
import { DOC_IDS, getDoc, UI, type Lang } from "../content/docs";

interface Hit { to: string; title: string; doc: string; snippet: string }

// Sin acentos ni mayúsculas, conservando la longitud para recortar el fragmento.
const fold = (s: string) => Array.from(s, (c) => c.normalize("NFD")[0]!.toLowerCase()).join("");

function find(lang: Lang, query: string): Hit[] {
  const needle = fold(query.trim());
  const inTitle: Hit[] = [];
  const inText: Hit[] = [];
  for (const id of DOC_IDS) {
    const doc = getDoc(lang, id);
    const entries = [
      { hash: "", title: doc.title, text: doc.intro },
      ...doc.sections.map((s) => ({ hash: `#${s.id}`, title: s.title, text: s.text })),
    ];
    for (const e of entries) {
      const hit = { to: `/docs/${lang}/${id}${e.hash}`, title: e.title, doc: doc.title };
      if (fold(e.title).includes(needle)) inTitle.push({ ...hit, snippet: "" });
      else if (needle.length > 2) {
        const at = fold(e.text).indexOf(needle);
        if (at >= 0) inText.push({ ...hit, snippet: `…${Array.from(e.text).slice(Math.max(0, at - 30), at + 70).join("")}…` });
      }
    }
  }
  return [...inTitle, ...inText].slice(0, 30);
}

export function DocsSearch({ lang }: { lang: Lang }) {
  const t = UI[lang];
  const navigate = useNavigate();
  const dialog = useRef<HTMLDialogElement>(null);
  const list = useRef<HTMLUListElement>(null);
  const [query, setQuery] = useState("");
  const [sel, setSel] = useState(0);
  const [open, setOpen] = useState(false);
  const hits = useMemo(() => (open ? find(lang, query) : []), [open, lang, query]);

  const show = () => {
    setQuery("");
    setSel(0);
    setOpen(true);
    dialog.current?.showModal();
  };
  const go = (to: string) => {
    dialog.current?.close();
    navigate(to);
  };

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      if ((e.ctrlKey || e.metaKey) && e.key.toLowerCase() === "k") {
        e.preventDefault();
        if (!dialog.current?.open) show();
      }
    };
    document.addEventListener("keydown", onKey);
    return () => document.removeEventListener("keydown", onKey);
  }, []);

  useEffect(() => {
    list.current?.children[sel]?.scrollIntoView({ block: "nearest" });
  }, [sel]);

  return (
    <>
      <button type="button" className="docs-search-btn" onClick={show}>
        {t.search}<kbd>Ctrl K</kbd>
      </button>
      <dialog
        ref={dialog}
        className="docs-search"
        aria-label={t.searchAll}
        onClose={() => setOpen(false)}
        onClick={(e) => { if (e.target === dialog.current) dialog.current?.close(); }}
      >
        <input
          type="search"
          value={query}
          placeholder={t.searchAll}
          aria-label={t.searchAll}
          autoComplete="off"
          onChange={(e) => { setQuery(e.target.value); setSel(0); }}
          onKeyDown={(e) => {
            if (e.key === "ArrowDown") { e.preventDefault(); setSel((s) => Math.min(s + 1, hits.length - 1)); }
            if (e.key === "ArrowUp") { e.preventDefault(); setSel((s) => Math.max(s - 1, 0)); }
            if (e.key === "Enter" && hits[sel]) { e.preventDefault(); go(hits[sel].to); }
            // En un campo de búsqueda el primer Escape solo borra: aquí cierra.
            if (e.key === "Escape") { e.preventDefault(); dialog.current?.close(); }
          }}
        />
        <ul ref={list}>
          {hits.map((h, i) => (
            <li key={h.to}>
              <button type="button" className={i === sel ? "is-on" : undefined} onClick={() => go(h.to)}>
                <span>{h.title}<small>{h.doc}</small></span>
                {h.snippet ? <em>{h.snippet}</em> : null}
              </button>
            </li>
          ))}
        </ul>
        {open && !hits.length ? <p className="muted">{t.noHits}</p> : null}
      </dialog>
    </>
  );
}
