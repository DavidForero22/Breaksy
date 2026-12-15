// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useParams } from "react-router-dom";
// La hoja se importa aquí para que el esqueleto ya tenga la maqueta antes de
// que llegue el archivo de la documentación.
import "../styles/docs.css";

// Barras grises con la forma de la página: cada número es un ancho en %.
const bars = (widths: number[], kind = "") =>
  widths.map((w, i) => <span key={i} className={`sk ${kind}`} style={{ width: `${w}%` }} />);

export function DocsSkeleton() {
  const { lang } = useParams();
  return (
    <div className="docs is-loading" aria-busy="true">
      <p className="visually-hidden" role="status">
        {lang === "en" ? "Loading documentation…" : "Cargando la documentación…"}
      </p>

      <div className="docs-bar" aria-hidden="true">
        <span className="sk sk-pill" /><span className="sk sk-pill" />
      </div>

      <div className="docs-side" aria-hidden="true">
        <span className="sk sk-search" />
        {bars([45], "sk-group")}
        {bars([60, 80, 75])}
        {bars([40], "sk-group")}
        {bars([70, 55, 72])}
      </div>

      <div className="docs-article" aria-hidden="true">
        {bars([28], "sk-crumb")}
        {bars([55], "sk-title")}
        {bars([96, 88, 62])}
        {bars([40], "sk-heading")}
        {bars([94, 99, 90, 48])}
        {bars([34], "sk-heading")}
        {bars([92, 97, 70])}
      </div>

      <div className="docs-toc" aria-hidden="true">
        {bars([60], "sk-group")}
        {bars([75, 60, 85, 70, 90, 55, 65, 80])}
      </div>
    </div>
  );
}
