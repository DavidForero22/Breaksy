// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import type { ReactNode } from "react";
import { useT } from "../lib/i18n";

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
  const { t } = useT();
  if (children) return <div className="editor-slot is-filled">{children}</div>;
  return (
    <div className="editor-slot" role="img" aria-label={t("Espacio reservado para el editor de la aplicación", "Placeholder for the app's editor")}>
      <p className="editor-slot-note">{t("Aquí irá el editor de la aplicación", "The app's editor will go here")}</p>
      <p className="editor-slot-sub">{t("Una captura o un vídeo de cómo se cambian las imágenes y los sonidos.", "A screenshot or video of how images and sounds are changed.")}</p>
    </div>
  );
}
