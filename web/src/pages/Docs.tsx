import { useEffect, useRef, useState } from "react";
import { Link, NavLink, useLocation, useParams } from "react-router-dom";
import { Icon } from "../components/Icon";
import { Markdown } from "../components/Markdown";
import { useContent } from "../content";
import { docs, findDoc, loadDoc, type DocEntry } from "../docs/registry";
import { links } from "../lib/links";
import { useTitle } from "../lib/useTitle";
import { NotFound } from "./NotFound";

interface TocItem { id: string; text: string }

function DocIndex({ current }: { current: DocEntry }) {
  const t = useContent();
  const groups: DocEntry["group"][] = ["use", "develop"];
  return (
    <nav className="doc-index" aria-label={t.docs.index}>
      {groups.map((g) => (
        <div key={g}>
          <p className="grp">{t.docs.groups[g]}</p>
          <ul>
            {docs.filter((d) => d.group === g).map((d) => (
              <li key={d.slug}>
                <NavLink to={`/docs/${d.slug}`} aria-current={d === current ? "page" : undefined}>
                  {d.title[t.lang]}
                </NavLink>
              </li>
            ))}
          </ul>
        </div>
      ))}
    </nav>
  );
}

export function Docs() {
  const t = useContent();
  const { slug } = useParams();
  const { hash } = useLocation();
  const doc = findDoc(slug);
  const [source, setSource] = useState<string | null>(null);
  const [failed, setFailed] = useState(false);
  const [toc, setToc] = useState<TocItem[]>([]);
  const [active, setActive] = useState<string>("");
  const body = useRef<HTMLDivElement>(null);

  useTitle(doc ? `${doc.title[t.lang]} · ${t.docs.title} · Breaksy` : t.notFound.title);

  useEffect(() => {
    if (!doc) return;
    let alive = true;
    setSource(null);
    setFailed(false);
    loadDoc(doc, t.lang)
      .then((md) => alive && setSource(md))
      .catch(() => alive && setFailed(true));
    return () => { alive = false; };
  }, [doc, t.lang]);

  // Índice "En esta página" a partir de los h2 ya pintados.
  useEffect(() => {
    if (!source || !body.current) return;
    const hs = Array.from(body.current.querySelectorAll<HTMLHeadingElement>(".prose h2[id]"));
    setToc(hs.map((h) => ({ id: h.id, text: h.textContent ?? "" })));
    setActive(hs[0]?.id ?? "");

    const io = new IntersectionObserver(
      (entries) => {
        const visible = entries.filter((e) => e.isIntersecting).sort((a, b) => a.boundingClientRect.top - b.boundingClientRect.top);
        if (visible[0]) setActive((visible[0].target as HTMLElement).id);
      },
      { rootMargin: "0px 0px -70% 0px" },
    );
    hs.forEach((h) => io.observe(h));
    return () => io.disconnect();
  }, [source]);

  // Las anclas (#seccion) se resuelven cuando el documento ya está pintado.
  useEffect(() => {
    if (!source) return;
    if (hash) document.getElementById(decodeURIComponent(hash.slice(1)))?.scrollIntoView();
  }, [source, hash]);

  if (!doc) return <NotFound />;

  const i = docs.indexOf(doc);
  const prev = docs[i - 1];
  const next = docs[i + 1];

  return (
    <div className="row docs-row" ref={body}>
      <div className="m"><DocIndex current={doc} /></div>
      <div className="c">
        <details className="doc-index-mobile">
          <summary><span>{t.docs.index}:</span> {doc.title[t.lang]}<Icon name="menu" /></summary>
          <DocIndex current={doc} />
        </details>

        {failed ? <p>{t.docs.loadError}</p> : null}
        {source ? <Markdown source={source} /> : <div className="doc-loading" aria-busy="true" />}

        <nav className="pn" aria-label={t.docs.index}>
          {prev ? (
            <Link to={`/docs/${prev.slug}`}><small>{t.docs.prev}</small>{prev.title[t.lang]}</Link>
          ) : <span />}
          {next ? (
            <Link className="next" to={`/docs/${next.slug}`}><small>{t.docs.next}</small>{next.title[t.lang]}</Link>
          ) : <span />}
        </nav>
        <p className="edit">
          <a href={`${links.repo}/blob/master/docs/${t.lang}/${doc.file}.md`}>{t.docs.edit}</a>
        </p>
      </div>
      <aside className="r">
        {toc.length > 0 ? (
          <nav className="toc" aria-label={t.docs.onThisPage}>
            <p className="toc-title">{t.docs.onThisPage}</p>
            <ul>
              {toc.map((h) => (
                <li key={h.id}>
                  <a href={`#${h.id}`} aria-current={active === h.id ? "true" : undefined}>{h.text}</a>
                </li>
              ))}
            </ul>
          </nav>
        ) : null}
      </aside>
    </div>
  );
}
