// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Icon } from "./Icon";
import { links } from "../lib/links";
import { formatDate, latestVersion } from "../lib/versions";

export function Download({ compact }: { compact?: boolean }) {
  const v = latestVersion();
  return (
    <div className={`download${compact ? " is-compact" : ""}`}>
      <div className="download-actions">
        <a className="btn btn-p btn-lg" href={links.installer} target="_blank" rel="noreferrer"><Icon name="download" />Descargar para Windows</a>
        <p className="download-meta muted num">Instalador · v{v.version} · {formatDate(v.date)} · Windows 10 y 11</p>
      </div>
      {!compact && (
        <dl className="download-facts">
          <div><dt>Sin instalar</dt><dd><a href={links.portable} target="_blank" rel="noreferrer">Versión portable</a>: descomprimir y abrir. Las dos se actualizan solas.</dd></div>
          <div><dt>Aviso de Windows</dt><dd>Breaksy aún no está firmado, así que SmartScreen avisará. Pulsa «Más información» y luego «Ejecutar de todas formas».</dd></div>
          <div><dt>Versiones anteriores</dt><dd><a href={links.releases} target="_blank" rel="noreferrer">Todas las versiones en GitHub</a></dd></div>
        </dl>
      )}
    </div>
  );
}
