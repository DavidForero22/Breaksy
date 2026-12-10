import type { ReactNode } from "react";

/** Subrayado a mano en rojo: solo para la palabra clave de un titular. */
export function Underline({ children }: { children: ReactNode }) {
  return (
    <span className="u">
      {children}
      <svg viewBox="0 0 100 10" preserveAspectRatio="none" aria-hidden="true">
        <path d="M1 6c20-4 40 3 60-1s30 2 38-1" />
      </svg>
    </span>
  );
}
