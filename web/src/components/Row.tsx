import type { ReactNode } from "react";

interface RowProps {
  /** Lo que se escribe en el margen (nota a mano, hora, fecha...). */
  margin?: ReactNode;
  /** Repite la nota del margen dentro del texto cuando el margen no cabe (móvil). */
  inlineNote?: boolean;
  /** Columna derecha (solo en documentación). */
  right?: ReactNode;
  wide?: boolean;
  className?: string;
  marginClassName?: string;
  id?: string;
  as?: "div" | "section" | "footer" | "header";
  children?: ReactNode;
}

/** Una fila de la libreta: margen a la izquierda de la línea roja, texto a la derecha. */
export function Row({ margin, inlineNote, right, wide, className, marginClassName, id, as: Tag = "div", children }: RowProps) {
  return (
    <Tag className={["row", className].filter(Boolean).join(" ")} id={id}>
      <div className={["m", marginClassName].filter(Boolean).join(" ")}>{margin}</div>
      <div className={wide ? "c wide" : "c"}>
        {children}
        {inlineNote && margin ? <p className="inline-note">{margin}</p> : null}
      </div>
      {right !== undefined ? <div className="r">{right}</div> : null}
    </Tag>
  );
}
