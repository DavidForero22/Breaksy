// Personajes de la web B y del paquete «Gato».
// Fuente única: la web los pinta en línea y scripts/build-cat-pack.ts genera
// con este mismo código la hoja de sprites y los PNG para la aplicación.
// Solo colores literales (sin variables CSS) para que el rasterizado sea fiel.
// Nunca se usan los sprites de serie de la aplicación.

export const STATES = [
  "idle",
  "awaken",
  "paused",
  "warning",
  "serious_warning",
  "blocked_1",
  "blocked_2",
  "sleeping",
  "waiting",
  "disabled",
] as const;

export type AppState = (typeof STATES)[number];
export type CharSet = "gato" | "planta" | "garabato";

/** Nombre de cada estado tal y como lo ve quien usa la aplicación. */
export const STATE_LABEL: Record<AppState, string> = {
  idle: "Trabajando",
  awaken: "Despierta",
  paused: "En pausa",
  warning: "Aviso",
  serious_warning: "Aviso serio",
  blocked_1: "Bloqueo",
  blocked_2: "Bloqueo largo",
  sleeping: "Descansando",
  waiting: "Esperando tu clic",
  disabled: "Desactivado",
};

interface Palette { ink: string; fill: string; blush: string; accent: string; drop: string }

// Trazo oscuro sobre papel cálido: se lee sobre cualquier fondo de escritorio.
const PAPER: Palette = { ink: "#1C1B19", fill: "#FFFDF8", blush: "#E07A63", accent: "#E8913A", drop: "#7FB8DE" };
const GRAY: Palette = { ink: "#6E7379", fill: "#DADDE0", blush: "#B9BEC3", accent: "#9EA4AA", drop: "#B9BEC3" };

const palette = (s: AppState) => (s === "disabled" ? GRAY : PAPER);
const earsBack = (s: AppState) => s === "serious_warning" || s === "blocked_1" || s === "blocked_2";

/* ── Cara ──────────────────────────────────────────────────────────────
   Coordenadas de cara: ojos en (48,70) y (72,70). Cada personaje la coloca
   con un transform. Los extras (gotas, zetas, pausa) quedan a la derecha. */
