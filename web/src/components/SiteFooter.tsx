// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { HorizonRule } from "./Horizon";
import { Logo } from "./SiteHeader";
import { docsLinks, links } from "../lib/links";
import { latestVersion } from "../lib/versions";

export function SiteFooter() {
  const v = latestVersion();
  return (
    <footer className="site-footer">
      <HorizonRule />
      <div className="wrap footer-grid">
        <div>
          <Logo />
          <p className="muted">Un recordatorio para Windows que no se deja ignorar del todo. Versión {v.version}.</p>
        </div>
        <ul className="footer-links">
          <li><Link to="/personalizacion">Personalización</Link></li>
          <li><Link to="/investigacion">Investigación</Link></li>
          <li><Link to="/saber-mas">Saber más</Link></li>
          <li><Link to="/investigacion#referencias">Referencias</Link></li>
          <li><Link to="/descargas">Descargas</Link></li>
          <li><Link to="/descargas#versiones">Historial de versiones</Link></li>
        </ul>
        <ul className="footer-links">
          <li><a href={docsLinks.index} target="_blank" rel="noreferrer">Documentación</a></li>
          <li><a href={links.repo} target="_blank" rel="noreferrer">Código en GitHub</a></li>
          <li><a href={links.issues} target="_blank" rel="noreferrer">Contar un problema</a></li>
        </ul>
      </div>
      <p className="wrap footer-note muted">
        © 2026 DavidForero22. Software libre: código bajo <a href={links.license} target="_blank" rel="noreferrer">GPL 3.0</a>, dibujos y sonidos
        bajo <a href={links.assetsLicense} target="_blank" rel="noreferrer">CC BY-SA 4.0</a>.
      </p>
      <p className="wrap footer-note muted">
        Breaksy no es un producto sanitario ni sustituye el consejo de un profesional. Si las molestias en los ojos
        no se van, consulta con un óptico-optometrista u oftalmólogo.
      </p>
    </footer>
  );
}
