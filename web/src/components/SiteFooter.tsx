import { Link } from "react-router-dom";
import { useContent } from "../content";
import { links } from "../lib/links";

/** El final de la hoja: línea de perforación y, debajo, la mesa. */
export function SiteFooter() {
  const t = useContent();

  return (
    <footer className="site-foot">
      <div className="perforation" aria-hidden="true" />
      <div className="foot-in">
        <Link className="wordmark" to="/">Breaksy</Link>
        <a href={links.repo}>{t.footer.code}</a>
        <Link to="/saber-mas#versiones">{t.footer.versions}</Link>
        <Link to="/docs">{t.footer.docs}</Link>
      </div>
    </footer>
  );
}
