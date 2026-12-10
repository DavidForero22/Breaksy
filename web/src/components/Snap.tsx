import { useEffect, useRef, type ReactNode } from "react";

/**
 * Bloques de altura libre (tablas, código, diagramas): redondea su altura
 * a un múltiplo de la línea para que el texto siguiente vuelva a caer sobre el rayado.
 */
export function Snap({ children, className }: { children: ReactNode; className?: string }) {
  const outer = useRef<HTMLDivElement>(null);
  const inner = useRef<HTMLDivElement>(null);

  useEffect(() => {
    const o = outer.current, i = inner.current;
    if (!o || !i) return;
    const line = () => parseFloat(getComputedStyle(document.documentElement).getPropertyValue("--line")) || 32;
    const fit = () => {
      const l = line();
      o.style.height = `${Math.ceil(i.getBoundingClientRect().height / l) * l}px`;
    };
    fit();
    const ro = new ResizeObserver(fit);
    ro.observe(i);
    return () => ro.disconnect();
  }, []);

  return (
    <div ref={outer} className={["snap", className].filter(Boolean).join(" ")}>
      <div ref={inner}>{children}</div>
    </div>
  );
}
