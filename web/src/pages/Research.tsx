// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import type { ReactNode } from "react";
import { Chapter, PageIndex, pad, useActiveSection, type Section } from "../components/Chapters";
import { Cite } from "../components/Cite";
import { Icon, type IconName } from "../components/Icon";
import { REF_ORDER, refText, type RefKey } from "../content/refs";
import { useT } from "../lib/i18n";
import { useTitle } from "../lib/useTitle";

// Regla editorial: se escribe solo lo que las fuentes muestran, con sus cifras.

interface ProblemText { name: string; what: ReactNode; feel?: string; help: ReactNode }
interface Problem { id: string; icon: IconName; es: ProblemText; en: ProblemText }

const PROBLEMS: Problem[] = [
  {
    id: "ojos-secos",
    icon: "eye",
    es: {
      name: "Ojos secos",
      what: <>Frente a una pantalla parpadeamos unas 5–7 veces por minuto en lugar de unas 15<Cite k="aao" />, y aumentan los parpadeos que se quedan a medias<Cite k="argiles" />, que se relacionan con más molestias<Cite k="portello" />.</>,
      feel: "Escozor, arenilla, ojos rojos o llorosos.",
      help: <>Parpadear del todo y hacer pausas. Parpadear más a menudo, sin más, no redujo los síntomas en un estudio<Cite k="portello" />.</>,
    },
    en: {
      name: "Dry eyes",
      what: <>In front of a screen we blink about 5–7 times per minute instead of about 15<Cite k="aao" />, and half-finished blinks become more common<Cite k="argiles" />, which are linked to more discomfort<Cite k="portello" />.</>,
      feel: "Stinging, a gritty feeling, red or watery eyes.",
      help: <>Blinking fully and taking breaks. Simply blinking more often did not reduce symptoms in one study<Cite k="portello" />.</>,
    },
  },
  {
    id: "enfoque",
    icon: "focus",
    es: {
      name: "Enfoque cansado",
      what: <>Mirar de cerca mantiene en tensión el enfoque y la coordinación de los dos ojos. Sus molestias son una familia distinta de las de sequedad<Cite k="sheppard" />.</>,
      feel: "Visión borrosa al levantar la vista, pesadez, dolor de cabeza.",
      help: <>Mirar lejos un rato, como pide la regla 20-20-20.</>,
    },
    en: {
      name: "Tired focus",
      what: <>Looking up close keeps the focus and the coordination of both eyes under tension. Its symptoms are a different family from those of dryness<Cite k="sheppard" />.</>,
      feel: "Blurred vision when you look up, heaviness, headache.",
      help: <>Looking far away for a while, as the 20-20-20 rule asks.</>,
    },
  },
  {
    id: "cuello",
    icon: "person",
    es: {
      name: "Cuello y hombros",
      what: <>Usar el ordenador o el ratón más de 4 horas al día se asocia a más molestias de brazo, cuello y hombro<Cite k="rijal" />. La fatiga visual digital también las cuenta entre sus síntomas<Cite k="pucker" />.</>,
      feel: "Rigidez, carga en la nuca y los hombros.",
      help: <>La postura y moverse: la pantalla a un brazo de distancia y un poco por debajo de los ojos<Cite k="aao" />.</>,
    },
    en: {
      name: "Neck and shoulders",
      what: <>Using a computer or mouse more than 4 hours a day is associated with more arm, neck and shoulder complaints<Cite k="rijal" />. Digital eye strain also counts them among its symptoms<Cite k="pucker" />.</>,
      feel: "Stiffness, tension in the nape and shoulders.",
      help: <>Posture and movement: the screen an arm's length away and slightly below eye level<Cite k="aao" />.</>,
    },
  },
  {
    id: "sentado",
    icon: "seat",
    es: {
      name: "Demasiado sentado",
      what: <>La OMS recomienda limitar el tiempo sedentario; en adultos, cambiarlo por actividad de cualquier intensidad aporta beneficios<Cite k="who" />.</>,
      help: <>Levantarse. Las pausas cortas y frecuentes<Cite k="shrestha" /> y los avisos en el ordenador<Cite k="leppe" /> redujeron el tiempo sentado.</>,
    },
    en: {
      name: "Too much sitting",
      what: <>The WHO recommends limiting sedentary time; in adults, replacing it with activity of any intensity brings benefits<Cite k="who" />.</>,
      help: <>Getting up. Short, frequent breaks<Cite k="shrestha" /> and computer prompts<Cite k="leppe" /> reduced sitting time.</>,
    },
  },
];

