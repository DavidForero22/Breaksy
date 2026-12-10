import { Link } from "react-router-dom";
import { Row } from "../components/Row";
import { useContent } from "../content";
import { characterSrc } from "../lib/character";
import { useTitle } from "../lib/useTitle";

export function NotFound() {
  const t = useContent();
  useTitle(t.notFound.title);
  return (
    <Row className="lost" margin={<span className="note">404</span>}>
      <h1>{t.notFound.title.split(" · ")[0]}</h1>
      <img className="char" src={characterSrc("paused")} alt="" width={128} height={128} />
      <p style={{ marginTop: "var(--line)" }}>{t.notFound.text}</p>
      <p><Link className="strong-link" to="/">{t.notFound.back}</Link></p>
    </Row>
  );
}
