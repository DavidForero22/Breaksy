// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Download } from "../components/Download";
import { useT } from "../lib/i18n";
import { useTitle } from "../lib/useTitle";
import { formatDate, getVersions } from "../lib/versions";

export function Downloads() {
  const { lang, t } = useT();
  useTitle(t("Descargas · Breaksy", "Downloads · Breaksy"));
  const versions = getVersions(lang);
  return (
    <>
      <section className="page-hero" aria-labelledby="de-title">
        <div className="wrap">
          <h1 id="de-title">{t("Descargas.", "Downloads.")}</h1>
          <p className="lead">{t("Breaksy funciona en Windows 10 y 11, y en Linux en pruebas. No hace falta instalar nada más.", "Breaksy runs on Windows 10 and 11, and on Linux in testing. Nothing else to install.")}</p>
        </div>
      </section>

      <section className="section" id="descargar" aria-labelledby="dl-title">
        <div className="wrap">
          <h2 id="dl-title" className="visually-hidden">{t("Descargar", "Download")}</h2>
          <Download />
        </div>
      </section>

      <section className="section" id="versiones" aria-labelledby="ver-title">
        <div className="wrap">
          <h2 id="ver-title">{t("Historial de versiones", "Version history")}</h2>
          <ol className="versions">
            {versions.map((v, i) => (
              <li key={v.version}>
                <div className="version-head">
                  <b className="num">v{v.version}</b>
                  <time className="muted" dateTime={v.date.toISOString().slice(0, 10)}>{formatDate(v.date, lang)}</time>
                  {i === 0 && <span className="tag">{t("La última", "Latest")}</span>}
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
