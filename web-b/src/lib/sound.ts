// Sonidos sintetizados con WebAudio: ningún archivo, nada que descargar.
// Sirven para que se oiga la idea de «un sonido por momento».

export type Moment = "aviso" | "q20" | "bloqueo" | "despertar";
export type Voice = "gato" | "planta" | "garabato" | "imagen";

export const MOMENTS: [Moment, string][] = [
  ["aviso", "Al avisar"],
  ["q20", "Quedan 20 s"],
  ["bloqueo", "Al bloquear"],
  ["despertar", "Tras el descanso"],
];

const TIMBRE: Record<Voice, OscillatorType> = { gato: "triangle", planta: "sine", garabato: "square", imagen: "sine" };
const NOTES: Record<Moment, number[]> = {
  aviso: [660, 880],
  q20: [880, 880, 880],
  bloqueo: [520, 390, 260],
  despertar: [440, 554, 660, 880],
};

let ctx: AudioContext | null = null;

/** Toca el sonido y devuelve cuánto dura, en milisegundos. */
export function playMoment(voice: Voice, m: Moment): number {
  const step = m === "q20" ? 0.13 : 0.17;
  try {
    ctx ??= new AudioContext();
    if (ctx.state === "suspended") void ctx.resume();
    const t0 = ctx.currentTime + 0.02;
    NOTES[m].forEach((f, i) => {
      const o = ctx!.createOscillator(), g = ctx!.createGain(), t = t0 + i * step;
      o.type = TIMBRE[voice];
      o.frequency.setValueAtTime(f * (voice === "planta" ? 0.5 : 1), t);
      if (voice === "gato") o.frequency.exponentialRampToValueAtTime(f * 1.25, t + step * 0.9);
      g.gain.setValueAtTime(0, t);
      g.gain.linearRampToValueAtTime(voice === "garabato" ? 0.03 : 0.08, t + 0.015);
      g.gain.exponentialRampToValueAtTime(0.0001, t + step * 0.95);
      o.connect(g).connect(ctx!.destination);
      o.start(t);
      o.stop(t + step);
    });
  } catch {
    /* sin audio: no pasa nada */
  }
  return NOTES[m].length * step * 1000;
}
