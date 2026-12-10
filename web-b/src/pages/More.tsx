import { Link } from "react-router-dom";
import { Cite } from "../components/Cite";
import { Horizon } from "../components/Horizon";
import { Icon } from "../components/Icon";
import { REF_ORDER, REFS, type RefKey } from "../content/refs";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";

const PROBLEMS = [
  {
    id: "ojos-secos",
    name: "Ojos secos",
    what: <>Al mirar una pantalla parpadeamos menos, unas 5–7 veces por minuto en lugar de unas 15<Cite k="aao" />, y muchos parpadeos se quedan a medias. Esos parpadeos incompletos se han relacionado con más molestias<Cite k="portello" />.</>,
    feel: "Escozor, arenilla, ojos rojos o llorosos.",
    help: <>Parpadear del todo de vez en cuando y hacer pausas. Ojo: en un estudio, parpadear más a menudo por sí solo no redujo los síntomas<Cite k="portello" />.</>,
  },
  {
    id: "enfoque",
    name: "Enfoque cansado",
    what: <>Mirar de cerca mantiene en tensión el enfoque y la coordinación de los dos ojos. Las molestias de enfoque son una familia distinta de las de sequedad<Cite k="sheppard" />.</>,
    feel: "Visión borrosa al levantar la vista, pesadez, dolor de cabeza.",
    help: <>Mirar lejos un rato. Es justo lo que pide la regla 20-20-20.</>,
  },
  {
    id: "cuello",
    name: "Cuello y hombros",
    what: <>Usar el ordenador o el ratón más de 4 horas al día se asocia a más molestias de brazo, cuello y hombro<Cite k="rijal" />. Las revisiones sobre fatiga visual digital también las incluyen entre sus síntomas<Cite k="pucker" />.</>,
    feel: "Rigidez, carga en la nuca y los hombros.",
    help: <>Mirar lejos no lo arregla. Ayudan la postura y moverse: la pantalla a un brazo de distancia y un poco por debajo de los ojos<Cite k="aao" />.</>,
  },
  {
    id: "sentado",
    name: "Demasiado sentado",
    what: <>La OMS recomienda reducir el tiempo sentado, aunque la evidencia no permite fijar un límite<Cite k="who" />.</>,
    feel: "No siempre se nota en el momento.",
    help: <>Levantarse. Las pausas cortas y frecuentes redujeron el tiempo sentado en algunos estudios<Cite k="shrestha" />, y los avisos en el ordenador también, aunque poco<Cite k="leppe" />.</>,
  },
];

const STUDIES: { k: RefKey; title: string }[] = [
  { k: "talens", title: "Recordatorios 20-20-20 durante dos semanas" },
  { k: "johnson", title: "Pausas de 20 segundos a distintos intervalos" },
  { k: "redondo", title: "Ninguna pausa, una, varias o a demanda" },
];

