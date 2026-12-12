// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Marco de una ventana abierta, visto desde dentro de la habitación:
// el cerco con su junquillo, las dos hojas abiertas hacia fuera en
// perspectiva (con su cruceta y el reflejo del cielo) y el alféizar.

function Sash({ side }: { side: "l" | "r" }) {
  // Dibujada para la izquierda; la derecha es su espejo.
  return (
    <svg className={`sash sash-${side}`} viewBox="0 0 100 1000" preserveAspectRatio="none" aria-hidden="true">
      <g transform={side === "r" ? "matrix(-1 0 0 1 100 0)" : undefined}>
        <path className="sash-wood" d="M0 0 100 90V910L0 1000Z" />
        <path className="sash-glass" d="M20 54 84 108V892L20 946Z" />
        <path className="sash-glint" d="M28 140 56 160 46 470 28 468Z" />
        <path className="sash-bar" d="M52 81V919M20 500H84" />
      </g>
    </svg>
  );
}

export function WindowFrame() {
  return (
    <div className="win" aria-hidden="true">
      <div className="win-casing" />
      <Sash side="l" />
      <Sash side="r" />
      <div className="win-sill" />
    </div>
  );
}
