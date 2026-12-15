// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useState } from "react";
import { Character } from "./Character";
import { stateLabel, type AppState } from "../lib/characters";
import { useT } from "../lib/i18n";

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
const PACKS: { id: Pack; name: { es: string; en: string } }[] = [
  { id: "gato", name: { es: "Gato", en: "Cat" } },
  { id: "boceto", name: { es: "Boceto", en: "Sketch" } },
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

const WHEN: Record<AppState, { es: string; en: string }> = {
  idle: { es: "Inicio de la aplicación, espera tu clic para iniciar el flujo.", en: "The app has just started and waits for your click to begin the cycle." },
  awaken: { es: "Mientras corre el tiempo de trabajo.", en: "While the work timer is running." },
  warning: { es: "El minuto de aviso antes del primer bloqueo.", en: "The warning minute before the first lock." },
  serious_warning: { es: "El último minuto de aviso, tras los 5 minutos extra.", en: "The last warning minute, after the 5 extra minutes." },
  blocked_1: { es: "El primer bloqueo: puedes descansar o pedir 5 minutos más.", en: "The first lock: you can rest or ask for 5 more minutes." },
  blocked_2: { es: "El bloqueo definitivo, tras los 5 minutos extra: solo queda descansar.", en: "The final lock, after the 5 extra minutes: all that is left is to rest." },
  sleeping: { es: "Durante el descanso.", en: "During the break." },
  waiting: { es: "Al terminar el descanso, mientras espera a que vuelvas.", en: "When the break ends, while it waits for you to come back." },
  paused: { es: "Cuando pausas el tiempo.", en: "When you pause the timer." },
  disabled: { es: "Cuando has desactivado Breaksy.", en: "When you have turned Breaksy off." },
};

export function Personalize() {
  const { lang, t } = useT();
  const [pack, setPack] = useState<Pack>("gato");
  const [state, setState] = useState<AppState>("awaken");

  const shownImage = (s: AppState) => (pack === "boceto" ? BOCETO[s] : null);

  return (
    <div className="model">
      <div className="packs">
        <div className="packs-text">
          <h3>{t("Paquetes de serie", "Built-in packs")}</h3>
          <p>
            {t("El programa viene con dos paquetes de personajes ya instalados: el boceto que usaba para el desarrollo inicial y un lindo gatito.", "The app comes with two character packs already installed: the sketch I used during early development and a cute little cat.")}
          </p>
        </div>
        <div className="pack-list" role="group" aria-label={t("Paquete de ejemplo", "Sample pack")}>
          {PACKS.map((p) => (
            <button key={p.id} type="button" className="pack" aria-pressed={pack === p.id} onClick={() => setPack(p.id)}>
              <span className="pack-name">{p.name[lang]}</span>
            </button>
          ))}
        </div>
      </div>

      <div className="sheet">
        <div className="sheet-main">
          <p className="sheet-cap">{t("Hoja de modelo", "Model sheet")}</p>
          <div className="sheet-grid" role="group" aria-label={t("Estados del personaje", "Character states")}>
            {SHEET.map((s, i) => (
              <button key={s} type="button" className="tile" aria-pressed={state === s} onClick={() => setState(s)}>
                <span className="tile-no num" aria-hidden="true">{String(i + 1).padStart(2, "0")}</span>
                <Character className="tile-sp" state={s} image={shownImage(s)} decorative />
                {stateLabel(s, lang)}
              </button>
            ))}
          </div>
        </div>

        <aside className="sheet-side" aria-live="polite">
          <div className="sheet-big">
            <Character state={state} image={shownImage(state)} imageName={t("Boceto", "Sketch")} />
          </div>
          <h3>{stateLabel(state, lang)}</h3>
          <p>{WHEN[state][lang]}</p>
        </aside>
      </div>
    </div>
  );
}
