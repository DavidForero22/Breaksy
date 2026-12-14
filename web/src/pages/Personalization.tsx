// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import editorShot from "../assets/editor.png";
import { EditorShowcase } from "../components/EditorShowcase";
import { Icon } from "../components/Icon";
import { Personalize } from "../components/Personalize";
import { docsLinks } from "../lib/links";
import { useTitle } from "../lib/useTitle";

export function Personalization() {
  useTitle("Personalización · Breaksy");
  return (
    <>
      <section className="page-hero" aria-labelledby="pe-title">
        <div className="wrap">
          <h1 id="pe-title">En tu ventana,<br /><span className="muted">quien tú quieras.</span></h1>
          <p className="lead">
            Cada estado de Breaksy lleva la imagen y el sonido que elijas. Prueba aquí con un personaje de ejemplo.
          </p>
        </div>
      </section>

      <section className="section" id="probar" aria-labelledby="probar-title">
        <div className="wrap">
          <h2 id="probar-title" className="visually-hidden">Pruébalo</h2>
          <Personalize />
        </div>
      </section>

      {/* Capa del editor: aquí se enseñará cómo se personaliza el personaje en la aplicación. */}
      <section className="section" id="editor" aria-labelledby="editor-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="editor-title">Cómo se hace en la aplicación</h2>
            <p className="muted">
              Todo se cambia desde Configuración, sin tocar archivos, o copiándolos en una carpeta si lo prefieres.
            </p>
          </div>
          <EditorShowcase>
            <img
              src={editorShot} width={919} height={558} loading="lazy"
              alt="Configuración de Breaksy, apartado Personalización: las pestañas Paquetes de personaje y Editor de personaje, un selector de estado, los botones Imagen y Sonido y un recuadro para elegir o arrastrar un archivo."
            />
          </EditorShowcase>
        </div>
      </section>

      <section className="section" id="como" aria-labelledby="como-title">
        <div className="wrap">
          <h2 id="como-title" className="visually-hidden">Qué admite</h2>
          <dl className="notes">
            <div><dt>Imágenes</dt><dd>PNG, JPG o GIF, una lista por estado. Mejor en vertical y con fondo transparente: se ven a unos 140 × 180 píxeles.</dd></div>
            <div><dt>Sonidos</dt><dd>MP3 o WAV para cada momento: al avisar, cuando quedan 40 y 20 segundos, al bloquear, al pausar y al despertar.</dd></div>
            <div><dt>Varios archivos</dt><dd>Hasta 30 por lista. Si pones varios, cada vez sale uno al azar.</dd></div>
            <div><dt>Silencios</dt><dd>Puedes silenciar un sonido concreto sin quitarlo, o todos a la vez.</dd></div>
            <div><dt>Deshacer</dt><dd>Un botón restablece las imágenes de serie y otro borra tus sonidos.</dd></div>
          </dl>
          <p className="more-link"><Link to={docsLinks.customization}>Leer la guía de personalización<Icon name="arrow" /></Link></p>
        </div>
      </section>
    </>
  );
}
