import { useEffect, useId, useState } from "react";
import { usePrefs } from "../app/prefs";
import { useContent } from "../content";
import { Snap } from "./Snap";

/** Diagramas mermaid de los .md, dibujados con los colores de la libreta. */
export function Mermaid({ chart }: { chart: string }) {
  const { resolvedTheme } = usePrefs();
  const t = useContent();
  const id = "mmd" + useId().replace(/[^a-zA-Z0-9]/g, "");
  const [svg, setSvg] = useState<string>("");
  const [failed, setFailed] = useState(false);

  useEffect(() => {
    let alive = true;
    (async () => {
      try {
        const { default: mermaid } = await import("mermaid");
        const css = getComputedStyle(document.documentElement);
        const v = (n: string) => css.getPropertyValue(n).trim();
        mermaid.initialize({
          startOnLoad: false,
          theme: "base",
          fontFamily: v("--font-body"),
          themeVariables: {
            darkMode: resolvedTheme === "dark",
            background: v("--paper"),
            primaryColor: v("--paper"),
            primaryBorderColor: v("--ink"),
            primaryTextColor: v("--ink"),
            secondaryColor: v("--paper-2"),
            tertiaryColor: v("--paper-2"),
            lineColor: v("--ink"),
            textColor: v("--ink"),
            edgeLabelBackground: v("--paper"),
            fontSize: "15px",
          },
        });
        const out = await mermaid.render(`${id}-${resolvedTheme}`, chart);
        if (alive) { setSvg(out.svg); setFailed(false); }
      } catch {
        if (alive) setFailed(true);
      }
    })();
    return () => { alive = false; };
  }, [chart, id, resolvedTheme]);

  if (failed) return <p className="meta">{t.docs.diagramError}</p>;
  return (
    <Snap className="diagram">
      <figure className="mermaid" dangerouslySetInnerHTML={{ __html: svg }} />
    </Snap>
  );
}