const STUDIES: { k: RefKey; title: { es: string; en: string } }[] = [
  { k: "talens", title: { es: "Recordatorios 20-20-20 durante dos semanas", en: "20-20-20 reminders for two weeks" } },
  { k: "vishal", title: { es: "La regla 20-20-20 jugando 40 minutos", en: "The 20-20-20 rule while gaming for 40 minutes" } },
  { k: "johnson", title: { es: "Pausas de 20 segundos a distintos intervalos", en: "20-second breaks at different intervals" } },
  { k: "redondo", title: { es: "Pausas cada 10 minutos o a demanda", en: "Breaks every 10 minutes or on demand" } },
];

// Los capítulos de la página. Los id son anclas que usan el menú, los enlaces y las citas.
const SECTIONS: (Section & { en: { title: string; short: string } })[] = [
  { id: "molestias", title: "Cuatro molestias distintas", short: "Cuatro molestias", en: { title: "Four different discomforts", short: "Four discomforts" } },
  { id: "regla", title: "La regla 20-20-20", short: "La regla 20-20-20", en: { title: "The 20-20-20 rule", short: "The 20-20-20 rule" } },
  { id: "estudios", title: "Lo que dicen los estudios", short: "Los estudios", en: { title: "What the studies say", short: "The studies" } },
  { id: "referencias", title: "Referencias", short: "Referencias", en: { title: "References", short: "References" } },
];

