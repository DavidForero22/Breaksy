// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useEffect, useLayoutEffect, useRef, useState } from "react";
import { Link } from "react-router-dom";
import { Cite } from "../components/Cite";
import { Icon, type IconName } from "../components/Icon";
import { REF_ORDER, REFS, type RefKey } from "../content/refs";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";

const PROBLEMS = [
  {
    id: "ojos-secos",
    icon: "eye" as IconName,
    name: "Ojos secos",
    what: <>Al mirar una pantalla parpadeamos menos, unas 5–7 veces por minuto en lugar de unas 15<Cite k="aao" />, y muchos parpadeos se quedan a medias. Esos parpadeos incompletos se han relacionado con más molestias<Cite k="portello" />.</>,
    feel: "Escozor, arenilla, ojos rojos o llorosos.",
    help: <>Parpadear del todo de vez en cuando y hacer pausas. Ojo: en un estudio, parpadear más a menudo por sí solo no redujo los síntomas<Cite k="portello" />.</>,
  },
  {
    id: "enfoque",
    icon: "focus" as IconName,
    name: "Enfoque cansado",
    what: <>Mirar de cerca mantiene en tensión el enfoque y la coordinación de los dos ojos. Las molestias de enfoque son una familia distinta de las de sequedad<Cite k="sheppard" />.</>,
    feel: "Visión borrosa al levantar la vista, pesadez, dolor de cabeza.",
    help: <>Mirar lejos un rato. Es justo lo que pide la regla 20-20-20.</>,
  },
  {
    id: "cuello",
    icon: "person" as IconName,
    name: "Cuello y hombros",
    what: <>Usar el ordenador o el ratón más de 4 horas al día se asocia a más molestias de brazo, cuello y hombro<Cite k="rijal" />. Las revisiones sobre fatiga visual digital también las incluyen entre sus síntomas<Cite k="pucker" />.</>,
    feel: "Rigidez, carga en la nuca y los hombros.",
    help: <>Mirar lejos no lo arregla. Ayudan la postura y moverse: la pantalla a un brazo de distancia y un poco por debajo de los ojos<Cite k="aao" />.</>,
  },
  {
    id: "sentado",
    icon: "seat" as IconName,
    name: "Demasiado sentado",
    what: <>La OMS recomienda reducir el tiempo sentado, aunque la evidencia no permite fijar un límite<Cite k="who" />.</>,
    feel: "No siempre se nota en el momento.",
    help: <>Levantarse. Las pausas cortas y frecuentes redujeron el tiempo sentado en algunos estudios<Cite k="shrestha" />, y los avisos en el ordenador también, aunque poco<Cite k="leppe" />.</>,
  },
];

const STUDIES: { k: RefKey; title: string }[] = [
  { k: "talens", title: "Recordatorios 20-20-20 durante dos semanas" },
  { k: "johnson", title: "Pausas de 20 segundos a distintos intervalos" },
  { k: "redondo", title: "Pausas cada 10 minutos o a demanda" },
];

// Los capítulos de la página. Los id son anclas que usan el menú, los enlaces y las citas.
const SECTIONS = [
  { id: "contexto", title: "De dónde viene", short: "De dónde viene" },
  { id: "molestias", title: "Cuatro molestias distintas", short: "Cuatro molestias" },
  { id: "regla", title: "La regla 20-20-20", short: "La regla 20-20-20" },
  { id: "estudios", title: "Lo que dicen los estudios", short: "Los estudios" },
  { id: "breaksy", title: "Dónde encaja Breaksy", short: "Dónde encaja Breaksy" },
  { id: "contribuir", title: "Contribuir", short: "Contribuir" },
  { id: "referencias", title: "Referencias", short: "Referencias" },
] as const;

const pad = (i: number) => String(i + 1).padStart(2, "0");

// Capítulo visible: el que cruza la franja del 30 % superior de la ventana.
function useActiveSection(): number {
  const [active, setActive] = useState(0);
  useEffect(() => {
    const els = SECTIONS.map((s) => document.getElementById(s.id)).filter((e): e is HTMLElement => !!e);
    const io = new IntersectionObserver(
      (entries) => {
        for (const e of entries) if (e.isIntersecting) setActive(SECTIONS.findIndex((s) => s.id === e.target.id));
      },
      { rootMargin: "-30% 0px -60% 0px" },
    );
    els.forEach((e) => io.observe(e));
    return () => io.disconnect();
  }, []);
  return active;
}

