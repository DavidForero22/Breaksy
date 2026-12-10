import { Link } from "react-router-dom";
import { Character } from "../components/Character";
import { Horizon } from "../components/Horizon";
import { Icon } from "../components/Icon";
import { useTitle } from "../lib/useTitle";

export function NotFound() {
  useTitle("Página no encontrada · Breaksy");
  return (
    <section className="page-hero not-found" aria-labelledby="nf-title">
      <div className="wrap nf-row">
        <div className="window window-band" aria-hidden="true"><Horizon className="window-far" height={120} base={56} fit="stretch" /></div>
        <div>
          <h1 id="nf-title">Aquí no hay nada.<br /><span className="muted">Mira más lejos.</span></h1>
          <p className="lead">Esta página no existe o se ha movido.</p>
          <p className="hero-actions"><Link className="btn btn-p" to="/"><Icon name="arrowLeft" />Volver al inicio</Link></p>
        </div>
        <Character state="waiting" className="nf-cat" decorative />
      </div>
    </section>
  );
}
