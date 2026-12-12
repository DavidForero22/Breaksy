// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Sonidos sintetizados con WebAudio: ningún archivo, nada que descargar.
// Sirven para que se oiga la idea de «un sonido por momento».

export type Voice = "gato" | "boceto" | "imagen";

export type SoundId = "aviso" | "q40" | "q20" | "bloqueo" | "bloqueo1" | "bloqueo5" | "despertar" | "pausa" | "desactivar" | "alarma";

interface Sound { label: string; notes: number[]; step: number }

/** Los momentos de la aplicación que pueden llevar sonido (ver la guía de personalización). */
export const SOUNDS: Record<SoundId, Sound> = {
  aviso: { label: "Inicio del aviso", notes: [660, 880], step: 0.17 },
  q40: { label: "Quedan 40 s", notes: [880, 880], step: 0.17 },
  q20: { label: "Quedan 20 s", notes: [880, 880, 880], step: 0.13 },
  bloqueo: { label: "Al bloquearse", notes: [520, 390, 260], step: 0.17 },
  bloqueo1: { label: "Tras 1 minuto", notes: [390, 330, 260], step: 0.17 },
  bloqueo5: { label: "Tras 5 minutos", notes: [330, 260, 196], step: 0.17 },
  despertar: { label: "Tras el descanso", notes: [440, 554, 660, 880], step: 0.17 },
  pausa: { label: "Al pausar", notes: [440, 330], step: 0.17 },
  desactivar: { label: "Al desactivar", notes: [330, 220], step: 0.17 },
  alarma: { label: "Alarma de fin de descanso", notes: [880, 660, 880, 660], step: 0.17 },
};

const TIMBRE: Record<Voice, OscillatorType> = { gato: "triangle", boceto: "square", imagen: "sine" };

let ctx: AudioContext | null = null;

/** Toca el sonido (más agudo con `pitch` > 1) y devuelve cuánto dura, en milisegundos. */
export function playSound(voice: Voice, id: SoundId, pitch = 1): number {
  const { notes, step } = SOUNDS[id];
  try {
    ctx ??= new AudioContext();
    if (ctx.state === "suspended") void ctx.resume();
    const t0 = ctx.currentTime + 0.02;
    notes.forEach((n, i) => {
      const f = n * pitch;
      const o = ctx!.createOscillator(), g = ctx!.createGain(), t = t0 + i * step;
      o.type = TIMBRE[voice];
      o.frequency.setValueAtTime(f, t);
      if (voice === "gato") o.frequency.exponentialRampToValueAtTime(f * 1.25, t + step * 0.9);
      g.gain.setValueAtTime(0, t);
      g.gain.linearRampToValueAtTime(voice === "boceto" ? 0.03 : 0.08, t + 0.015);
      g.gain.exponentialRampToValueAtTime(0.0001, t + step * 0.95);
      o.connect(g).connect(ctx!.destination);
      o.start(t);
      o.stop(t + step);
    });
  } catch {
    /* sin audio: no pasa nada */
  }
  return notes.length * step * 1000;
}