// Índice lateral: una línea con un sol que baja al ritmo de la lectura.
function PageIndex({ active }: { active: number }) {
  const items = useRef<(HTMLLIElement | null)[]>([]);
  const [y, setY] = useState(0);
  useLayoutEffect(() => {
    const li = items.current[active];
    if (li) setY(li.offsetTop + li.offsetHeight / 2);
  }, [active]);
  return (
    <nav className="rail" aria-label="En esta página">
      <p className="rail-title">En esta página</p>
      <div className="rail-track">
        <div className="rail-fill" style={{ height: y }} aria-hidden="true" />
        <ol>
          {SECTIONS.map((s, i) => (
            <li key={s.id} ref={(el) => { items.current[i] = el; }} className={i === active ? "is-on" : undefined}>
              <a href={`#${s.id}`} aria-current={i === active ? "location" : undefined}>
                <b className="num">{pad(i)}</b>{s.short}
              </a>
            </li>
          ))}
        </ol>
        <i className="rail-sun" style={{ top: y }} aria-hidden="true" />
      </div>
    </nav>
  );
}

function Chapter({ i, children, intro }: { i: number; children: React.ReactNode; intro?: React.ReactNode }) {
  const s = SECTIONS[i]!;
  return (
    <section className="chapter" id={s.id} aria-labelledby={`${s.id}-title`}>
      <header className="chapter-head">
        <span className="chapter-n num" aria-hidden="true">{pad(i)}</span>
        <h2 id={`${s.id}-title`}>{s.title}</h2>
      </header>
      {intro ? <p className="chapter-intro">{intro}</p> : null}
      {children}
    </section>
  );
}

