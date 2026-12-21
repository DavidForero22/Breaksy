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
import { useT } from "../lib/i18n";
import { useTitle } from "../lib/useTitle";
import { latestVersion } from "../lib/versions";

const CYCLE = [
  {
    es: { t: "00:00", what: "Clic en el personaje", how: "Empieza a contar." },
    en: { t: "00:00", what: "Click on the character", how: "The timer starts." },
  },
  {
    es: { t: "20:00", what: "Primer aviso", how: "Te sugiere descansar, con un minuto extra para terminar." },
    en: { t: "20:00", what: "First warning", how: "It suggests a break, with one extra minute to finish up." },
  },
  {
    es: { t: "21:00", what: "Primer bloqueo", how: "Puedes descansar ya o pedir 5 minutos más, una vez por ciclo." },
    en: { t: "21:00", what: "First lock", how: "You can rest now or ask for 5 more minutes, once per cycle." },
  },
  {
    es: { t: "+5 min", what: "Aviso serio", how: "Vuelve a sugerirte descansar. El 2º bloqueo no permite prórroga." },
    en: { t: "+5 min", what: "Serious warning", how: "It suggests a break again. The 2nd lock allows no extension." },
  },
  {
    es: { t: "40 s", what: "Descanso", how: "Duerme mientras descansas de trabajar." },
    en: { t: "40 s", what: "Break", how: "It sleeps while you rest from work." },
  },
  {
    es: { t: "Despierto", what: "Espera tu clic", how: "Se queda esperando a que vuelvas a hacer clic." },
    en: { t: "Awake", what: "Waits for your click", how: "It waits for you to click again." },
  },
];

export function Home() {
  const { lang, t } = useT();
  useTitle("Breaksy");
  const v = latestVersion(lang);

  return (
    <>
      {/* Ventana */}
      <section className="hero" aria-labelledby="hero-title">
        <Horizon className="hero-far" height={260} base={108} fit="stretch" drawIn />
        <WindowFrame />
        <div className="wrap hero-inner">
          <div className="hero-copy">
            <h1 id="hero-title">{t("¿Cansado de trabajar?", "Tired of working?")}<br /><span className="muted">{t("Tu cuerpo también.", "So is your body.")}</span></h1>
            <p className="lead">
              {t("Breaksy es un recordatorio automático y personalizable para tomar descansos y evitar fatigas visuales y dolores musculares.", "Breaksy is an automatic, customizable reminder to take breaks and avoid eye strain and muscle pain.")}
            </p>
            <div className="hero-actions">
              <a className="btn btn-p btn-lg" href={links.installer} target="_blank" rel="noreferrer"><Icon name="download" />{t("Descargar para Windows", "Download for Windows")}</a>
              <Link className="btn btn-s btn-lg" to="/investigacion">{t("¿Por qué descansar?", "Why take breaks?")}</Link>
            </div>
            <p className="hero-meta num">{t("Gratis · Windows 10 y 11", "Free · Windows 10 and 11")} · v{v.version} · <Link to="/descargas">{t("Linux en pruebas", "Linux in testing")}</Link></p>
          </div>
        </div>
      </section>

      {/* Cerca */}
      <section className="section" id="cerca" aria-labelledby="cerca-title">
        <div className="wrap">
          <h2 id="cerca-title" className="statement">
            {t("Pasas horas enfocando a medio metro.", "You spend hours focusing at arm's length.")}<br />
            <span className="muted">{t("Los ojos, el cuello y la espalda lo notan, cada uno a su manera.", "Your eyes, neck and back all feel it, each in its own way.")}</span>
          </h2>
          <div className="four">
            <div>
              <h3>{t("Ojos secos", "Dry eyes")}</h3>
              <p>{t(<>Frente a la pantalla parpadeamos menos: unas 5–7 veces por minuto en lugar de 15<Cite k="aao" />.</>, <>In front of a screen we blink less: about 5–7 times per minute instead of 15<Cite k="aao" />.</>)}</p>
              <p className="fix">{t("Ayuda: parpadear del todo y hacer pausas.", "Helps: blinking fully and taking breaks.")}</p>
            </div>
            <div>
              <h3>{t("Enfoque cansado", "Tired focus")}</h3>
              <p>{t(<>Mirar de cerca mucho rato cansa el enfoque. Es otra familia de síntomas, distinta a la sequedad<Cite k="sheppard" />.</>, <>Looking at things up close for a long time tires your focus. It is a different family of symptoms from dryness<Cite k="sheppard" />.</>)}</p>
              <p className="fix">{t("Ayuda: mirar lejos de vez en cuando.", "Helps: looking far away every now and then.")}</p>
            </div>
            <div>
              <h3>{t("Cuello y hombros", "Neck and shoulders")}</h3>
              <p>{t(<>Más de 4 horas al día con ordenador se asocian a molestias de brazo, cuello y hombro<Cite k="rijal" />.</>, <>More than 4 hours a day at a computer is associated with arm, neck and shoulder complaints<Cite k="rijal" />.</>)}</p>
              <p className="fix">{t("Ayuda: corregir postura y moverse.", "Helps: correcting your posture and moving.")}</p>
            </div>
            <div>
              <h3>{t("Sedentarismo", "Sedentary time")}</h3>
              <p>{t(<>La OMS recomienda limitar el tiempo sentado y cambiarlo por actividad física<Cite k="who" />.</>, <>The WHO recommends limiting sitting time and replacing it with physical activity<Cite k="who" />.</>)}</p>
              <p className="fix">{t("Ayuda: caminar o ejercicios de cualquier intensidad.", "Helps: walking or exercise of any intensity.")}</p>
            </div>
          </div>
        </div>
      </section>

      {/* Cómo insiste */}
      <section className="section" id="como-funciona" aria-labelledby="ciclo-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="ciclo-title">{t("¿Qué propone Breaksy?", "What does Breaksy propose?")}</h2>
            <p className="muted">{t("Un ciclo de trabajo y descanso claro. Al ser personalizable puedes adaptar los tiempos a tu rutina.", "A clear cycle of work and rest. Since it is customizable, you can adapt the times to your routine.")}</p>
          </div>
          <div className="timeline">
            <HorizonRule />
            <ol>
              {CYCLE.map((step) => {
                const c = step[lang];
                return (
                  <li key={step.es.what}>
                    <b className="num">{c.t}</b>
                    <span className="tl-what">{c.what}</span>
                    <span className="muted">{c.how}</span>
                  </li>
                );
              })}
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
