// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useLayoutEffect, useRef, useState, type ReactNode } from "react";
import { useT } from "../lib/i18n";

// Capítulos de una página larga y su índice lateral.

export interface Section { id: string; title: string; short: string }

export const pad = (i: number) => String(i + 1).padStart(2, "0");

// Capítulo visible: el que cruza la franja del 30 % superior de la ventana.
export function useActiveSection(sections: readonly Section[]): number {
  const [active, setActive] = useState(0);
  useEffect(() => {
    const els = sections.map((s) => document.getElementById(s.id)).filter((e): e is HTMLElement => !!e);
    const io = new IntersectionObserver(
      (entries) => {
        for (const e of entries) if (e.isIntersecting) setActive(sections.findIndex((s) => s.id === e.target.id));
      },
      { rootMargin: "-30% 0px -60% 0px" },
    );
    els.forEach((e) => io.observe(e));
    return () => io.disconnect();
  }, [sections]);
  return active;
}

// Índice lateral: una línea con un sol que baja al ritmo de la lectura.
export function PageIndex({ sections, active }: { sections: readonly Section[]; active: number }) {
  const { t } = useT();
  const items = useRef<(HTMLLIElement | null)[]>([]);
  const [y, setY] = useState(0);
  useLayoutEffect(() => {
    const li = items.current[active];
    if (li) setY(li.offsetTop + li.offsetHeight / 2);
  }, [active]);
  return (
    <nav className="rail" aria-label={t("En esta página", "On this page")}>
      <p className="rail-title">{t("En esta página", "On this page")}</p>
      <div className="rail-track">
        <div className="rail-fill" style={{ height: y }} aria-hidden="true" />
        <ol>
          {sections.map((s, i) => (
            <li key={s.id} ref={(el) => { items.current[i] = el; }} className={i === active ? "is-on" : undefined}>
              <a href={`#${s.id}`} aria-current={i === active ? "location" : undefined}>
                <b className="num">{pad(i)}</b>{s.short}
              </a>
            </li>
          ))}
        </ol>
        <i className="rail-sun" style={{ top: y }} aria-hidden="true" />
      </div>
    </nav>
  );
}

/** `n` es la posición en el índice; las páginas sin índice no lo ponen. */
export function Chapter({ id, title, n, intro, children }: { id: string; title: string; n?: number; intro?: ReactNode; children?: ReactNode }) {
  return (
    <section className="chapter" id={id} aria-labelledby={`${id}-title`}>
      <header className="chapter-head">
        {n === undefined ? null : <span className="chapter-n num" aria-hidden="true">{pad(n)}</span>}
        <h2 id={`${id}-title`}>{title}</h2>
      </header>
      {intro ? <p className="chapter-intro">{intro}</p> : null}
      {children}
    </section>
  );
}
