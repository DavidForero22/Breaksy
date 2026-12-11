import { useEffect, useLayoutEffect, useState } from "react";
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

// Lo que dura la salida de la página (ver «page-out» en site.css).
const HOLD = 140;

export function SiteHeader() {
  const { theme, toggleTheme } = usePrefs();
  const [open, setOpen] = useState(false);
  const { pathname, hash } = useLocation();

  // La cabecera conserva el aspecto de la página que se va mientras esta sale
  // (HOLD ms) y adopta el nuevo de golpe cuando entra la siguiente. Si cambiara
  // antes, quedaría transparente sobre el texto de la página que sale.
  const [shown, setShown] = useState(pathname);
  useEffect(() => {
    if (shown === pathname) return;
    const t = window.setTimeout(() => setShown(pathname), HOLD);
    return () => window.clearTimeout(t);
  }, [shown, pathname]);

  const over = shown === "/";
  // «Bajado» se asocia a la página en la que se midió: al cambiar vale false desde
  // el primer render (la página nueva empieza arriba).
  const [scroll, setScroll] = useState({ path: shown, on: false });
  const scrolled = scroll.path === shown && scroll.on;
  // Sin transiciones de fondo y posición al cambiar de aspecto con la página
  // (se veía una caja sólida que se desvanecía).
  const [settled, setSettled] = useState(shown);
  const settling = settled !== shown;
  useEffect(() => {
    if (settled === shown) return;
    const t = window.setTimeout(() => setSettled(shown), 600);
    return () => window.clearTimeout(t);
  }, [settled, shown]);

  // La cabecera va siempre fija. En el inicio flota sobre la ventana y al bajar
  // toma fondo propio; en el resto de páginas solo marca la línea inferior.
  const measure = () => setScroll((p) => {
    const on = window.scrollY > 24;
    return p.path === shown && p.on === on ? p : { path: shown, on };
  });
  // La página nueva empieza arriba; si llega por un ancla, el scroll corrige el valor.
  useLayoutEffect(() => setScroll({ path: shown, on: false }), [shown]);
  useEffect(() => {
    window.addEventListener("scroll", measure, { passive: true });
    return () => window.removeEventListener("scroll", measure);
  }, [shown]); // eslint-disable-line react-hooks/exhaustive-deps

  useEffect(() => setOpen(false), [pathname, hash]);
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
