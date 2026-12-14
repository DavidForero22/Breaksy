// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useLayoutEffect, useState } from "react";
import { Link, NavLink, useLocation } from "react-router-dom";
import { Icon } from "./Icon";
import { usePrefs } from "../app/prefs";
import { docsLinks } from "../lib/links";

export function Logo() {
  return (
    <Link to="/" className="logo" aria-label="Breaksy, inicio">
      {/* La taza del icono de la app (assets/icon/icon.svg), recortada a su contorno para alinearla con el nombre */}
      <svg viewBox="2.5 5.5 43.5 37.5" aria-hidden="true">
        <path d="M34 18h2a7.5 7.5 0 0 1 0 15h-4" fill="none" stroke="#2F6FDB" strokeWidth="5" strokeLinecap="round" />
        <path d="M2.5 12v19c0 7.5 7 12 16 12s16-4.5 16-12V12z" fill="#2F6FDB" />
        <ellipse cx="18.5" cy="12" rx="16" ry="6.5" fill="#A9C6F5" />
        <ellipse cx="18.5" cy="12.3" rx="14" ry="4.9" fill="#102A63" />
      </svg>
      Breaksy
    </Link>
  );
}

export function SiteHeader() {
  const { theme, toggleTheme } = usePrefs();
  const [open, setOpen] = useState(false);
  const { pathname, hash } = useLocation();

  // La cabecera cambia de aspecto en el mismo render que la página, así que la
  // nueva maqueta ya está puesta mientras la anterior sale. Lo que dependa de la
  // ruta va en useLayoutEffect: React deja los useEffect para cuando la
  // transición ha terminado, y el cambio se vería como un salto.
  const over = pathname === "/";
  // «Bajado» se asocia a la página en la que se midió: al cambiar vale false desde
  // el primer render (la página nueva empieza arriba).
  const [scroll, setScroll] = useState({ path: pathname, on: false });
  const scrolled = scroll.path === pathname && scroll.on;
  // Sin transiciones de fondo y posición al cambiar de aspecto con la página
  // (se veía una caja sólida que se desvanecía).
  const [settled, setSettled] = useState(pathname);
  const settling = settled !== pathname;
  useEffect(() => {
    if (settled === pathname) return;
    const t = window.setTimeout(() => setSettled(pathname), 600);
    return () => window.clearTimeout(t);
  }, [settled, pathname]);

  // La cabecera va siempre fija. En el inicio flota sobre la ventana y al bajar
  // toma fondo propio; en el resto de páginas solo marca la línea inferior.
  const measure = () => setScroll((p) => {
    const on = window.scrollY > 24;
    return p.path === pathname && p.on === on ? p : { path: pathname, on };
  });
  // La página nueva empieza arriba; si llega por un ancla, el scroll corrige el valor.
  useLayoutEffect(() => setScroll({ path: pathname, on: false }), [pathname]);
  useLayoutEffect(() => {
    window.addEventListener("scroll", measure, { passive: true });
    return () => window.removeEventListener("scroll", measure);
  }, [pathname]); // eslint-disable-line react-hooks/exhaustive-deps

  useLayoutEffect(() => setOpen(false), [pathname, hash]);
  useEffect(() => {
    if (!open) return;
    const onKey = (e: KeyboardEvent) => { if (e.key === "Escape") setOpen(false); };
    document.addEventListener("keydown", onKey);
    return () => document.removeEventListener("keydown", onKey);
  }, [open]);

  const themeLabel = theme === "dark" ? "Cambiar a tema claro" : "Cambiar a tema oscuro";

  return (
    <header className={`site-header${over ? " is-over" : ""}${scrolled ? " is-scrolled" : ""}${settling ? " is-settling" : ""}`}>
      <div className="wrap header-row">
        <Logo />
        <nav aria-label="Principal" className={`nav${open ? " is-open" : ""}`} id="nav">
          <NavLink to="/" end>Inicio</NavLink>
          <NavLink to="/personalizacion">Personalización</NavLink>
          <NavLink to="/investigacion">Investigación</NavLink>
          <NavLink to="/saber-mas">Saber más</NavLink>
          <a href={docsLinks.index} target="_blank" rel="noreferrer">Documentación<Icon name="external" /></a>
        </nav>
        <div className="header-tools">
          <button type="button" className="icon-btn" onClick={toggleTheme} aria-label={themeLabel} title={themeLabel}>
            <Icon name={theme === "dark" ? "sun" : "moon"} />
          </button>
          <Link to="/descargas" className="btn btn-p btn-sm">Descargar</Link>
          <button
            type="button"
            className="icon-btn menu-btn"
            aria-expanded={open}
            aria-controls="nav"
            aria-label={open ? "Cerrar menú" : "Abrir menú"}
            onClick={() => setOpen((o) => !o)}
          >
            <Icon name={open ? "close" : "menu"} />
          </button>
        </div>
      </div>
    </header>
  );
}