function face(s: AppState, p: Palette, cat: boolean): string {
  const dot = (cx: number, cy: number, r: number, fill = p.ink) =>
    `<circle cx="${cx}" cy="${cy}" r="${r}" fill="${fill}" stroke="none"/>`;
  const eyes = (r = 3.6) => dot(48, 70, r) + dot(72, 70, r);
  const cheeks = (o: number) =>
    `<g fill="${p.blush}" stroke="none" opacity="${o}"><ellipse cx="39" cy="80" rx="5.5" ry="3.2"/><ellipse cx="81" cy="80" rx="5.5" ry="3.2"/></g>`;
  const nose = cat ? `<path d="M57 76.5h6l-3 3z" fill="${p.ink}" stroke-width="1.4"/>` : "";
  const drop = (x: number, y: number) =>
    `<path d="M${x} ${y}q5 7 0 10.5q-5-3.5 0-10.5z" fill="${p.drop}" stroke-width="1.6"/>`;

  switch (s) {
    case "idle":
      return eyes() + cheeks(0.35) + nose +
        (cat ? `<path d="M53 81.5q3.5 4 7 0q3.5 4 7 0"/>` : `<path d="M53 83q7 6 14 0"/>`);
    case "awaken":
      return `<path d="M43 72q5-7 10 0M67 72q5-7 10 0"/>` + cheeks(0.6) + nose +
        `<path d="M52 82q8 11 16 0z" fill="${p.blush}"/>` +
        `<path d="M21 44l-7-4M19 56h-8M99 44l7-4M101 56h8" stroke="${p.accent}" stroke-width="2.4"/>`;
    case "paused":
      return `<path d="M43 70a5 5 0 0 0 10 0zM67 70a5 5 0 0 0 10 0z" fill="${p.ink}"/><path d="M42 70h12M66 70h12"/>` +
        cheeks(0.3) + nose + `<path d="M55 85q5 2.5 10 0"/>` +
        `<path d="M101 22v14M109 22v14" stroke="${p.accent}" stroke-width="4.2"/>`;
    case "warning":
      return `<path d="M41 60l12-4M79 60l-12-4"/>` + eyes(4.2) + cheeks(0.35) + nose +
        `<circle cx="60" cy="88" r="3.4"/>` + drop(98, 44);
    case "serious_warning":
      return `<path d="M40 62l14-7M80 62l-14-7" stroke-width="3"/>` + eyes(4.2) + cheeks(0.45) + nose +
        `<path d="M51 91q9-8 18 0"/>` + drop(98, 42) + drop(22, 48);
    case "blocked_1":
      return `<path d="M41 57l13 6M79 57l-13 6" stroke-width="3.4"/>` + eyes() + cheeks(0.6) + nose +
        `<path d="M51 89h18"/>`;
    case "blocked_2":
      return `<path d="M39 55l15 8M81 55l-15 8" stroke-width="4"/><path d="M43 70.5h10M67 70.5h10" stroke-width="4.2"/>` +
        cheeks(0.9) + nose + `<path d="M49 90l4-4 4 4 4-4 4 4 4-4 4 4"/>` +
        `<path d="M98 25q5 1 5-4M109 21q-1 5 4 5M113 31q-5-1-5 4M102 35q1-5-4-5" stroke="${p.blush}" stroke-width="2.8"/>`;
    case "sleeping":
      return `<path d="M43 70q5 4 10 0M67 70q5 4 10 0"/>` + cheeks(0.3) + nose + `<path d="M55 87q5 3 10 0"/>` +
        `<path d="M98 26h10l-10 11h10M113 10h6l-6 7h6" stroke-width="2.2"/>`;
    case "waiting":
      return `<path d="M42 58q6-4 12 0M66 58q6-4 12 0" stroke-width="2"/>` + eyes(4.6) +
        dot(49.6, 68.4, 1.4, p.fill) + dot(73.6, 68.4, 1.4, p.fill) + cheeks(0.45) + nose +
        `<path d="M53 84q7 5 14 0"/>` +
        dot(101, 30, 2.4, p.accent) + dot(109, 30, 2.4, p.accent) + dot(117, 30, 2.4, p.accent);
    case "disabled":
      return `<path d="M44 70h8M68 70h8"/>` + nose + `<path d="M55 86h10"/>`;
  }
}

/* ── Personajes (viewBox 140×180, vertical como pide la aplicación) ── */

function gato(s: AppState, p: Palette): string {
  const back = earsBack(s);
  const tailW = s === "blocked_2" ? 15 : 11;
  const head = back
    ? "M30 62 22 38 52 44q8-2 16 0L98 38l-8 24q2 42-30 44-32-2-30-44z"
    : "M30 62 34 26 53 43q7-2 14 0L86 26l4 36q2 42-30 44-32-2-30-44z";
  const inner = back ? "M27 43l6 11 9-7zM93 43l-6 11-9-7z" : "M36 35l1.5 13 8.5-6zM84 35l-1.5 13-8.5-6z";
  const tail = "M100 166C128 164 133 134 118 122";
  return (
    // cola: tubo con contorno (trazo grueso de tinta + trazo de papel encima)
    `<path d="${tail}" stroke-width="${tailW}"/><path d="${tail}" stroke="${p.fill}" stroke-width="${tailW - 5.2}"/>` +
    `<path d="M50 84C38 106 30 140 34 164q2 8 12 8h48q10 0 12-8c4-24-4-58-16-80z" fill="${p.fill}"/>` +
    `<path d="M62 106l4 5 4-5 4 5 4-5" stroke-width="1.6"/>` +
    `<path d="M50 172q0-13 9.5-13t9.5 13M71 172q0-13 9.5-13t9.5 13" fill="${p.fill}"/>` +
    `<g transform="translate(10 -10)">` +
    `<path d="${head}" fill="${p.fill}"/>` +
    `<path d="${inner}" fill="${p.blush}" stroke="none" opacity=".5"/>` +
    `<path d="M22 77l15 2M22 85l15-1M98 77l-15 2M98 85l-15-1" stroke-width="1.6"/>` +
    face(s, p, true) +
    `</g>`
  );
}

