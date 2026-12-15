// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { HorizonRule } from "./Horizon";
import { useT } from "../lib/i18n";
import { links } from "../lib/links";

// Marca de GitHub (Octicons, MIT). Es un icono relleno, por eso no sale de Icon.tsx.
const GITHUB_MARK =
  "M8 0C3.58 0 0 3.58 0 8c0 3.54 2.29 6.53 5.47 7.59.4.07.55-.17.55-.38 0-.19-.01-.82-.01-1.49-2.01.37-2.53-.49-2.69-.94-.09-.23-.48-.94-.82-1.13-.28-.15-.68-.52-.01-.53.63-.01 1.08.58 1.23.82.72 1.21 1.87.87 2.33.66.07-.52.28-.87.51-1.07-1.78-.2-3.64-.89-3.64-3.95 0-.87.31-1.59.82-2.15-.08-.2-.36-1.02.08-2.12 0 0 .67-.21 2.2.82.64-.18 1.32-.27 2-.27.68 0 1.36.09 2 .27 1.53-1.04 2.2-.82 2.2-.82.44 1.1.16 1.92.08 2.12.51.56.82 1.27.82 2.15 0 3.07-1.87 3.75-3.65 3.95.29.25.54.73.54 1.48 0 1.07-.01 1.93-.01 2.2 0 .21.15.46.55.38A8.013 8.013 0 0 0 16 8c0-4.42-3.58-8-8-8z";

export function SiteFooter() {
  const { t } = useT();
  return (
    <footer className="site-footer">
      <HorizonRule />
      <div className="wrap footer-bottom">
        <div className="footer-me">
          <a className="footer-gh" href={links.profile} title="Perfil de GitHub" target="_blank" rel="noreferrer" aria-label={t("DavidForero22 en GitHub", "DavidForero22 on GitHub")}>
            <svg viewBox="0 0 16 16" aria-hidden="true"><path d={GITHUB_MARK} /></svg>
          </a>
          <a href={links.portfolio} target="_blank" rel="noreferrer">{t("Descubre mis otros proyectos", "Discover my other projects")}</a>
        </div>
        <div className="footer-legal">
          <p className="footer-note muted">
            {t(
              <>© 2026 DavidForero22. Software libre: código bajo <a href={links.license} target="_blank" rel="noreferrer">GPL 3.0</a>, dibujos y sonidos
              bajo <a href={links.assetsLicense} target="_blank" rel="noreferrer">CC BY-SA 4.0</a>.</>,
              <>© 2026 DavidForero22. Free software: code under <a href={links.license} target="_blank" rel="noreferrer">GPL 3.0</a>, drawings and sounds
              under <a href={links.assetsLicense} target="_blank" rel="noreferrer">CC BY-SA 4.0</a>.</>,
            )}
          </p>
          <p className="footer-note muted">
            {t(
              "Breaksy no es un producto sanitario ni sustituye el consejo de un profesional. Si las molestias en los ojos no se van, consulta con un óptico-optometrista u oftalmólogo.",
              "Breaksy is not a medical device and does not replace professional advice. If your eye discomfort does not go away, see an optometrist or an ophthalmologist.",
            )}
          </p>
        </div>
      </div>
    </footer>
  );
}
