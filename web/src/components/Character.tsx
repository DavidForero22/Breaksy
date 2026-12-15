// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useRef, useState } from "react";
import { characterSVG, stateLabel, type AppState, type CharSet } from "../lib/characters";
import { useT } from "../lib/i18n";
import { useReducedMotion } from "../lib/useReducedMotion";

const SET_NAME: Record<CharSet, { es: string; en: string }> = { gato: { es: "Gato", en: "Cat" } };

interface Props {
  set?: CharSet;
  state: AppState;
  /** Imagen que sustituye al dibujo (la del visitante o un boceto). */
  image?: string | null;
  /** Nombre accesible de la imagen; por defecto «Tu imagen» / «Your image». */
  imageName?: string;
  className?: string;
  /** Sin nombre accesible cuando el texto de al lado ya lo describe. */
  decorative?: boolean;
}

/** Personaje con fundido y 2 px de desenfoque al cambiar de estado. */
export function Character({ set = "gato", state, image, imageName, className, decorative }: Props) {
  const { lang, t } = useT();
  const reduced = useReducedMotion();
  const key = `${image ?? set}|${state}`;
  const [shown, setShown] = useState({ key, set, state, image });
  const [swapping, setSwapping] = useState(false);
  const timer = useRef<number | undefined>(undefined);

  useEffect(() => {
    if (key === shown.key) return;
    if (reduced) { setShown({ key, set, state, image }); return; }
    setSwapping(true);
    window.clearTimeout(timer.current);
    timer.current = window.setTimeout(() => {
      setShown({ key, set, state, image });
      setSwapping(false);
    }, 140);
    return () => window.clearTimeout(timer.current);
  }, [key, set, state, image, reduced, shown.key]);

  const label = `${shown.image ? (imageName ?? t("Tu imagen", "Your image")) : SET_NAME[shown.set][lang]}: ${stateLabel(shown.state, lang).toLowerCase()}`;
  const a11y = decorative ? { "aria-hidden": true } : { role: "img", "aria-label": label };

  return (
    <div className={`char${swapping ? " is-swapping" : ""} ${className ?? ""}`} {...a11y}>
      {shown.image
        ? <img src={shown.image} alt="" draggable={false} />
        : <span className="char-art" dangerouslySetInnerHTML={{ __html: characterSVG(shown.set, shown.state) }} />}
    </div>
  );
}
