// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useState } from "react";
import { Character } from "./Character";
import { STATE_LABEL, type AppState } from "../lib/characters";

// Los primeros dibujos de la aplicación, antes del gato. Se leen del repositorio.
import bocetoAwaken from "../../../assets/character/fallback/awaken.png";
import bocetoWarning from "../../../assets/character/fallback/warning.png";
import bocetoSerious from "../../../assets/character/fallback/serious_warning.png";
import bocetoBlocked from "../../../assets/character/fallback/blocked_2.png";
import bocetoSleeping from "../../../assets/character/fallback/sleeping.png";
import bocetoWaiting from "../../../assets/character/fallback/idle.png";
import bocetoPaused from "../../../assets/character/fallback/paused.png";
import bocetoDisabled from "../../../assets/character/fallback/disabled.png";

type Pack = "gato" | "boceto";
const PACKS: { id: Pack; name: string }[] = [
  { id: "gato", name: "Gato" },
  { id: "boceto", name: "Boceto" },
];

// Los estados de la hoja, en el orden en que se viven.
const SHEET: AppState[] = ["idle", "warning", "serious_warning", "blocked_1", "sleeping", "waiting", "paused", "disabled"];

const BOCETO: Partial<Record<AppState, string>> = {
  idle: bocetoAwaken,
  warning: bocetoWarning,
  serious_warning: bocetoSerious,
  blocked_1: bocetoBlocked,
  sleeping: bocetoSleeping,
  waiting: bocetoWaiting,
  paused: bocetoPaused,
  disabled: bocetoDisabled,
};

const WHEN: Partial<Record<AppState, string>> = {
  idle: "Mientras corre el tiempo de trabajo. Es la que más vas a ver.",
  warning: "El minuto de aviso antes del primer bloqueo.",
  serious_warning: "El último minuto de aviso, tras los 5 minutos extra.",
  blocked_1: "El primer bloqueo del teclado.",
  sleeping: "Durante el descanso.",
  waiting: "Al terminar el descanso, mientras espera a que vuelvas.",
  paused: "Cuando pausas el tiempo.",
  disabled: "Cuando has desactivado Breaksy.",
};

export function Personalize() {
  const [pack, setPack] = useState<Pack>("gato");
  const [state, setState] = useState<AppState>("idle");

  const shownImage = (s: AppState) => (pack === "boceto" ? BOCETO[s] ?? null : null);

  return (
    <div className="model">
      <div className="packs">
        <div className="packs-text">
          <h3>Viene con dos paquetes</h3>
          <p>
            Gato y Boceto, cada uno con sus imágenes. Pero nada es fijo: puedes cambiar
            cualquier imagen y cualquier sonido por los tuyos.
          </p>
        </div>
        <div className="pack-list" role="group" aria-label="Paquete de ejemplo">
          {PACKS.map((p) => (
            <button key={p.id} type="button" className="pack" aria-pressed={pack === p.id} onClick={() => setPack(p.id)}>
              <span className="pack-name">{p.name}</span>
            </button>
          ))}
        </div>
      </div>

      <div className="sheet">
        <div className="sheet-main">
          <p className="sheet-cap">Hoja de modelo</p>
          <div className="sheet-grid" role="group" aria-label="Estados del personaje">
            {SHEET.map((s, i) => (
              <button key={s} type="button" className="tile" aria-pressed={state === s} onClick={() => setState(s)}>
                <span className="tile-no num" aria-hidden="true">{String(i + 1).padStart(2, "0")}</span>
                <Character className="tile-sp" state={s} image={shownImage(s)} decorative />
                {STATE_LABEL[s]}
              </button>
            ))}
          </div>
        </div>

        <aside className="sheet-side" aria-live="polite">
          <div className="sheet-big">
            <Character state={state} image={shownImage(state)} imageName="Boceto" />
          </div>
          <h3>{STATE_LABEL[state]}</h3>
          <p>{WHEN[state]}</p>
          <p className="sheet-hint">Si dejas un estado vacío, Breaksy usa su imagen original.</p>
        </aside>
      </div>
    </div>
  );
}