export function More() {
  useTitle("Saber más · Breaksy");
  const active = useActiveSection();
  return (
    <>
      <section className="page-hero" aria-labelledby="pr-title">
        <div className="wrap">
          <h1 id="pr-title">Saber más.</h1>
          <p className="lead">
            De dónde viene Breaksy, qué se sabe de la vista y las pausas, lo que no, y cómo echar una mano.
            Toca cualquier número para ver de dónde sale cada dato.
          </p>
        </div>
      </section>

      <div className="wrap more">
        <div className="more-bar" aria-hidden="true">
          <b className="num">{pad(active)}</b><em>{SECTIONS[active]!.short}</em>
        </div>
        <PageIndex active={active} />

        <div className="more-col">
          <Chapter i={0}>
            <div className="two">
              <div>
                <h3>El problema</h3>
                <p>
                  Es fácil perder la noción del tiempo y encadenar horas frente a la pantalla sin apartar la vista.
                  Los temporizadores del móvil fallan porque hay que acordarse de volver a ponerlos después de cada
                  descanso, y ese hábito se abandona enseguida.
                </p>
              </div>
              <div>
                <h3>La idea</h3>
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
            i={1}
            intro={<>Se suelen meter en el mismo saco, pero tienen causas distintas y no se alivian igual. Las dos
              primeras son fatiga visual: molesta, pero no daña la vista de forma permanente<Cite k="aao" />.</>}
          >
            <div className="problems">
              {PROBLEMS.map((p) => (
                <article key={p.id} id={p.id} className="problem">
                  <div className="problem-head"><Icon name={p.icon} /><h3>{p.name}</h3></div>
                  <dl>
                    <div><dt>Qué pasa</dt><dd>{p.what}</dd></div>
                    <div><dt>Cómo se nota</dt><dd>{p.feel}</dd></div>
                    <div className="is-help"><dt>Qué ayuda</dt><dd>{p.help}</dd></div>
                  </dl>
                </article>
              ))}
            </div>
          </Chapter>

          <Chapter i={2}>
            <div className="rule3" role="group" aria-label="20 minutos, 20 pies, 20 segundos">
              <div><small>Cada</small><b>20</b><span>minutos</span></div>
              <div><small>mira algo a</small><b>20</b><span>pies <i>unos 6 metros</i></span></div>
              <div><small>durante</small><b>20</b><span>segundos</span></div>
            </div>
            <p className="rule-note">
              Es fácil de recordar, pero es una regla práctica, no una dosis medida: un estudio que puso a
              prueba esos números no encontró efecto con pausas de 20 segundos<Cite k="johnson" />.
            </p>
          </Chapter>

          <Chapter i={3} intro="Tres experimentos recientes sobre pausas. Pequeños, con resultados que no siempre coinciden.">
            <div className="studies">
              {STUDIES.map(({ k, title }) => {
                const r = REFS[k];
                return (
                  <article key={k} className="study">
                    <h3>{title}</h3>
                    <p className="study-src muted">{r.short}<Cite k={k} /></p>
                    <dl>
                      <div><dt>Diseño</dt><dd>{r.design}</dd></div>
                      <div><dt>Resultado</dt><dd>{r.result}</dd></div>
                      <div><dt>Límite</dt><dd>{r.limit}</dd></div>
                    </dl>
                  </article>
                );
              })}
            </div>

            <div className="two unknowns">
              <div>
                <h3>Lo que parece claro</h3>
                <ul className="ticks">
                  <li>La fatiga visual digital es frecuente, aunque las cifras varían muchísimo entre estudios<Cite k="pucker" />.</li>
                  <li>Suele ser pasajera<Cite k="sheppard" /> y no deja daño permanente<Cite k="aao" />.</li>
                  <li>Hacer pausas en el trabajo de cerca es de los remedios más estudiados<Cite k="pucker" />.</li>
                </ul>
              </div>
              <div>
                <h3>Lo que no sabemos</h3>
                <ul className="ticks is-q">
                  <li>Cuál es el intervalo ideal entre pausas, ni si existe uno igual para todos<Cite k="redondo" />.</li>
                  <li>Cuánto debe durar cada pausa: las de 20 segundos no siempre funcionaron<Cite k="johnson" />.</li>
                  <li>Si la mejora dura: en un estudio desapareció una semana después de dejar los recordatorios<Cite k="talens" />.</li>
                </ul>
              </div>
            </div>
          </Chapter>

          <Chapter i={4} intro="Breaksy es un recordatorio que insiste. No es un tratamiento.">
            <dl className="facts">
              <div>
                <dt>Por qué 40 segundos</dt>
                <dd>Breaksy se inspira en la regla 20-20-20, pero da 40 segundos de descanso porque los primeros se van en apartar la vista y buscar un punto lejano. Es una decisión de diseño: nadie ha probado que 40 sea mejor que 20.</dd>
              </div>
              <div>
                <dt>Tus tiempos</dt>
                <dd>Trabajo, aviso y descanso se cambian en Configuración → Aplicación. Si lo tuyo son pausas más frecuentes o más largas, ajústalo.</dd>
              </div>
              <div>
                <dt>Para el cuello y la silla</dt>
                <dd>Mirar lejos no basta. Alarga el descanso y úsalo para levantarte y moverte un poco.</dd>
              </div>
              <div>
                <dt>Cuánto insiste</dt>
                <dd>Elige entre Ligero (solo avisos), Intermedio (bloquea el teclado) y Estricto. El ratón nunca se bloquea. <Link to="/#como-funciona">Ver el ciclo completo</Link>.</dd>
              </div>
            </dl>
            <p className="disclaimer">
              Esta página es divulgativa y no es consejo médico. Si las molestias son frecuentes, no se van al
              descansar o notas los ojos rojos, borrosos o doloridos de forma continua, consulta con un
              óptico-optometrista u oftalmólogo<Cite k="aao" />.
            </p>
          </Chapter>

          <Chapter
            i={5}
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

          <Chapter i={6}>
            <ol className="refs">
              {REF_ORDER.map((k) => (
                <li key={k} id={`ref-${k}`}>
                  {REFS[k].full}{" "}
                  <a href={REFS[k].url} target="_blank" rel="noreferrer">{REFS[k].url.replace("https://", "")}</a>
                </li>
              ))}
            </ol>
          </Chapter>
        </div>
      </div>
    </>
  );
}
