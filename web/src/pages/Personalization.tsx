// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import editorShot from "../assets/editor.png";
import { EditorShowcase } from "../components/EditorShowcase";
import { Icon } from "../components/Icon";
import { Personalize } from "../components/Personalize";
import { useT } from "../lib/i18n";
import { docsLinks } from "../lib/links";
import { useTitle } from "../lib/useTitle";

export function Personalization() {
  const { t } = useT();
  useTitle(t("Personalización · Breaksy", "Customization · Breaksy"));
  return (
    <>
      <section className="page-hero" aria-labelledby="pe-title">
        <div className="wrap">
          <h1 id="pe-title">{t("Completamente", "Fully")}<br /><span className="muted">{t("personalizable.", "customizable.")}</span></h1>
          <p className="lead">
            {t("Aparte de los tiempos, puedes modificar todas las imágenes y sonidos en la configuración del programa.", "Besides the timings, you can change every image and sound in the app's settings.")}
          </p>
        </div>
      </section>

      <section className="section" id="probar" aria-labelledby="probar-title">
        <div className="wrap">
          <h2 id="probar-title" className="visually-hidden">{t("Pruébalo", "Try it")}</h2>
          <Personalize />
        </div>
      </section>

      {/* Capa del editor: aquí se enseñará cómo se personaliza el personaje en la aplicación. */}
      <section className="section" id="editor" aria-labelledby="editor-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="editor-title">{t("Cómo se hace en la aplicación", "How it is done in the app")}</h2>
            <p className="muted">
              {t("Todo se cambia desde Configuración, sin tocar archivos ni carpetas.", "Everything is changed from Settings, without touching files or folders.")}
            </p>
          </div>
          <EditorShowcase>
            <img
              src={editorShot} width={906} height={558} loading="lazy"
              alt={t(
                "Configuración de Breaksy, apartado Personalización, pestaña Editor de personaje: una fila con los estados, los botones Imagen y Sonido, tres imágenes ya añadidas y un recuadro para elegir o arrastrar otro archivo.",
                "Breaksy settings, Customization section, Character editor tab: a row of states, the Image and Sound buttons, three images already added and a box to pick or drag another file.",
              )}
            />
          </EditorShowcase>
        </div>
      </section>

      <section className="section" id="como" aria-labelledby="como-title">
        <div className="wrap">
          <h2 id="como-title" className="visually-hidden">{t("Qué admite", "What it supports")}</h2>
          <dl className="notes">
            <div><dt>{t("Imágenes", "Images")}</dt><dd>{t("PNG, JPG o GIF, una lista por estado. Mejor en vertical y con fondo transparente: se ven a unos 140 × 180 píxeles.", "PNG, JPG or GIF, one list per state. Best in portrait with a transparent background: they are shown at about 140 × 180 pixels.")}</dd></div>
            <div><dt>{t("Sonidos", "Sounds")}</dt><dd>{t("MP3 o WAV para cada momento: al avisar, cuando quedan 40 y 20 segundos, al bloquear, al pausar y al despertar.", "MP3 or WAV for each moment: when warning, with 40 and 20 seconds left, when locking, when pausing and when waking up.")}</dd></div>
            <div><dt>{t("Varios archivos", "Several files")}</dt><dd>{t("Hasta 30 por lista. Si pones varios, cada vez sale uno al azar.", "Up to 30 per list. If you add several, a random one is used each time.")}</dd></div>
            <div><dt>{t("Silencios", "Muting")}</dt><dd>{t("Puedes silenciar un sonido concreto sin quitarlo, o todos a la vez.", "You can mute a single sound without removing it, or all of them at once.")}</dd></div>
            <div><dt>{t("Deshacer", "Undo")}</dt><dd>{t("Un botón restablece las imágenes de serie y otro borra tus sonidos.", "One button restores the default images and another deletes your sounds.")}</dd></div>
          </dl>
          <p className="more-link"><Link to={docsLinks.customization}>{t("Leer la guía de personalización", "Read the customization guide")}<Icon name="arrow" /></Link></p>
        </div>
      </section>
    </>
  );
}
