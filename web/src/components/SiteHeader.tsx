import { useEffect, useState } from "react";
import { Link, NavLink, useLocation } from "react-router-dom";
import { usePrefs } from "../app/prefs";
import { availableLangs, useContent, type Lang } from "../content";
import { characterSrc } from "../lib/character";
import { links } from "../lib/links";
import { Icon } from "./Icon";

function Brand({ className }: { className?: string }) {
  return (
    <Link className={["wordmark", "brand", className].filter(Boolean).join(" ")} to="/">
      <img className="char" src={characterSrc("waiting")} alt="" width={40} height={40} />
      Breaksy
    </Link>
  );
}

function Selectors() {
  const t = useContent();
  const { resolvedTheme, setTheme } = usePrefs();
  const langs: Lang[] = ["es", "en"];
  const themes = [["light", "sun"], ["dark", "moon"]] as const;

  return (
    <>
      <span className="pill-pick" role="group" aria-label={t.prefs.language}>
        {langs.map((l) => (
          <button
            key={l}
            type="button"
            aria-pressed={t.lang === l}
            disabled={!availableLangs.includes(l)}
            title={availableLangs.includes(l) ? undefined : t.prefs.soon}
          >
            {l.toUpperCase()}
          </button>
        ))}
      </span>
      <span className="pill-pick" role="group" aria-label={t.prefs.theme}>
        {themes.map(([k, icon]) => (
          <button
            key={k}
            type="button"
            aria-pressed={resolvedTheme === k}
            aria-label={t.prefs[k]}
            title={t.prefs[k]}
            onClick={() => setTheme(k)}
          >
            <Icon name={icon} />
          </button>
        ))}
      </span>
    </>
  );
}

export function SiteHeader() {
  const t = useContent();
  const [open, setOpen] = useState(false);
  const { pathname } = useLocation();
  useEffect(() => setOpen(false), [pathname]);

  const items = [
    { to: "/", label: t.nav.home, end: true },
    { to: "/saber-mas", label: t.nav.more, end: false },
    { to: "/docs", label: t.nav.docs, end: false },
  ];
  const navItems = (
    <>
      {items.map((i) => (
        <NavLink key={i.to} to={i.to} end={i.end}>{i.label}</NavLink>
      ))}
      <a href={links.repo}>{t.nav.github}</a>
    </>
  );

  return (
    <header className="site-head">
      <div className="row">
        <div className="m"><Brand /></div>
        <div className="c wide">
          <Brand className="wm-mobile" />
          <nav className="tabs" aria-label={t.nav.primary}>{navItems}</nav>
          <div className="tools">
            <Selectors />
            <button
              type="button"
              className="menu-btn"
              aria-expanded={open}
              aria-controls="menu-panel"
              aria-label={open ? t.nav.close : t.nav.menu}
              onClick={() => setOpen((o) => !o)}
            >
              <Icon name={open ? "close" : "menu"} />
            </button>
          </div>
        </div>
      </div>
      <nav id="menu-panel" className={open ? "menu-panel open" : "menu-panel"} aria-label={t.nav.primary}>
        {navItems}
      </nav>
    </header>
  );
}
