// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Download } from "../components/Download";
import { useTitle } from "../lib/useTitle";
import { formatDate, getVersions } from "../lib/versions";

export function Downloads() {
  useTitle("Descargas · Breaksy");
  const versions = getVersions();
  return (
    <>
      <section className="page-hero" aria-labelledby="de-title">
        <div className="wrap">
          <h1 id="de-title">Descargas.</h1>
          <p className="lead">Breaksy funciona en Windows 10 y 11. Nada más que instalar para usarlo.</p>
        </div>
      </section>

      <section className="section" id="descargar" aria-labelledby="dl-title">
        <div className="wrap">
          <h2 id="dl-title" className="visually-hidden">Descargar</h2>
          <Download />
        </div>
      </section>

      <section className="section" id="versiones" aria-labelledby="ver-title">
        <div className="wrap">
          <h2 id="ver-title">Historial de versiones</h2>
          <ol className="versions">
            {versions.map((v, i) => (
              <li key={v.version}>
                <div className="version-head">
                  <b className="num">v{v.version}</b>
                  <time className="muted" dateTime={v.date.toISOString().slice(0, 10)}>{formatDate(v.date)}</time>
                  {i === 0 && <span className="tag">La última</span>}
                </div>
                <ul>{v.changes.map((c) => <li key={c}>{c}</li>)}</ul>
              </li>
            ))}
          </ol>
        </div>
      </section>
    </>
  );
}