function planta(s: AppState, p: Palette): string {
  const DROOP: Partial<Record<AppState, number>> = { blocked_1: 38, blocked_2: 46, serious_warning: 28, warning: 16, sleeping: 26, disabled: 30 };
  const droop = DROOP[s] ?? 0;
  return (
    `<g transform="rotate(${-droop * 0.3} 70 112)"><path d="M70 112V48"/>` +
    `<g transform="rotate(${droop} 70 74)"><path d="M70 76c-18-4-30-18-28-30 16 0 28 14 28 30zM70 62c16-7 28-21 23-35-16 2-25 19-23 35z" fill="#CFE3C4"/></g></g>` +
    `<path d="M44 122h52l-8 50H52z" fill="${p.fill}"/><path d="M38 112h64v10H38z" fill="${p.fill}"/>` +
    `<g transform="translate(32.8 97.4) scale(.62)">${face(s, p, false)}</g>`
  );
}

function garabato(s: AppState, p: Palette): string {
  return (
    `<path d="M56 140v12h-7M84 140v12h7"/>` +
    `<path d="M70 56c25-3 40 14 39 38 0 30-17 46-41 45-26 0-38-16-37-41 1-25 14-39 39-42z" fill="${p.fill}"/>` +
    `<path d="M68 56c-2-9 5-16 12-13"/>` +
    `<g transform="translate(10 24)">${face(s, p, false)}</g>`
  );
}

const DRAW: Record<CharSet, (s: AppState, p: Palette) => string> = { gato, planta, garabato };

const ROOT = `fill="none" stroke-width="2.6" stroke-linecap="round" stroke-linejoin="round"`;

/** Dibujo del estado sin la etiqueta <svg> (para <symbol> o <g>). */
export function characterInner(set: CharSet, s: AppState): string {
  const p = palette(s);
  return `<g stroke="${p.ink}" ${ROOT}>${DRAW[set](s, p)}</g>`;
}

/** SVG completo de un estado. */
export function characterSVG(set: CharSet, s: AppState, opts: { label?: string; size?: [number, number] } = {}): string {
  const [w, h] = opts.size ?? [140, 180];
  const a11y = opts.label ? `role="img" aria-label="${opts.label}"` : `aria-hidden="true"`;
  return `<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 140 180" width="${w}" height="${h}" ${a11y}>${characterInner(set, s)}</svg>`;
}

/** Hoja de sprites: un <symbol> por estado y una rejilla 5×2 visible con nombres. */
export function spriteSheet(set: CharSet): string {
  const cw = 140, ch = 180, label = 26, pad = 10;
  const symbols = STATES.map((s) => `<symbol id="${set}-${s}" viewBox="0 0 140 180">${characterInner(set, s)}</symbol>`).join("\n    ");
  const cells = STATES.map((s, i) => {
    const x = pad + (i % 5) * (cw + pad), y = pad + Math.floor(i / 5) * (ch + label + pad);
    return `<g id="cell-${s}"><use href="#${set}-${s}" xlink:href="#${set}-${s}" x="${x}" y="${y}" width="${cw}" height="${ch}"/>` +
      `<text x="${x + cw / 2}" y="${y + ch + 18}" text-anchor="middle">${s}</text></g>`;
  }).join("\n  ");
  const W = pad + 5 * (cw + pad), H = pad + 2 * (ch + label + pad);
  return `<svg xmlns="http://www.w3.org/2000/svg" xmlns:xlink="http://www.w3.org/1999/xlink" viewBox="0 0 ${W} ${H}" width="${W}" height="${H}">
  <title>Breaksy · paquete «${set}» · 10 estados</title>
  <style>text{font:13px system-ui,sans-serif;fill:#6E7379}</style>
  <defs>
    ${symbols}
  </defs>
  ${cells}
</svg>
`;
}
