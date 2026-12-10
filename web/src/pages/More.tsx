import { useEffect } from "react";
import { useLocation } from "react-router-dom";
import { Row } from "../components/Row";
import { useContent } from "../content";
import { getVersions } from "../lib/versions";
import { useTitle } from "../lib/useTitle";
import { links } from "../lib/links";

export function More() {
  const t = useContent();
  const m = t.more;
  useTitle(m.title);
  const { hash } = useLocation();
  const versions = getVersions(t.lang);
  const fmt = new Intl.DateTimeFormat(t.locale, { day: "numeric", month: "short", year: "numeric" });

  useEffect(() => {
    if (hash) document.getElementById(decodeURIComponent(hash.slice(1)))?.scrollIntoView();
  }, [hash]);

  return (
    <>
      <Row
        margin={
          <nav className="page-index" aria-label={t.nav.more}>
            <a href="#contexto">{m.sections.context}</a>
            <a href="#contribuir">{m.sections.contribute}</a>
            <a href="#versiones">{m.sections.versions}</a>
          </nav>
        }
      >
        <h1>{m.headline}</h1>
      </Row>

      <section id="contexto" aria-labelledby="h-problema">
        <Row>
          <h2 id="h-problema">{m.problemTitle}</h2>
          <p>{m.problem}</p>
        </Row>
        <Row margin={<span className="note">{m.ideaNote}</span>} inlineNote>
          <h2>{m.ideaTitle}</h2>
          <p>{m.idea}</p>
        </Row>
        <Row margin={<span className="note">{m.ruleNote}</span>} inlineNote>
          <h2>{m.ruleTitle}</h2>
          <p>{m.rule}</p>
        </Row>
      </section>

      <section id="contribuir" aria-labelledby="h-contribuir">
        <Row>
          <h2 id="h-contribuir">{m.contributeTitle}</h2>
          <p>{m.requirements}</p>
          <pre className="code-block"><code>{`git clone ${links.repo}.git
cd Breaksy
dotnet run --project src/Breaksy.csproj`}</code></pre>
          <ol className="after-code">
            {m.steps.map((s, i) => <li key={i}>{s}</li>)}
          </ol>
        </Row>
        <Row margin={<span className="note">{m.docsNote}</span>}>
          <p>{m.readFirst}</p>
        </Row>
      </section>

      <section id="versiones" aria-labelledby="h-versiones">
        <Row>
          <h2 id="h-versiones">{m.versionsTitle}</h2>
        </Row>
        {versions.map((v, i) => (
          <Row key={v.version} margin={<time className="tnum" dateTime={v.date.toISOString().slice(0, 10)}>{fmt.format(v.date)}</time>}>
            <h3 className="ver">
              v{v.version}
              {i === 0 ? <small>{m.latest}</small> : null}
              <span className="inline-note ver-date">{fmt.format(v.date)}</span>
            </h3>
            <ul>{v.changes.map((c) => <li key={c}>{c}</li>)}</ul>
          </Row>
        ))}
      </section>
    </>
  );
}
