// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { createContext, useCallback, useContext, useEffect, useRef, useState, type ReactNode } from "react";
import { flushSync } from "react-dom";
import type { Lang } from "../content/docs";
import { storage } from "../lib/storage";

// El diseño B nace oscuro (una ventana al atardecer). El claro es opcional.
export type Theme = "dark" | "light";

interface Prefs { theme: Theme; toggleTheme: () => void; lang: Lang; setLang: (lang: Lang) => void }

const PrefsContext = createContext<Prefs | null>(null);

export function PrefsProvider({ children }: { children: ReactNode }) {
  const [theme, setTheme] = useState<Theme>(() => (storage.get("breaksy.theme") === "light" ? "light" : "dark"));

  const fade = useRef<ViewTransition | null>(null);

  // El idioma elegido (inglés si no hay ninguno): lo usan todas las páginas y la documentación.
  const [lang, setLangState] = useState<Lang>(() => (storage.get("breaksy.lang") === "es" ? "es" : "en"));
  const setLang = useCallback((next: Lang) => {
    storage.set("breaksy.lang", next);
    setLangState(next);
  }, []);

  useEffect(() => { document.documentElement.lang = lang; }, [lang]);

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute("content", theme === "dark" ? "#12161D" : "#EEF1F3");
  }, [theme]);

  const toggleTheme = () => {
    const next = theme === "dark" ? "light" : "dark";
    storage.set("breaksy.theme", next);

    // La página se funde de un tema al otro; sin View Transitions, cambia de golpe.
    if (!document.startViewTransition) { setTheme(next); return; }
    const root = document.documentElement;
    root.classList.add("theme-fade");
    const transition = document.startViewTransition(() => {
      // El atributo se pone ya, para que la «foto» nueva salga con el tema nuevo
      root.dataset.theme = next;
      flushSync(() => setTheme(next));
    });
    fade.current = transition;
    transition.finished.finally(() => {
      // Con dos clics seguidos, solo el último fundido retira la clase
      if (fade.current === transition) root.classList.remove("theme-fade");
    });
  };
  return <PrefsContext.Provider value={{ theme, toggleTheme, lang, setLang }}>{children}</PrefsContext.Provider>;
}

export function usePrefs(): Prefs {
  const p = useContext(PrefsContext);
  if (!p) throw new Error("usePrefs fuera de PrefsProvider");
  return p;
}
