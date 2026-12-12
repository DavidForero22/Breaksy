// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { Icon } from "../components/Icon";
import { useTitle } from "../lib/useTitle";

export function NotFound() {
  useTitle("Página no encontrada · Breaksy");
  return (
    <section className="page-hero not-found" aria-labelledby="nf-title">
      <div className="wrap">
        <h1 id="nf-title">Aquí no hay nada.<br /><span className="muted">Mira más lejos.</span></h1>
        <p className="lead">Esta página no existe o se ha movido.</p>
        <p className="hero-actions"><Link className="btn btn-p" to="/"><Icon name="arrowLeft" />Volver al inicio</Link></p>
      </div>
    </section>
  );
}
