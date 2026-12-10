import { memo, useMemo, type ReactNode } from "react";
import ReactMarkdown, { type Components } from "react-markdown";
import { Link } from "react-router-dom";
import rehypeSlug from "rehype-slug";
import remarkGfm from "remark-gfm";
import { useContent } from "../content";
import { resolveDocLink } from "../docs/registry";
import { Mermaid } from "./Mermaid";
import { Snap } from "./Snap";

interface HastText { type: "text"; value: string }
interface HastEl { type: "element"; tagName: string; properties?: { className?: string[] }; children: (HastEl | HastText)[] }

function textOf(n: HastEl | HastText): string {
  return n.type === "text" ? n.value : n.children.map(textOf).join("");
}

/**
 * Memorizado: si el componente padre se vuelve a pintar (p. ej. al cambiar la sección activa)
 * los bloques no se desmontan, y los diagramas no se vuelven a dibujar.
 */
export const Markdown = memo(function Markdown({ source }: { source: string }) {
  const t = useContent();

  const components = useMemo<Components>(() => ({
    a({ href = "", children }) {
      const r = resolveDocLink(href, t.lang);
      return r.internal ? <Link to={r.href}>{children}</Link> : <a href={r.href}>{children}</a>;
    },
    pre({ node, children }) {
      const code = (node as unknown as HastEl | undefined)?.children?.[0];
      if (code && code.type === "element" && code.properties?.className?.includes("language-mermaid")) {
        return <Mermaid chart={textOf(code)} />;
      }
      return <Snap><pre>{children}</pre></Snap>;
    },
    table({ children }) {
      return <Snap className="table-wrap"><table>{children}</table></Snap>;
    },
    blockquote({ children }: { children?: ReactNode }) {
      return <Snap className="aside-note"><blockquote>{children}</blockquote></Snap>;
    },
  }), [t.lang]);

  return (
    <div className="prose">
      <ReactMarkdown remarkPlugins={[remarkGfm]} rehypePlugins={[rehypeSlug]} components={components}>
        {source}
      </ReactMarkdown>
    </div>
  );
});
