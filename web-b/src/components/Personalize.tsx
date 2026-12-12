// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useState } from "react";
import { Character } from "./Character";
import { STATE_LABEL, type AppState } from "../lib/characters";
import { playSound, SOUNDS, type SoundId } from "../lib/sound";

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

// Los momentos que aceptan un sonido propio, agrupados (ver la guía de personalización).
const SOUND_GROUPS: { name: string; ids: SoundId[]; when: Partial<Record<SoundId, string>> }[] = [
  {
    name: "Avisos",
    ids: ["aviso", "q40", "q20"],
    when: { aviso: "Al empezar el aviso.", q40: "Cuando faltan 40 segundos para el bloqueo.", q20: "Cuando faltan 20 segundos para el bloqueo." },
  },
  {
    name: "Bloqueos",
    ids: ["bloqueo", "bloqueo1", "bloqueo5"],
    when: { bloqueo: "Al empezar el bloqueo.", bloqueo1: "Si llevas 1 minuto bloqueado sin descansar.", bloqueo5: "Si llevas 5 minutos bloqueado sin descansar." },
  },
  {
    name: "Y además",
    ids: ["despertar", "pausa"],
    when: { despertar: "Al empezar un nuevo ciclo después de descansar.", pausa: "Al pausar el tiempo." },
  },
];

export function Personalize() {
  const [pack, setPack] = useState<Pack>("gato");
  const [state, setState] = useState<AppState>("idle");
  const [playing, setPlaying] = useState<SoundId | null>(null);

  const shownImage = (s: AppState) => (pack === "boceto" ? BOCETO[s] ?? null : null);

  const play = (id: SoundId) => {
    setPlaying(id);
    const ms = playSound(pack, id);
    window.setTimeout(() => setPlaying((p) => (p === id ? null : p)), ms + 60);
  };

  return (
    <div className="model">
      <div className="packs">
        <div className="packs-text">
          <h3>Viene con dos paquetes</h3>
          <p>
            Gato y Boceto, cada uno con sus imágenes y sus sonidos. Pero nada es fijo: puedes cambiar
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

        <div className="sheet-sounds">
          <h3>Un sonido por momento</h3>
          <p>Cada momento acepta un MP3 o WAV tuyo; si no tiene archivo, se queda en silencio. Aquí suenan versiones de muestra.</p>
          <div className="sound-groups">
            {SOUND_GROUPS.map((g) => (
              <div key={g.name} className="sound-group">
                <p className="sheet-cap">{g.name}</p>
                <div className="sound-list">
                  {g.ids.map((id) => (
                    <button
                      key={id}
                      type="button"
                      className="snd"
                      title={g.when[id]}
                      data-playing={playing === id || undefined}
                      onClick={() => play(id)}
                    >
                      <svg className="snd-play" viewBox="0 0 16 16" aria-hidden="true"><path d="M4 2.5v11l9-5.5z" fill="currentColor" /></svg>
                      <span className="snd-eq" aria-hidden="true"><i /><i /><i /></span>
                      {SOUNDS[id].label}
                    </button>
                  ))}
                </div>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  );
}
