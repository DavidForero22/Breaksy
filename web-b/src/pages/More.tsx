import { Link } from "react-router-dom";
import { Download } from "../components/Download";
import { Horizon } from "../components/Horizon";
import { Icon } from "../components/Icon";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";
import { formatDate, getVersions } from "../lib/versions";

export function More() {
  useTitle("Saber más · Breaksy");
  const versions = getVersions();
  return (
    <>
      <section className="page-hero" aria-labelledby="sm-title">
        <div className="wrap">
          <div className="window window-band" aria-hidden="true"><Horizon className="window-far" height={120} base={56} fit="stretch" drawIn /></div>
          <h1 id="sm-title">Saber más.</h1>
          <p className="lead">De dónde viene Breaksy, qué necesita, cómo echar una mano y qué ha cambiado en cada versión.</p>
          <nav className="toc" aria-label="En esta página">
            <a href="#contexto">De dónde viene</a>
            <a href="#requisitos">Requisitos</a>
            <a href="#contribuir">Contribuir</a>
            <a href="#versiones">Versiones</a>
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

      <section className="section" id="requisitos" aria-labelledby="req-title">
        <div className="wrap">
          <div className="section-head">
            <h2 id="req-title">Requisitos</h2>
            <p className="muted">Windows 10 u 11. Nada más para usarlo.</p>
          </div>
          <Download />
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
            <li><a href={docsLinks.customization}>Guía de personalización<Icon name="external" /></a></li>
            <li><a href={docsLinks.levels}>Niveles de interrupción<Icon name="external" /></a></li>
            <li><a href={docsLinks.index}>Toda la documentación<Icon name="external" /></a></li>
          </ul>
        </div>
      </section>

      <section className="section" id="versiones" aria-labelledby="ver-title">
        <div className="wrap">
          <h2 id="ver-title">Historial de versiones</h2>
          <ol className="versions">
            {versions.map((v, i) => (
              <li key={v.version}>
                <div className="version-head">
                  <b className="num">v{v.version}</b>
                  <time className="muted" dateTime={v.date.toISOString().slice(0, 10)}>{formatDate(v.date)}</time>
                  {i === 0 && <span className="tag">La última</span>}
                </div>
                <ul>{v.changes.map((c) => <li key={c}>{c}</li>)}</ul>
              </li>
            ))}
          </ol>
          <p className="more-link"><Link to="/">Volver al inicio<Icon name="arrow" /></Link></p>
        </div>
      </section>
    </>
  );
}
