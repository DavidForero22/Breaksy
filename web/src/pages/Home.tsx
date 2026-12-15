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
  { t: "20:00", what: "Primer aviso", how: "Te sugiere descansar, con un minuto extra para terminar." },
  { t: "21:00", what: "Primer bloqueo", how: "Puedes descansar ya o pedir 5 minutos más, una vez por ciclo." },
  { t: "+5 min", what: "Aviso serio", how: "Vuelve a sugerirte descansar. El 2º bloqueo no permite prórroga." },
  { t: "40 s", what: "Descanso", how: "Duerme mientras descansas de trabajar." },
  { t: "Despierto", what: "Espera tu clic", how: "Se queda esperando a que vuelvas a hacer clic." },
];

export function Home() {
  useTitle("Breaksy");
  const v = latestVersion();

  return (
    <>
      {/* Ventana */}
      <section className="hero" aria-labelledby="hero-title">
        <Horizon className="hero-far" height={260} base={108} fit="stretch" drawIn />
        <WindowFrame />
        <div className="wrap hero-inner">
          <div className="hero-copy">
            <h1 id="hero-title">¿Cansado de trabajar?<br /><span className="muted">Tu cuerpo también.</span></h1>
            <p className="lead">
              Breaksy es un recordatorio automático y personalizable para tomar descansos y evitar fatigas visuales y dolores musculares.
            </p>
            <div className="hero-actions">
              <a className="btn btn-p btn-lg" href={links.installer} target="_blank" rel="noreferrer"><Icon name="download" />Descargar para Windows</a>
              <Link className="btn btn-s btn-lg" to="/investigacion">¿Por qué descansar?</Link>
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
              <p>Mirar de cerca mucho rato cansa el enfoque. Es otra familia de síntomas, distinta a la sequedad<Cite k="sheppard" />.</p>
              <p className="fix">Ayuda: mirar lejos de vez en cuando.</p>
            </div>
            <div>
              <h3>Cuello y hombros</h3>
              <p>Más de 4 horas al día con ordenador se asocian a molestias de brazo, cuello y hombro<Cite k="rijal" />.</p>
              <p className="fix">Ayuda: corregir postura y moverse.</p>
            </div>
            <div>
              <h3>Sedentarismo</h3>
              <p>La OMS recomienda limitar el tiempo sentado y cambiarlo por actividad física<Cite k="who" />.</p>
              <p className="fix">Ayuda: caminar o ejercicios de cualquier intensidad.</p>
            </div>
          </div>
        </div>
      </section>

      {/* Cómo insiste */}
      <section className="section" id="como-funciona" aria-labelledby="ciclo-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="ciclo-title">¿Qué propone Breaksy?</h2>
            <p className="muted">Un ciclo de trabajo y descanso claro. Al ser personalizable puedes adaptar los tiempos a tu rutina.</p>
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
    </>
  );
}
