// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useLayoutEffect, useRef, ViewTransition } from "react";
import { Outlet, useLocation } from "react-router-dom";
import { SiteFooter } from "../components/SiteFooter";
import { SiteHeader } from "../components/SiteHeader";
import { useT } from "../lib/i18n";
import { useReveal } from "../lib/reveal";

// Orden del menú: decide si el cambio de página «avanza» (entra por la derecha)
// o «retrocede» (entra por la izquierda).
const ORDER = ["/", "/personalizacion", "/investigacion", "/saber-mas", "/docs", "/descargas"];
// Toda la documentación cuenta como una sola página: al cambiar de documento no se anima.
const pageOf = (path: string) => (path.startsWith("/docs") ? "/docs" : path);
const rank = (path: string) => { const i = ORDER.indexOf(pageOf(path)); return i < 0 ? ORDER.length : i; };

// Lleva arriba al cambiar de página y resuelve las anclas (/investigacion#referencias)
// cuando el contenido ya está pintado. También deja dicha la dirección para la
// transición (--vt-dir), antes de que el navegador la anime.
function RouteEffects() {
  const { pathname, hash } = useLocation();
  const prev = useRef(pathname);

  useLayoutEffect(() => {
    if (prev.current !== pathname) {
      const dir = rank(pathname) >= rank(prev.current) ? 1 : -1;
      document.documentElement.style.setProperty("--vt-dir", String(dir));
      prev.current = pathname;
    }
    if (!hash) { window.scrollTo({ top: 0, behavior: "instant" as ScrollBehavior }); return; }
    const id = decodeURIComponent(hash.slice(1));
    const raf = requestAnimationFrame(() => document.getElementById(id)?.scrollIntoView({ block: "start" }));
    return () => cancelAnimationFrame(raf);
  }, [pathname, hash, prev]);

  useReveal(pathname);
  return null;
}

export function Layout() {
  const { t } = useT();
  const { pathname } = useLocation();
  return (
    <>
      <a className="skip-link" href="#contenido">{t("Saltar al contenido", "Skip to content")}</a>
      <RouteEffects />
      <SiteHeader />
      {/* La cabecera se queda quieta; lo de debajo sale y entra al cambiar de ruta. */}
      <ViewTransition key={pageOf(pathname)} enter="page-in" exit="page-out" update="none" share="none" default="none">
        <div className="page">
          <main id="contenido" tabIndex={-1}>
            <Outlet />
          </main>
          <SiteFooter />
        </div>
      </ViewTransition>
    </>
  );
}