export function More() {
  useTitle("Saber más · Breaksy");
  return (
    <>
      <section className="page-hero" aria-labelledby="pr-title">
        <div className="wrap">
          <div className="window window-band" aria-hidden="true"><Horizon className="window-far" height={120} base={56} fit="stretch" drawIn /></div>
          <h1 id="pr-title">Saber más.</h1>
          <p className="lead">
            De dónde viene Breaksy, qué se sabe de la vista y las pausas, lo que no, y cómo echar una mano.
            Toca cualquier número para ver de dónde sale cada dato.
          </p>
          <nav className="toc" aria-label="En esta página">
            <a href="#contexto">De dónde viene</a>
            <a href="#molestias">Cuatro molestias</a>
            <a href="#regla">La regla 20-20-20</a>
            <a href="#estudios">Los estudios</a>
            <a href="#breaksy">Dónde encaja Breaksy</a>
            <a href="#contribuir">Contribuir</a>
            <a href="#referencias">Referencias</a>
          </nav>
        </div>
      </section>

      <section className="section" id="contexto" aria-labelledby="ctx-title">
        <div className="wrap">
          <h2 id="ctx-title" className="visually-hidden">De dónde viene</h2>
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
        </div>
      </section>

      <section className="section" id="molestias" aria-labelledby="molestias-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="molestias-title">Cuatro molestias distintas</h2>
            <p className="muted">
              Se suelen meter en el mismo saco, pero tienen causas distintas y no se alivian igual. Las dos
              primeras son fatiga visual: molesta, pero no daña la vista de forma permanente<Cite k="aao" />.
            </p>
          </div>
          <div className="problems">
            {PROBLEMS.map((p) => (
              <article key={p.id} id={p.id} className="problem">
                <h3>{p.name}</h3>
                <dl>
                  <div><dt>Qué pasa</dt><dd>{p.what}</dd></div>
                  <div><dt>Cómo se nota</dt><dd>{p.feel}</dd></div>
                  <div><dt>Qué ayuda</dt><dd>{p.help}</dd></div>
                </dl>
              </article>
            ))}
          </div>
        </div>
      </section>

      <section className="section" id="regla" aria-labelledby="regla-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="regla-title">La regla 20-20-20</h2>
            <p>
              Cada <b>20 minutos</b>, mirar algo a <b>20 pies</b> (unos 6 metros) durante <b>20 segundos</b>.
              Es fácil de recordar, pero es una regla práctica, no una dosis medida: un estudio que puso a
              prueba esos números no encontró efecto con pausas de 20 segundos<Cite k="johnson" />.
            </p>
          </div>
        </div>
      </section>

      <section className="section" id="estudios" aria-labelledby="estudios-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="estudios-title">Lo que dicen los estudios</h2>
            <p className="muted">Tres experimentos recientes sobre pausas. Pequeños, con resultados que no siempre coinciden.</p>
          </div>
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
              <ul className="ticks">
                <li>Cuál es el intervalo ideal entre pausas, ni si existe uno igual para todos<Cite k="redondo" />.</li>
                <li>Cuánto debe durar cada pausa: las de 20 segundos no siempre funcionaron<Cite k="johnson" />.</li>
                <li>Si la mejora dura: en un estudio desapareció una semana después de dejar los recordatorios<Cite k="talens" />.</li>
              </ul>
            </div>
          </div>
        </div>
      </section>

      <section className="section" id="breaksy" aria-labelledby="breaksy-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="breaksy-title">Dónde encaja Breaksy</h2>
            <p className="muted">Breaksy es un recordatorio que insiste. No es un tratamiento.</p>
          </div>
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
        </div>
      </section>

      <section className="section" id="contribuir" aria-labelledby="con-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="con-title">Contribuir</h2>
            <p className="muted">
              El código está en GitHub. Para compilarlo necesitas Windows 10 u 11 y el <a href={links.dotnet}>SDK de .NET 8</a>.
            </p>
          </div>
          <ol className="steps">
            <li><b className="num">1</b><span>Abre un <a href={links.issues}>issue</a> contando qué quieres cambiar.</span></li>
            <li><b className="num">2</b><span>Haz un fork y trabaja en una rama propia.</span></li>
            <li><b className="num">3</b><span>Abre un pull request que enlace el issue.</span></li>
          </ol>
          <p className="more-link">
            Antes de tocar código, lee <a href={docsLinks.localDev}>Desarrollo local</a> y <a href={docsLinks.architecture}>Arquitectura</a>.
          </p>
          <ul className="doc-links">
            <li><a href={docsLinks.userGuide}>Guía de usuario<Icon name="external" /></a></li>
            <li><a href={docsLinks.levels}>Niveles de interrupción<Icon name="external" /></a></li>
            <li><a href={docsLinks.index}>Toda la documentación<Icon name="external" /></a></li>
          </ul>
        </div>
      </section>

      <section className="section" id="referencias" aria-labelledby="ref-title">
        <div className="wrap">
          <h2 id="ref-title">Referencias</h2>
          <ol className="refs">
            {REF_ORDER.map((k) => (
              <li key={k} id={`ref-${k}`}>
                {REFS[k].full}{" "}
                <a href={REFS[k].url} target="_blank" rel="noreferrer">{REFS[k].url.replace("https://", "")}</a>
              </li>
            ))}
          </ol>
        </div>
      </section>
    </>
  );
}
