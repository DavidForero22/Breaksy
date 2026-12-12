// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useLayoutEffect } from "react";

// Revelado «Horizonte»: al bajar, cada bloque llega una sola vez (sube 8 px y se
// funde) y las líneas se dibujan de izquierda a derecha.
//
// - No hace falta tocar las páginas: este hook elige los bloques por su lugar en
//   la maqueta (ver `collect`).
// - El estado oculto solo existe cuando este código ya se ha ejecutado, así que
//   sin JavaScript el contenido se ve entero.
// - Lo que ya está en pantalla al entrar no se anima: de eso se encarga la
//   transición de página, o es el primer pantallazo.
// - Solo se animan transform y opacity. Con «reducir movimiento» queda un
//   fundido corto (ver site.css).

const MAX_STEP = 5; // tope del escalón: ~350 ms en total

type El = HTMLElement | SVGElement;
interface Item { el: El; step: number; line: boolean }

function collect(root: ParentNode): Item[] {
  const out: Item[] = [];
  const seen = new Set<Element>();
  const add = (el: Element | null, step = 0, line = false) => {
    if (!(el instanceof HTMLElement || el instanceof SVGElement) || seen.has(el) || el.classList.contains("visually-hidden")) return;
    seen.add(el);
    out.push({ el, step: Math.min(step, MAX_STEP), line });
  };

  // Grupos: se revelan sus hijos de uno en uno.
  const groups = root.querySelectorAll(".section :is(.four, .notes), .section .timeline ol");
  groups.forEach((g) => [...g.children].forEach((c, i) => add(c, i)));
  root.querySelectorAll(".section .timeline > .hz-rule").forEach((l) => add(l, 0, true));

  // Resto: cada hijo directo de la columna de una sección, y de cada capítulo.
  root.querySelectorAll(".section > .wrap > *, .chapter > *").forEach((el) => {
    if (el.matches(".four, .notes, .timeline")) return;
    add(el);
  });
  return out;
}

export function useReveal(pathname: string) {
  useLayoutEffect(() => {
    if (!("IntersectionObserver" in window)) return;
    const main = document.getElementById("contenido");
    if (!main) return;

    const vh = window.innerHeight;
    const pending: Item[] = [];
    for (const it of collect(main)) {
      const attr = it.line ? "data-rl" : "data-r";
      const state = it.el.getAttribute(attr);
      if (state === "1") continue; // ya revelado
      if (state === null) {
        // Primera vez: lo que ya está a la vista (o por encima) se queda como está.
        if (it.el.getBoundingClientRect().top < vh * 0.9) continue;
        it.el.style.setProperty("--i", String(it.step));
        it.el.setAttribute(attr, "0");
      }
      pending.push(it); // «0»: pendiente (también tras el doble montaje de StrictMode)
    }

    const io = new IntersectionObserver(
      (entries) => {
        for (const e of entries) {
          if (!e.isIntersecting) continue;
          const el = e.target as El;
          el.setAttribute(el.hasAttribute("data-rl") ? "data-rl" : "data-r", "1");
          io.unobserve(el);
        }
      },
      { rootMargin: "0px 0px -10% 0px", threshold: 0 },
    );
    pending.forEach((it) => io.observe(it.el));
    return () => io.disconnect();
  }, [pathname]);
}
