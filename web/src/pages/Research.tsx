// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import type { ReactNode } from "react";
import { Link } from "react-router-dom";
import { Chapter, PageIndex, pad, useActiveSection, type Section } from "../components/Chapters";
import { Cite } from "../components/Cite";
import { Icon, type IconName } from "../components/Icon";
import { REF_ORDER, REFS, type RefKey } from "../content/refs";
import { useTitle } from "../lib/useTitle";

// Regla editorial: se escribe solo lo que las fuentes muestran, con sus cifras.

interface Problem { id: string; icon: IconName; name: string; what: ReactNode; feel?: string; help: ReactNode }

const PROBLEMS: Problem[] = [
  {
    id: "ojos-secos",
    icon: "eye",
    name: "Ojos secos",
    what: <>Frente a una pantalla parpadeamos unas 5–7 veces por minuto en lugar de unas 15<Cite k="aao" />, y aumentan los parpadeos que se quedan a medias<Cite k="argiles" />, que se relacionan con más molestias<Cite k="portello" />.</>,
    feel: "Escozor, arenilla, ojos rojos o llorosos.",
    help: <>Parpadear del todo y hacer pausas. Parpadear más a menudo, sin más, no redujo los síntomas en un estudio<Cite k="portello" />.</>,
  },
  {
    id: "enfoque",
    icon: "focus",
    name: "Enfoque cansado",
    what: <>Mirar de cerca mantiene en tensión el enfoque y la coordinación de los dos ojos. Sus molestias son una familia distinta de las de sequedad<Cite k="sheppard" />.</>,
    feel: "Visión borrosa al levantar la vista, pesadez, dolor de cabeza.",
    help: <>Mirar lejos un rato, como pide la regla 20-20-20.</>,
  },
  {
    id: "cuello",
    icon: "person",
    name: "Cuello y hombros",
    what: <>Usar el ordenador o el ratón más de 4 horas al día se asocia a más molestias de brazo, cuello y hombro<Cite k="rijal" />. La fatiga visual digital también las cuenta entre sus síntomas<Cite k="pucker" />.</>,
    feel: "Rigidez, carga en la nuca y los hombros.",
    help: <>La postura y moverse: la pantalla a un brazo de distancia y un poco por debajo de los ojos<Cite k="aao" />.</>,
  },
  {
    id: "sentado",
    icon: "seat",
    name: "Demasiado sentado",
    what: <>La OMS recomienda limitar el tiempo sedentario; en adultos, cambiarlo por actividad de cualquier intensidad aporta beneficios<Cite k="who" />.</>,
    help: <>Levantarse. Las pausas cortas y frecuentes<Cite k="shrestha" /> y los avisos en el ordenador<Cite k="leppe" /> redujeron el tiempo sentado.</>,
  },
];

const STUDIES: { k: RefKey; title: string }[] = [
  { k: "talens", title: "Recordatorios 20-20-20 durante dos semanas" },
  { k: "vishal", title: "La regla 20-20-20 jugando 40 minutos" },
  { k: "johnson", title: "Pausas de 20 segundos a distintos intervalos" },
  { k: "redondo", title: "Pausas cada 10 minutos o a demanda" },
];

// Los capítulos de la página. Los id son anclas que usan el menú, los enlaces y las citas.
const SECTIONS: Section[] = [
  { id: "molestias", title: "Cuatro molestias distintas", short: "Cuatro molestias" },
  { id: "regla", title: "La regla 20-20-20", short: "La regla 20-20-20" },
  { id: "estudios", title: "Lo que dicen los estudios", short: "Los estudios" },
  { id: "breaksy", title: "Dónde encaja Breaksy", short: "Dónde encaja Breaksy" },
  { id: "referencias", title: "Referencias", short: "Referencias" },
];

