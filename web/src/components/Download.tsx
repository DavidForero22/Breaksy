// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Icon } from "./Icon";
import { links } from "../lib/links";
import { useT } from "../lib/i18n";
import { formatDate, latestVersion } from "../lib/versions";

export function Download({ compact }: { compact?: boolean }) {
  const { lang, t } = useT();
  const v = latestVersion(lang);
  return (
    <div className={`download${compact ? " is-compact" : ""}`}>
      <div className="download-actions">
        <a className="btn btn-p btn-lg" href={links.installer} target="_blank" rel="noreferrer"><Icon name="download" />{t("Descargar para Windows", "Download for Windows")}</a>
        <p className="download-meta muted num">{t("Instalador", "Installer")} · v{v.version} · {formatDate(v.date, lang)} · {t("Windows 10 y 11", "Windows 10 and 11")}</p>
      </div>
      {!compact && (
        <div className="download-actions">
          <a className="btn btn-s btn-lg" href={links.appImage} target="_blank" rel="noreferrer"><Icon name="download" />{t("Descargar para Linux", "Download for Linux")}</a>
          <p className="download-meta muted num">AppImage · v{v.version} · {t("x86-64 · en pruebas", "x86-64 · in testing")}</p>
        </div>
      )}
      {!compact && (
        <dl className="download-facts">
          <div><dt>{t("Sin instalar", "No installation")}</dt><dd><a href={links.portable} target="_blank" rel="noreferrer">{t("Versión portable", "Portable version")}</a>{t(": descomprimir y abrir. Las dos se actualizan solas.", ": unzip and open. Both update themselves.")}</dd></div>
          <div><dt>{t("Aviso de Windows", "Windows warning")}</dt><dd>{t("Breaksy aún no está firmado, así que SmartScreen avisará. Pulsa «Más información» y luego «Ejecutar de todas formas».", "Breaksy is not signed yet, so SmartScreen will warn you. Click “More info” and then “Run anyway”.")}</dd></div>
          <div><dt>{t("En Linux", "On Linux")}</dt><dd>{t("Probado solo en una máquina virtual de Ubuntu con GNOME. El bloqueo del teclado depende del escritorio. ", "Tested only in an Ubuntu virtual machine with GNOME. The keyboard lock depends on the desktop. ")}<a href={t(links.linuxGuideEs, links.linuxGuide)} target="_blank" rel="noreferrer">{t("Instrucciones y diferencias", "Instructions and differences")}</a></dd></div>
          <div><dt>{t("Versiones anteriores", "Previous versions")}</dt><dd><a href={links.releases} target="_blank" rel="noreferrer">{t("Todas las versiones en GitHub", "All versions on GitHub")}</a></dd></div>
        </dl>
      )}
    </div>
  );
}
