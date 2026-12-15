// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useLayoutEffect, useState } from "react";
import { Link, NavLink, useLocation, useNavigate } from "react-router-dom";
import { Icon } from "./Icon";
import { usePrefs } from "../app/prefs";
import { useT } from "../lib/i18n";

export function Logo() {
  const { t } = useT();
  return (
    <Link to="/" className="logo" aria-label={t("Breaksy, inicio", "Breaksy, home")}>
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

// El selector está en toda la web: cambia el idioma de todas las páginas y, dentro
// de la documentación, también el del documento que se está leyendo.
function LanguageSwitch() {
  const { lang, setLang } = usePrefs();
  const { pathname, hash } = useLocation();
  const navigate = useNavigate();
  const [, urlLang, slug] = pathname.match(/^\/docs\/(es|en)\/([\w-]+)/) ?? [];
  const current = urlLang ?? lang;
  const change = (next: "es" | "en") => {
    setLang(next);
    if (!slug) return;
    if (next === current) return;
    // Apartado que marca el índice, para seguir en él al cambiar de idioma.
    const toc = [...document.querySelectorAll(".docs-toc a")];
    const section = window.scrollY > 0 || hash ? toc.findIndex((a) => a.hasAttribute("aria-current")) : -1;
    navigate(`/docs/${next}/${slug}`, { state: { section } });
  };

  return (
    <div className="lang">
      <div className="lang-switch" data-current={current} role="group" aria-label={current === "en" ? "Language" : "Idioma"}>
        {(["es", "en"] as const).map((l) => (
          <button key={l} type="button" lang={l} aria-pressed={l === current} onClick={() => change(l)}>
            {l.toUpperCase()}
          </button>
        ))}
      </div>
    </div>
  );
}

export function SiteHeader() {
  const { theme, toggleTheme, lang } = usePrefs();
  const { t } = useT();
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

  const themeLabel = theme === "dark" ? t("Cambiar a tema claro", "Switch to light theme") : t("Cambiar a tema oscuro", "Switch to dark theme");

  return (
    <header className={`site-header${over ? " is-over" : ""}${scrolled ? " is-scrolled" : ""}${settling ? " is-settling" : ""}`}>
      <div className="wrap header-row">
        <Logo />
        <nav aria-label={t("Principal", "Main")} className={`nav${open ? " is-open" : ""}`} id="nav">
          <NavLink to="/" end>{t("Inicio", "Home")}</NavLink>
          <NavLink to="/personalizacion">{t("Personalización", "Customization")}</NavLink>
          <NavLink to="/investigacion">{t("Investigación", "Research")}</NavLink>
          <NavLink to="/saber-mas">{t("Saber más", "Learn more")}</NavLink>
          {/* Directo al documento: pasar por /docs añade una redirección que se nota. */}
          <Link to={`/docs/${lang}/user-guide`} aria-current={pathname.startsWith("/docs") ? "page" : undefined}>{t("Documentación", "Documentation")}</Link>
        </nav>
        <div className="header-tools">
          <LanguageSwitch />
          <button type="button" className="icon-btn" onClick={toggleTheme} aria-label={themeLabel} title={themeLabel}>
            <Icon name={theme === "dark" ? "sun" : "moon"} />
          </button>
          <Link to="/descargas" className="btn btn-p btn-sm"><Icon name="download" />{t("Descargar", "Download")}</Link>
          <button
            type="button"
            className="icon-btn menu-btn"
            aria-expanded={open}
            aria-controls="nav"
            aria-label={open ? t("Cerrar menú", "Close menu") : t("Abrir menú", "Open menu")}
            onClick={() => setOpen((o) => !o)}
          >
            <Icon name={open ? "close" : "menu"} />
          </button>
        </div>
      </div>
    </header>
  );
}
