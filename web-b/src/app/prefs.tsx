// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { createContext, useContext, useEffect, useState, type ReactNode } from "react";
import { storage } from "../lib/storage";

// El diseño B nace oscuro (una ventana al atardecer). El claro es opcional.
export type Theme = "dark" | "light";

interface Prefs { theme: Theme; toggleTheme: () => void }

const PrefsContext = createContext<Prefs | null>(null);

export function PrefsProvider({ children }: { children: ReactNode }) {
  const [theme, setTheme] = useState<Theme>(() => (storage.get("breaksy.theme") === "light" ? "light" : "dark"));

  useEffect(() => {
    document.documentElement.dataset.theme = theme;
    document.querySelector('meta[name="theme-color"]')?.setAttribute("content", theme === "dark" ? "#12161D" : "#EEF1F3");
  }, [theme]);

  const toggleTheme = () => {
    const next = theme === "dark" ? "light" : "dark";
    setTheme(next);
    storage.set("breaksy.theme", next);
  };
  return <PrefsContext.Provider value={{ theme, toggleTheme }}>{children}</PrefsContext.Provider>;
}

export function usePrefs(): Prefs {
  const p = useContext(PrefsContext);
  if (!p) throw new Error("usePrefs fuera de PrefsProvider");
  return p;
}
