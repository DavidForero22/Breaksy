// Imágenes del personaje: se leen de assets/character/fallback (las mismas que usa la app).
const files = import.meta.glob("../../../assets/character/fallback/*.png", {
  eager: true,
  query: "?url",
  import: "default",
}) as Record<string, string>;

export type CharacterState =
  | "idle" | "waiting" | "warning" | "serious_warning" | "blocked_1" | "blocked_2"
  | "sleeping" | "awaken" | "paused" | "disabled";

export function characterSrc(state: CharacterState): string {
  const key = Object.keys(files).find((k) => k.endsWith(`/${state}.png`));
  if (!key) throw new Error(`Falta la imagen del personaje: ${state}`);
  return files[key];
}
