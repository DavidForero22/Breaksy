import { Link } from "react-router-dom";
import { Cite } from "../components/Cite";
import { Download } from "../components/Download";
import { Horizon, HorizonRule } from "../components/Horizon";
import { Icon } from "../components/Icon";
import { Levels } from "../components/Levels";
import { Personalize } from "../components/Personalize";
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
              <a className="btn btn-p btn-lg" href={links.installer}><Icon name="download" />Descargar para Windows</a>
              <Link className="btn btn-s btn-lg" to="/por-que-descansar">Por qué descansar</Link>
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
              <p className="fix">Ayuda: parpadear y hacer pausas.</p>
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
              <p>La OMS recomienda pasar menos tiempo sentado, aunque no fija un límite<Cite k="who" />.</p>
              <p className="fix">Ayuda: levantarse.</p>
            </div>
          </div>
          <p className="quote">
            La fatiga visual no daña la vista de forma permanente<Cite k="aao" />. Pero molesta, y parte
            de ella se alivia con algo tan simple como apartar la mirada.
          </p>
          <p className="more-link"><Link to="/por-que-descansar">Leer todo sobre la vista y las pausas<Icon name="arrow" /></Link></p>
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
            <h3>Tú decides cuánto insiste</h3>
            <Levels />
          </div>
        </div>
      </section>

      {/* Tu ventana */}
      <section className="section" id="personalizar" aria-labelledby="custom-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="custom-title">En tu ventana, quien tú quieras.</h2>
            <p className="muted">
              Cada estado lleva la imagen y el sonido que elijas: hasta 30 archivos por lista, y si pones
              varios, sale uno al azar. Desde el editor de la aplicación o copiando archivos en una carpeta.
            </p>
          </div>
          <Personalize />
        </div>
      </section>

      {/* Cierre */}
      <section className="section closing" id="descargar" aria-labelledby="cierre-title">
        <div className="wrap">
          <div className="window window-band" aria-hidden="true"><Horizon className="window-far" height={120} base={56} fit="stretch" /></div>
          <h2 id="cierre-title">Veinte minutos.<br /><span className="muted">Luego, mira lejos.</span></h2>
          <Download />
        </div>
      </section>
    </>
  );
}
