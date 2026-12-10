import { createContext, useContext, useEffect, useState, type ReactNode } from "react";
import { storage } from "../lib/storage";

export type ThemePref = "system" | "light" | "dark";

interface Prefs {
  theme: ThemePref;
  setTheme: (t: ThemePref) => void;
  /** Tema que se ve realmente (resuelve "system"). */
  resolvedTheme: "light" | "dark";
}

const PrefsContext = createContext<Prefs | null>(null);
const darkQuery = () => window.matchMedia("(prefers-color-scheme: dark)");

export function PrefsProvider({ children }: { children: ReactNode }) {
  const [theme, setThemeState] = useState<ThemePref>(() => {
    const t = storage.get("breaksy.theme");
    return t === "light" || t === "dark" ? t : "system";
  });
  const [systemDark, setSystemDark] = useState(() => darkQuery().matches);

  useEffect(() => {
    const q = darkQuery();
    const on = () => setSystemDark(q.matches);
    q.addEventListener("change", on);
    return () => q.removeEventListener("change", on);
  }, []);

  useEffect(() => {
    const root = document.documentElement;
    if (theme === "system") delete root.dataset.theme;
    else root.dataset.theme = theme;
  }, [theme]);

  const value: Prefs = {
    theme,
    setTheme: (t) => { setThemeState(t); storage.set("breaksy.theme", t); },
    resolvedTheme: theme === "system" ? (systemDark ? "dark" : "light") : theme,
  };
  return <PrefsContext.Provider value={value}>{children}</PrefsContext.Provider>;
}

export function usePrefs(): Prefs {
  const p = useContext(PrefsContext);
  if (!p) throw new Error("usePrefs fuera de PrefsProvider");
  return p;
}
