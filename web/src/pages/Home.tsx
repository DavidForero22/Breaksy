// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { Cite } from "../components/Cite";
import { Horizon, HorizonRule } from "../components/Horizon";
import { Icon } from "../components/Icon";
import { Levels } from "../components/Levels";
import { WindowFrame } from "../components/WindowFrame";
import { links } from "../lib/links";
import { useTitle } from "../lib/useTitle";
import { latestVersion } from "../lib/versions";

const CYCLE = [
  { t: "00:00", what: "Clic en el personaje", how: "Empieza a contar." },
  { t: "20:00", what: "Aviso amable", how: "Cambia de cara y suena. Tienes un minuto." },
  { t: "21:00", what: "Primer bloqueo", how: "Descansar ya o pedir 5 minutos más, una vez por ciclo." },
  { t: "+5 min", what: "Aviso serio", how: "Ya sin prórroga." },
  { t: "40 s", what: "Descanso", how: "Duerme mientras miras lejos." },
  { t: "…", what: "Espera tu clic", how: "Si no estás, no gasta tu tiempo." },
];

export function Home() {
  useTitle("Breaksy · Mira algo lejano. Luego vuelve.");
  const v = latestVersion();

  return (
    <>
      {/* Ventana */}
      <section className="hero" aria-labelledby="hero-title">
        <Horizon className="hero-far" height={260} base={108} fit="stretch" drawIn />
        <WindowFrame />
        <div className="wrap hero-inner">
          <div className="hero-copy">
            <h1 id="hero-title">Mira algo lejano.<br /><span className="muted">Luego vuelve.</span></h1>
            <p className="lead">
              Breaksy vive en una esquina de tu pantalla de Windows. Cada 20 minutos te pide 40 segundos
              mirando lejos, y si no le haces caso, insiste.
            </p>
            <div className="hero-actions">
              <a className="btn btn-p btn-lg" href={links.installer} target="_blank" rel="noreferrer"><Icon name="download" />Descargar para Windows</a>
              <Link className="btn btn-s btn-lg" to="/investigacion">Por qué descansar</Link>
            </div>
            <p className="hero-meta num">Gratis · Windows 10 y 11 · v{v.version}</p>
          </div>
        </div>
      </section>

      {/* Cerca */}
      <section className="section" id="cerca" aria-labelledby="cerca-title">
        <div className="wrap">
          <h2 id="cerca-title" className="statement">
            Pasas horas enfocando a medio metro.<br />
            <span className="muted">Los ojos, el cuello y la espalda lo notan, cada uno a su manera.</span>
          </h2>
          <div className="four">
            <div>
              <h3>Ojos secos</h3>
              <p>Frente a la pantalla parpadeamos menos: unas 5–7 veces por minuto en lugar de 15<Cite k="aao" />.</p>
              <p className="fix">Ayuda: parpadear del todo y hacer pausas.</p>
            </div>
            <div>
              <h3>Enfoque cansado</h3>
              <p>Mirar de cerca mucho rato cansa el enfoque. Es otra familia de síntomas, distinta de la sequedad<Cite k="sheppard" />.</p>
              <p className="fix">Ayuda: mirar lejos.</p>
            </div>
            <div>
              <h3>Cuello y hombros</h3>
              <p>Más de 4 horas al día con ordenador o ratón se asocian a más molestias de brazo, cuello y hombro<Cite k="rijal" />.</p>
              <p className="fix">Ayuda: postura y moverse.</p>
            </div>
            <div>
              <h3>Demasiado sentado</h3>
              <p>La OMS recomienda limitar el tiempo sentado y cambiarlo por actividad de cualquier intensidad<Cite k="who" />.</p>
              <p className="fix">Ayuda: levantarse.</p>
            </div>
          </div>
          <p className="quote">
            La fatiga visual no daña la vista de forma permanente<Cite k="aao" />. Pero molesta, y parte
            de ella se alivia con algo tan simple como apartar la mirada.
          </p>
          <p className="more-link"><Link to="/investigacion#molestias">Leer todo sobre la vista y las pausas<Icon name="arrow" /></Link></p>
        </div>
      </section>

      {/* Cómo insiste */}
      <section className="section" id="como-funciona" aria-labelledby="ciclo-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="ciclo-title">Cómo insiste</h2>
            <p className="muted">Los tiempos de serie. Todos se cambian en Configuración → Aplicación.</p>
          </div>
          <div className="timeline">
            <HorizonRule />
            <ol>
              {CYCLE.map((c) => (
                <li key={c.t}>
                  <b className="num">{c.t}</b>
                  <span className="tl-what">{c.what}</span>
                  <span className="muted">{c.how}</span>
                </li>
              ))}
            </ol>
          </div>
          <div className="levels-wrap">
            <Levels />
          </div>
        </div>
      </section>

      {/* Cierre: a dónde seguir */}
      <section className="section closing" aria-labelledby="cierre-title">
        <div className="wrap">
          <h2 id="cierre-title">Veinte minutos.<br /><span className="muted">Luego, mira lejos.</span></h2>
          <div className="hero-actions closing-actions">
            <Link className="btn btn-p btn-lg" to="/descargas"><Icon name="download" />Ir a descargas</Link>
            <Link className="btn btn-s btn-lg" to="/personalizacion">Personalizarlo</Link>
          </div>
        </div>
      </section>
    </>
  );
}
