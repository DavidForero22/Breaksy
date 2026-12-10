import { useEffect, useState } from "react";
import { Link, NavLink, useLocation } from "react-router-dom";
import { Icon } from "./Icon";
import { usePrefs } from "../app/prefs";
import { docsLinks } from "../lib/links";

export function Logo() {
  return (
    <Link to="/" className="logo" aria-label="Breaksy, inicio">
      <svg viewBox="0 0 28 20" aria-hidden="true"><path d="M1 13h26" className="logo-line" /><circle cx="14" cy="6.5" r="3.2" className="logo-sun" /></svg>
      Breaksy
    </Link>
  );
}

export function SiteHeader() {
  const { theme, toggleTheme } = usePrefs();
  const [open, setOpen] = useState(false);
  const { pathname, hash } = useLocation();
  const over = pathname === "/";
  const [scrolled, setScrolled] = useState(false);

  // En el inicio la cabecera va fija sobre la ventana; al bajar toma fondo propio.
  useEffect(() => {
    if (!over) return;
    const on = () => setScrolled(window.scrollY > 24);
    on();
    window.addEventListener("scroll", on, { passive: true });
    return () => window.removeEventListener("scroll", on);
  }, [over]);

  useEffect(() => setOpen(false), [pathname, hash]);
  useEffect(() => {
    if (!open) return;
    const onKey = (e: KeyboardEvent) => { if (e.key === "Escape") setOpen(false); };
    document.addEventListener("keydown", onKey);
    return () => document.removeEventListener("keydown", onKey);
  }, [open]);

  const themeLabel = theme === "dark" ? "Cambiar a tema claro" : "Cambiar a tema oscuro";

  return (
    <header className={`site-header${over ? " is-over" : ""}${over && scrolled ? " is-scrolled" : ""}`}>
      <div className="wrap header-row">
        <Logo />
        <nav aria-label="Principal" className={`nav${open ? " is-open" : ""}`} id="nav">
          <NavLink to="/por-que-descansar">Por qué descansar</NavLink>
          <Link to="/#personalizar">Personalizar</Link>
          <NavLink to="/saber-mas">Saber más</NavLink>
          <a href={docsLinks.index} target="_blank" rel="noreferrer">Documentación<Icon name="external" /></a>
        </nav>
        <div className="header-tools">
          <button type="button" className="icon-btn" onClick={toggleTheme} aria-label={themeLabel} title={themeLabel}>
            <Icon name={theme === "dark" ? "sun" : "moon"} />
          </button>
          <Link to="/#descargar" className="btn btn-p btn-sm">Descargar</Link>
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
