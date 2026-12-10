import { Link } from "react-router-dom";
import { DownloadActions, DownloadButton } from "../components/Download";
import { Row } from "../components/Row";
import { useContent } from "../content";
import { characterSrc } from "../lib/character";
import { useTitle } from "../lib/useTitle";

export function Home() {
  const t = useContent();
  const h = t.home;
  useTitle(h.title);

  return (
    <>
      <Row>
        <h1>{h.headline}</h1>
        <p className="lead">{h.lead}</p>
      </Row>
      <Row margin={<span className="note">{t.download.smartscreen}</span>}>
        <DownloadActions />
        <p className="inline-note">{t.download.smartscreenNote}</p>
      </Row>

      <Row as="section">
        <h2>{h.cycleTitle}</h2>
        <p>{h.cycleIntro}</p>
      </Row>
      <ol className="steps" aria-label={typeof h.cycleTitle === "string" ? h.cycleTitle : undefined}>
        {h.steps.map((s) => (
          <li key={s.time} className="row step-row">
            <div className="m tnum">{s.time}</div>
            <div className="c">
              <div className="step">
                <p>
                  <span className="inline-note">{s.time}</span>
                  <strong>{s.title}</strong> {s.text}
                </p>
                <img className="char" src={characterSrc(s.image)} alt={s.alt} width={96} height={96} loading="lazy" />
              </div>
            </div>
          </li>
        ))}
      </ol>

      <Row as="section">
        <h2>{h.levelsTitle}</h2>
        <dl className="levels">
          {h.levels.map((l) => (
            <div key={l.name}>
              <dt>{l.name}{l.note ? <span className="pick">{l.note}</span> : null}</dt>
              <dd>{l.text}</dd>
            </div>
          ))}
        </dl>
      </Row>

      <Row as="section" margin={<span className="note">{h.customNote}</span>} inlineNote>
        <h2>{h.customTitle}</h2>
        <p>{h.customText}</p>
        <div className="actions">
          <DownloadButton />
          <Link className="strong-link" to="/docs/guia-de-usuario">{h.readGuide}</Link>
        </div>
      </Row>
    </>
  );
}
