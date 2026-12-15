// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useState } from "react";
import { Character } from "./Character";
import { STATE_LABEL, type AppState } from "../lib/characters";

// Los primeros dibujos de la aplicación, antes del gato. Se leen del repositorio.
import bocetoIdle from "../../../assets/character/fallback/idle.png";
import bocetoAwaken from "../../../assets/character/fallback/awaken.png";
import bocetoWarning from "../../../assets/character/fallback/warning.png";
import bocetoSerious from "../../../assets/character/fallback/serious_warning.png";
import bocetoBlocked1 from "../../../assets/character/fallback/blocked_1.png";
import bocetoBlocked2 from "../../../assets/character/fallback/blocked_2.png";
import bocetoSleeping from "../../../assets/character/fallback/sleeping.png";
import bocetoWaiting from "../../../assets/character/fallback/waiting.png";
import bocetoPaused from "../../../assets/character/fallback/paused.png";
import bocetoDisabled from "../../../assets/character/fallback/disabled.png";

type Pack = "gato" | "boceto";
const PACKS: { id: Pack; name: string }[] = [
  { id: "gato", name: "Gato" },
  { id: "boceto", name: "Boceto" },
];

// Los 10 estados de la aplicación, en el orden en que se viven.
const SHEET: AppState[] = ["idle", "awaken", "warning", "serious_warning", "blocked_1", "blocked_2", "sleeping", "waiting", "paused", "disabled"];

// Cada estado con su propio dibujo del boceto (assets/character/fallback/<estado>.png).
const BOCETO: Record<AppState, string> = {
  idle: bocetoIdle,
  awaken: bocetoAwaken,
  warning: bocetoWarning,
  serious_warning: bocetoSerious,
  blocked_1: bocetoBlocked1,
  blocked_2: bocetoBlocked2,
  sleeping: bocetoSleeping,
  waiting: bocetoWaiting,
  paused: bocetoPaused,
  disabled: bocetoDisabled,
};

const WHEN: Record<AppState, string> = {
  idle: "Inicio de la aplicación, espera tu clic para iniciar el flujo.",
  awaken: "Mientras corre el tiempo de trabajo.",
  warning: "El minuto de aviso antes del primer bloqueo.",
  serious_warning: "El último minuto de aviso, tras los 5 minutos extra.",
  blocked_1: "El primer bloqueo: puedes descansar o pedir 5 minutos más.",
  blocked_2: "El bloqueo definitivo, tras los 5 minutos extra: solo queda descansar.",
  sleeping: "Durante el descanso.",
  waiting: "Al terminar el descanso, mientras espera a que vuelvas.",
  paused: "Cuando pausas el tiempo.",
  disabled: "Cuando has desactivado Breaksy.",
};

export function Personalize() {
  const [pack, setPack] = useState<Pack>("gato");
  const [state, setState] = useState<AppState>("awaken");

  const shownImage = (s: AppState) => (pack === "boceto" ? BOCETO[s] : null);

  return (
    <div className="model">
      <div className="packs">
        <div className="packs-text">
          <h3>Paquetes de serie</h3>
          <p>
            El programa viene con dos paquetes de personajes ya instalados: el boceto que usaba para el desarrollo inicial y un lindo gatito.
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
        </aside>
      </div>
    </div>
  );
}
