// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { usePrefs } from "../app/prefs";
import type { Lang } from "../content/docs";

/**
 * Idioma elegido y un selector de texto: t(español, inglés) devuelve el que toca.
 * Los dos textos van juntos en el código para que no se desfasen al editarlos.
 */
export function useT() {
  const { lang } = usePrefs();
  const t = <T,>(es: T, en: T): T => (lang === "en" ? en : es);
  return { lang, t };
}

export type { Lang };
