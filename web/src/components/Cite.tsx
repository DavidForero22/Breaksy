// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useId, useLayoutEffect, useRef, useState } from "react";
import { createPortal } from "react-dom";
import { Link } from "react-router-dom";
import { refNumber, refText, type RefKey } from "../content/refs";
import { useT } from "../lib/i18n";

// Nota al pie: un número volado que abre una nota pequeña desde su origen.
// Escape o un clic fuera la cierran; el foco vuelve al número.

export function Cite({ k }: { k: RefKey }) {
  const { lang, t } = useT();
  const r = refText(k, lang);
  const n = refNumber(k);
  const [open, setOpen] = useState(false);
  const [pos, setPos] = useState<{ left: number; top: number; ox: number } | null>(null);
  const btn = useRef<HTMLButtonElement>(null);
  const pop = useRef<HTMLDivElement>(null);
  const id = useId();

  useLayoutEffect(() => {
    if (!open || !btn.current) return;
    const place = () => {
      const b = btn.current!.getBoundingClientRect();
      const w = Math.min(360, window.innerWidth - 32);
      const left = Math.max(16, Math.min(b.left + b.width / 2 - 24, window.innerWidth - w - 16));
      setPos({ left: left + window.scrollX, top: b.bottom + 8 + window.scrollY, ox: b.left + b.width / 2 - left });
    };
    place();
    window.addEventListener("resize", place);
    return () => window.removeEventListener("resize", place);
  }, [open]);

  useEffect(() => {
    if (!open) return;
    const onKey = (e: KeyboardEvent) => { if (e.key === "Escape") { setOpen(false); btn.current?.focus(); } };
    const onDown = (e: PointerEvent) => {
      const t = e.target as Node;
      if (!pop.current?.contains(t) && !btn.current?.contains(t)) setOpen(false);
    };
    document.addEventListener("keydown", onKey);
    document.addEventListener("pointerdown", onDown);
    return () => { document.removeEventListener("keydown", onKey); document.removeEventListener("pointerdown", onDown); };
  }, [open]);

  return (
    <>
      <sup className="fn">
        <button
          ref={btn}
          type="button"
          aria-expanded={open}
          aria-controls={open ? id : undefined}
          aria-label={`${t("Nota", "Note")} ${n}: ${r.short}`}
          onClick={() => setOpen((o) => !o)}
        >{n}</button>
      </sup>
      {open && pos && createPortal(
        <div
          ref={pop}
          id={id}
          className="pop"
          role="note"
          style={{ left: pos.left, top: pos.top, transformOrigin: `${pos.ox}px 0` }}
        >
          <p className="pop-src">{r.short}</p>
          <p className="pop-design">{r.design}</p>
          <p>{r.result}</p>
          <p className="pop-links">
            <a href={r.url} target="_blank" rel="noreferrer">{t("Leer la fuente", "Read the source")}</a>
            <Link to={`/investigacion#ref-${k}`} onClick={() => setOpen(false)}>{t("Todas las referencias", "All references")}</Link>
          </p>
        </div>,
        document.body,
      )}
    </>
  );
}
