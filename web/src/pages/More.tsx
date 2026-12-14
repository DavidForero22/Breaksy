// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Chapter } from "../components/Chapters";
import { Icon } from "../components/Icon";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";

export function More() {
  useTitle("Saber más · Breaksy");
  return (
    <>
      <section className="page-hero" aria-labelledby="pr-title">
        <div className="wrap">
          <h1 id="pr-title">Saber más.</h1>
          <p className="lead">De dónde sale Breaksy y cómo echar una mano.</p>
        </div>
      </section>

      <div className="wrap more-solo">
        <div className="more-col">
          <Chapter id="idea" title="La idea">
            <div className="two">
              <div>
                <h3>El problema</h3>
                <p>
                  Es fácil perder la noción del tiempo y encadenar horas frente a la pantalla sin apartar la vista.
                  Con un temporizador del móvil hay que acordarse de volver a ponerlo después de cada descanso.
                </p>
              </div>
              <div>
                <h3>La solución</h3>
                <p>
                  Un personaje anclado en una esquina, siempre visible por encima del resto de ventanas. No hay que
                  acordarse de nada: él cuenta, él avisa y, si hace falta, bloquea el teclado.
                </p>
              </div>
            </div>
            <p className="quote small-quote">
              Tiene icono junto al reloj de Windows, puede arrancar con el sistema y su interfaz está en español y en inglés.
            </p>
          </Chapter>

          <Chapter
            id="contribuir"
            title="Contribuir"
            intro={<>Breaksy es software libre y su código está en GitHub. Para compilarlo necesitas Windows 10 u 11 y el <a href={links.dotnet} target="_blank" rel="noreferrer">SDK de .NET 10</a>.</>}
          >
            <ol className="steps">
              <li><b className="num">1</b><span>Abre un <a href={links.issues} target="_blank" rel="noreferrer">issue</a> contando qué quieres cambiar.</span></li>
              <li><b className="num">2</b><span>Haz un fork y trabaja en una rama propia.</span></li>
              <li><b className="num">3</b><span>Abre un pull request que enlace el issue.</span></li>
            </ol>
            <p className="more-link">
              Antes de tocar código, lee <a href={docsLinks.localDev} target="_blank" rel="noreferrer">Desarrollo local</a> y <a href={docsLinks.architecture} target="_blank" rel="noreferrer">Arquitectura</a>.
            </p>
            <div className="license">
              <h3>Licencia</h3>
              <ul className="ticks">
                <li>El código es <a href={links.license} target="_blank" rel="noreferrer">GPL 3.0</a>: puedes usarlo, modificarlo y redistribuirlo, también cobrando.</li>
                <li>Si distribuyes una versión modificada, publica su código con la misma licencia e indica qué has cambiado.</li>
                <li>Conserva la atribución «Breaksy, de DavidForero22» y el enlace al repositorio, también en su «Acerca de» (<a href={links.notice} target="_blank" rel="noreferrer">término adicional</a>).</li>
                <li>Los dibujos y sonidos son <a href={links.assetsLicense} target="_blank" rel="noreferrer">CC BY-SA 4.0</a>: cita al autor, indica los cambios y comparte igual.</li>
                <li>Lo que aportes con un pull request se publica bajo estas mismas licencias.</li>
              </ul>
            </div>
            <ul className="doc-links">
              <li><a href={docsLinks.userGuide} target="_blank" rel="noreferrer">Guía de usuario<Icon name="external" /></a></li>
              <li><a href={docsLinks.levels} target="_blank" rel="noreferrer">Niveles de interrupción<Icon name="external" /></a></li>
              <li><a href={docsLinks.index} target="_blank" rel="noreferrer">Toda la documentación<Icon name="external" /></a></li>
            </ul>
          </Chapter>
        </div>
      </div>
    </>
  );
}
