import { useEffect, useRef, useState } from "react";
import { Horizon } from "./Horizon";
import { useReducedMotion } from "../lib/useReducedMotion";

// El gesto de la marca: el primer plano se desenfoca y el horizonte se aclara.
// Solo ocurre cuando el visitante lo pide. La línea del horizonte es la cuenta atrás.

const SECONDS = 20;

export function FocusDemo({ text }: { text: string }) {
  const reduced = useReducedMotion();
  const [left, setLeft] = useState<number | null>(null);
  const [msg, setMsg] = useState("La línea del horizonte también es la cuenta atrás.");
  const line = useRef<SVGLineElement>(null);
  const anim = useRef<Animation | null>(null);
  const tick = useRef<number | undefined>(undefined);
  const running = left !== null;

  const stop = (m: string) => {
    window.clearInterval(tick.current);
    anim.current?.cancel();
    anim.current = null;
    setLeft(null);
    setMsg(m);
  };

  useEffect(() => () => { window.clearInterval(tick.current); anim.current?.cancel(); }, []);

  const start = () => {
    if (running) { stop("Puedes volver a probar cuando quieras."); return; }
    setLeft(SECONDS);
    setMsg("");
    if (!reduced && line.current?.animate) {
      anim.current = line.current.animate(
        [{ transform: "scaleX(0)" }, { transform: "scaleX(1)" }],
        { duration: SECONDS * 1000, easing: "linear", fill: "forwards" },
      );
    }
    let s = SECONDS;
    tick.current = window.setInterval(() => {
      s -= 1;
      if (s <= 0) stop("Listo. ¿Notas cómo vuelve el foco a lo de cerca?");
      else setLeft(s);
    }, 1000);
  };

  return (
    <div className="focus">
      <div className="focus-stage" data-focus={running ? "far" : "near"}>
        <div className="focus-far"><Horizon lineRef={line} /></div>
        <span className="focus-dist" aria-hidden="true">≈ 6 m</span>
        <div className="focus-near">
          <p>{text}</p>
          <div className="bar" style={{ width: "92%" }} />
          <div className="bar" style={{ width: "74%" }} />
          <div className="bar" style={{ width: "83%" }} />
        </div>
      </div>
      <div className="focus-controls">
        <button className="btn btn-p" type="button" onClick={start} aria-pressed={running}>
          {running ? "Parar" : `Mirar lejos ${SECONDS} segundos`}
        </button>
        <p className="focus-timer num" aria-live="polite">{running ? `Quedan ${left} s` : msg}</p>
      </div>
    </div>
  );
}
