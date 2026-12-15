// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { Icon } from "../components/Icon";
import { useT } from "../lib/i18n";
import { useTitle } from "../lib/useTitle";

export function NotFound() {
  const { t } = useT();
  useTitle(t("Página no encontrada · Breaksy", "Page not found · Breaksy"));
  return (
    <section className="page-hero not-found" aria-labelledby="nf-title">
      <div className="wrap">
        <h1 id="nf-title">{t("Aquí no hay nada.", "Nothing here.")}<br /><span className="muted">{t("Mira más lejos.", "Look further.")}</span></h1>
        <p className="lead">{t("Esta página no existe o se ha movido.", "This page does not exist or has moved.")}</p>
        <p className="hero-actions"><Link className="btn btn-p" to="/"><Icon name="arrowLeft" />{t("Volver al inicio", "Back to home")}</Link></p>
      </div>
    </section>
  );
}