export function Research() {
  useTitle("Investigación · Breaksy");
  const active = useActiveSection(SECTIONS);
  const chapter = (n: number) => ({ ...SECTIONS[n]!, n });
  return (
    <>
      <section className="page-hero" aria-labelledby="inv-title">
        <div className="wrap">
          <h1 id="inv-title">Investigación.</h1>
          <p className="lead">
            La vista, el cuerpo y las pausas delante de una pantalla. Toca cualquier número para ver de dónde
            sale cada dato.
          </p>
        </div>
      </section>

      <div className="wrap more">
        <div className="more-bar" aria-hidden="true">
          <b className="num">{pad(active)}</b><em>{SECTIONS[active]!.short}</em>
        </div>
        <PageIndex sections={SECTIONS} active={active} />

        <div className="more-col">
          <Chapter
            {...chapter(0)}
            intro={<>Se suelen meter en el mismo saco, pero tienen causas distintas y no se alivian igual. Las dos
              primeras son fatiga visual digital: molesta pero sin daño permanente para la vista<Cite k="aao" />,
              y muy frecuente<Cite k="liu" />.</>}
          >
            <div className="problems">
              {PROBLEMS.map((p) => (
                <article key={p.id} id={p.id} className="problem">
                  <div className="problem-head"><Icon name={p.icon} /><h3>{p.name}</h3></div>
                  <dl>
                    <div><dt>Qué pasa</dt><dd>{p.what}</dd></div>
                    {p.feel ? <div><dt>Cómo se nota</dt><dd>{p.feel}</dd></div> : null}
                    <div className="is-help"><dt>Qué ayuda</dt><dd>{p.help}</dd></div>
                  </dl>
                </article>
              ))}
            </div>
          </Chapter>

          <Chapter {...chapter(1)}>
            <div className="rule3" role="group" aria-label="20 minutos, 20 pies, 20 segundos">
              <div><small>Cada</small><b>20</b><span>minutos</span></div>
              <div><small>mira algo a</small><b>20</b><span>pies <i>unos 6 metros</i></span></div>
              <div><small>durante</small><b>20</b><span>segundos</span></div>
            </div>
            <p className="rule-note">
              La propuso el optometrista Jeffrey Anshel a finales de los noventa como una forma fácil de recordar
              las pausas<Cite k="pucker" />. En un metaanálisis, no seguirla se asoció a más fatiga visual<Cite k="liu" />.
            </p>
          </Chapter>

          <Chapter {...chapter(2)} intro="Cuatro experimentos sobre pausas, con lo que midió cada uno.">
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
                    </dl>
                  </article>
                );
              })}
            </div>

            <div className="summary">
              <h3>En resumen</h3>
              <ul className="ticks">
                <li>La fatiga visual digital es frecuente<Cite k="liu" />, suele ser pasajera<Cite k="sheppard" /> y no deja daño permanente<Cite k="aao" />.</li>
                <li>Al leer parpadeamos menos, y en pantalla aumentan los parpadeos incompletos<Cite k="argiles" />.</li>
                <li>Las pausas en el trabajo de cerca están entre los remedios más estudiados<Cite k="pucker" />.</li>
                <li>Parar cada 10 minutos, o cuando cada uno quería, redujo la irritación ocular<Cite k="redondo" />.</li>
              </ul>
            </div>
          </Chapter>

          <Chapter {...chapter(3)} intro="Breaksy es un recordatorio que insiste. No es un tratamiento.">
            <dl className="facts">
              <div>
                <dt>Por qué 40 segundos</dt>
                <dd>Breaksy se inspira en la regla 20-20-20, pero da 40 segundos de descanso porque los primeros se van en apartar la vista y buscar un punto lejano.</dd>
              </div>
              <div>
                <dt>Tus tiempos</dt>
                <dd>Trabajo, aviso y descanso se cambian en Configuración → Aplicación. Si lo tuyo son pausas más frecuentes o más largas, ajústalo.</dd>
              </div>
              <div>
                <dt>Para el cuello y la silla</dt>
                <dd>Alarga el descanso y úsalo para levantarte y moverte un poco.</dd>
              </div>
              <div>
                <dt>Cuánto insiste</dt>
                <dd>Elige entre Ligero (solo avisos), Intermedio (bloquea el teclado) y Estricto. El ratón nunca se bloquea. <Link to="/#como-funciona">Ver el ciclo completo</Link>.</dd>
              </div>
            </dl>
            <p className="disclaimer">
              Esta página es divulgativa y no es consejo médico. Si las molestias son frecuentes, no se van al
              descansar o notas los ojos rojos, borrosos o doloridos de forma continua, consulta con un
              óptico-optometrista u oftalmólogo.
            </p>
          </Chapter>

          <Chapter {...chapter(4)}>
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
