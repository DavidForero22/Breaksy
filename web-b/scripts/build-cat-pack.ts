// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Genera el paquete «Gato» para la aplicación a partir de src/lib/characters.ts.
//   bun run build:cat   (o: node scripts/build-cat-pack.ts)
// Salida en ../assets/packs/gato/:
//   gato-sprites.svg              hoja con los 10 estados (<symbol id="gato-<estado>">)
//   svg/gato_<estado>.svg         cada estado por separado, editable
//   character/<estado>/gato_<estado>.png   280×360 con transparencia (necesita ImageMagick)
import { execFileSync } from "node:child_process";
import { mkdirSync, writeFileSync } from "node:fs";
import { dirname, join } from "node:path";
import { fileURLToPath } from "node:url";
import { STATES, characterSVG, spriteSheet } from "../src/lib/characters.ts";

const out = join(dirname(fileURLToPath(import.meta.url)), "..", "..", "assets", "packs", "gato");
mkdirSync(join(out, "svg"), { recursive: true });
writeFileSync(join(out, "gato-sprites.svg"), spriteSheet("gato"));

let magick = true;
for (const s of STATES) {
  const svgPath = join(out, "svg", `gato_${s}.svg`);
  writeFileSync(svgPath, characterSVG("gato", s, { label: `Gato, ${s}` }) + "\n");
  if (!magick) continue;
  const dir = join(out, "character", s);
  mkdirSync(dir, { recursive: true });
  try {
    execFileSync("magick", ["-background", "none", "-density", "192", svgPath, "-resize", "280x360!", `PNG32:${join(dir, `gato_${s}.png`)}`]);
  } catch {
    magick = false;
    console.warn("ImageMagick no está disponible: solo se generan los SVG.");
  }
}
console.log(`Paquete «Gato» generado en ${out}`);
