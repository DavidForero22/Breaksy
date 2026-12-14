// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import type { ReactNode } from "react";

// Marco para el editor de personalización de la aplicación.
//
// Sin hijos muestra un marco vacío con un aviso. Para rellenarlo, pasa el contenido
// (una captura, un vídeo o una maqueta) como hijo:
//
//   <EditorShowcase>
//     <img src={editor} alt="El editor de personalización de Breaksy" />
//   </EditorShowcase>
//
// Con contenido, el marco toma su proporción y no lo amplía más allá de su tamaño
// (ver `.editor-slot.is-filled` en site.css).

export function EditorShowcase({ children }: { children?: ReactNode }) {
  if (children) return <div className="editor-slot is-filled">{children}</div>;
  return (
    <div className="editor-slot" role="img" aria-label="Espacio reservado para el editor de la aplicación">
      <p className="editor-slot-note">Aquí irá el editor de la aplicación</p>
      <p className="editor-slot-sub">Una captura o un vídeo de cómo se cambian las imágenes y los sonidos.</p>
    </div>
  );
}