export function Research() {
  const { lang, t } = useT();
  useTitle(t("Investigación · Breaksy", "Research · Breaksy"));
  const active = useActiveSection(SECTIONS);
  const sections: Section[] = SECTIONS.map((s) => (lang === "en" ? { id: s.id, ...s.en } : s));
  const chapter = (n: number) => ({ ...sections[n]!, n });
  return (
    <>
      <section className="page-hero" aria-labelledby="inv-title">
        <div className="wrap">
          <h1 id="inv-title">{t("Investigación.", "Research.")}</h1>
          <p className="lead">
            {t("El estudio realizado para defender la propuesta de Breaksy. Incluye referencias a los informes.", "The research behind Breaksy's proposal. It includes references to the reports.")}
          </p>
        </div>
      </section>

      <div className="wrap more">
        <div className="more-bar" aria-hidden="true">
          <b className="num">{pad(active)}</b><em>{sections[active]!.short}</em>
        </div>
        <PageIndex sections={sections} active={active} />

        <div className="more-col">
          <Chapter
            {...chapter(0)}
            intro={t(
              <>Se suelen meter en el mismo saco, pero tienen causas distintas y no se alivian igual. Las dos
                primeras son fatiga visual digital: molesta pero no deja daño permanente a la vista<Cite k="aao" />,
                y es muy común hoy en día<Cite k="liu" />.</>,
              <>They are often lumped together, but they have different causes and are not relieved in the same way. The first
                two are digital eye strain: annoying but without permanent damage to your eyesight<Cite k="aao" />,
                and very common these days<Cite k="liu" />.</>,
            )}
          >
            <div className="problems">
              {PROBLEMS.map((p) => {
                const x = p[lang];
                return (
                  <article key={p.id} id={p.id} className="problem">
                    <div className="problem-head"><Icon name={p.icon} /><h3>{x.name}</h3></div>
                    <dl>
                      <div><dt>{t("Qué pasa", "What happens")}</dt><dd>{x.what}</dd></div>
                      {x.feel ? <div><dt>{t("Cómo se nota", "How it feels")}</dt><dd>{x.feel}</dd></div> : null}
                      <div className="is-help"><dt>{t("Qué ayuda", "What helps")}</dt><dd>{x.help}</dd></div>
                    </dl>
                  </article>
                );
              })}
            </div>
          </Chapter>

          <Chapter {...chapter(1)}>
            <div className="rule3" role="group" aria-label={t("20 minutos, 20 pies, 20 segundos", "20 minutes, 20 feet, 20 seconds")}>
              <div><small>{t("Cada", "Every")}</small><b>20</b><span>{t("minutos", "minutes")}</span></div>
              <div><small>{t("mira algo a", "look at something")}</small><b>20</b><span>{t("pies", "feet")} <i>{t("unos 6 metros", "about 6 meters")}</i></span></div>
              <div><small>{t("durante", "for")}</small><b>20</b><span>{t("segundos", "seconds")}</span></div>
            </div>
            <p className="rule-note">
              {t(
                <>La propuso el optometrista Jeffrey Anshel a finales de los noventa como una forma fácil de recordar
                  las pausas<Cite k="pucker" />. En un metaanálisis, no seguirla se asoció a más fatiga visual<Cite k="liu" />.</>,
                <>Optometrist Jeffrey Anshel proposed it in the late nineties as an easy way to remember
                  breaks<Cite k="pucker" />. In a meta-analysis, not following it was associated with more eye strain<Cite k="liu" />.</>,
              )}
            </p>
          </Chapter>

          <Chapter {...chapter(2)} intro={t("Cuatro experimentos sobre pausas, con lo que midió cada uno.", "Four experiments on breaks, with what each one measured.")}>
            <div className="studies">
              {STUDIES.map(({ k, title }) => {
                const r = refText(k, lang);
                return (
                  <article key={k} className="study">
                    <h3>{title[lang]}</h3>
                    <p className="study-src muted">{r.short}<Cite k={k} /></p>
                    <dl>
                      <div><dt>{t("Diseño", "Design")}</dt><dd>{r.design}</dd></div>
                      <div><dt>{t("Resultado", "Result")}</dt><dd>{r.result}</dd></div>
                    </dl>
                  </article>
                );
              })}
            </div>

            <div className="summary">
              <h3>{t("En resumen", "In short")}</h3>
              <ul className="ticks">
                <li>{t(
                  <>La fatiga visual digital es frecuente<Cite k="liu" />, suele ser pasajera<Cite k="sheppard" /> y no deja daño permanente<Cite k="aao" />.</>,
                  <>Digital eye strain is common<Cite k="liu" />, is usually temporary<Cite k="sheppard" /> and leaves no permanent damage<Cite k="aao" />.</>,
                )}</li>
                <li>{t(
                  <>Al leer parpadeamos menos, y en pantalla aumentan los parpadeos incompletos<Cite k="argiles" />.</>,
                  <>We blink less when reading, and on screen incomplete blinks increase<Cite k="argiles" />.</>,
                )}</li>
                <li>{t(
                  <>Las pausas en el trabajo de cerca están entre los remedios más estudiados<Cite k="pucker" />.</>,
                  <>Breaks during close work are among the best-studied remedies<Cite k="pucker" />.</>,
                )}</li>
                <li>{t(
                  <>Parar cada 10 minutos, o cuando cada uno quería, redujo la irritación ocular<Cite k="redondo" />.</>,
                  <>Stopping every 10 minutes, or whenever each person wanted, reduced eye irritation<Cite k="redondo" />.</>,
                )}</li>
              </ul>
            </div>
          </Chapter>

          <Chapter {...chapter(3)}>
            <ol className="refs">
              {REF_ORDER.map((k) => {
                const r = refText(k, lang);
                return (
                  <li key={k} id={`ref-${k}`}>
                    {r.full}{" "}
                    <a href={r.url} target="_blank" rel="noreferrer">{r.url.replace("https://", "")}</a>
                  </li>
                );
              })}
            </ol>
          </Chapter>
        </div>
      </div>
    </>
  );
}
