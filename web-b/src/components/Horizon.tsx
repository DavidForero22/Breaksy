// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useId, type Ref } from "react";

// El horizonte: cielo (el único degradado, y representa algo), la línea ámbar
// y tres sierras que se alejan. Generado, no dibujado a mano, para que sea
// igual en todas partes.

const W = 400;

function ridge(y: number, amp: number, seed: number, H: number): string {
  let d = `M0 ${H} L0 ${y}`;
  for (let x = 0; x <= W; x += 20) {
    const dy = amp * (Math.sin(x / 37 + seed) * 0.6 + Math.sin(x / 13 + seed * 2) * 0.25);
    d += ` L${x} ${(y - dy).toFixed(1)}`;
  }
  return `${d} L${W} ${H} Z`;
}

interface Props {
  /** Alto del lienzo en unidades del viewBox (ancho 400). */
  height?: number;
  /** Altura de la línea del horizonte. */
  base?: number;
  className?: string;
  lineRef?: Ref<SVGLineElement>;
  /** Dibuja la línea una vez al cargar. */
  drawIn?: boolean;
  /** "slice" recorta y conserva proporciones; "stretch" llena el marco (la línea no se deforma). */
  fit?: "slice" | "stretch";
}

export function Horizon({ height = 225, base = 130, className, lineRef, drawIn, fit = "slice" }: Props) {
  const id = useId().replace(/:/g, "");
  return (
    <svg
      className={`horizon ${className ?? ""}`}
      viewBox={`0 0 ${W} ${height}`}
      preserveAspectRatio={fit === "slice" ? "xMidYMid slice" : "none"}
      aria-hidden="true"
      focusable="false"
    >
      <defs>
        <linearGradient id={`sky${id}`} x1="0" y1="0" x2="0" y2="1">
          <stop offset="0" stopColor="var(--bg)" />
          <stop offset="1" stopColor="var(--sky-low)" />
        </linearGradient>
      </defs>
      <rect width={W} height={base + 2} fill={`url(#sky${id})`} />
      <line
        ref={lineRef}
        className={`hz-line${drawIn ? " draw-in" : ""}`}
        x1="0" y1={base} x2={W} y2={base}
        pathLength={1}
        vectorEffect="non-scaling-stroke"
      />
      <path d={ridge(base + 6, 8, 1, height)} fill="var(--far3)" />
      <path d={ridge(base + 26, 12, 3, height)} fill="var(--far2)" />
      <path d={ridge(base + 52, 16, 5, height)} fill="var(--far1)" />
    </svg>
  );
}

/** La línea sola, como separador o barra de progreso. */
export function HorizonRule({ className }: { className?: string }) {
  return (
    <svg className={`hz-rule ${className ?? ""}`} viewBox="0 0 100 2" preserveAspectRatio="none" aria-hidden="true" focusable="false">
      <line x1="0" y1="1" x2="100" y2="1" className="hz-line" vectorEffect="non-scaling-stroke" />
    </svg>
  );
}
