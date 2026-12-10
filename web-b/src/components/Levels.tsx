import { useState } from "react";

const LEVELS = [
  { name: "Ligero", text: "Te avisa y suena, pero nunca bloquea.", kbd: "Teclado libre" },
  { name: "Intermedio", text: "El de serie. Bloquea el teclado en los bloqueos y durante el descanso.", kbd: "Teclado bloqueado · el ratón sigue libre" },
  { name: "Estricto", text: "Como el intermedio y, además, un aviso grande en el centro de la pantalla.", kbd: "Teclado bloqueado y aviso central · el ratón sigue libre" },
];

export function Levels() {
  const [i, setI] = useState(1);
  return (
    <div className="levels">
      <div className="seg" role="group" aria-label="Nivel de interrupción">
        {LEVELS.map((l, j) => (
          <button key={l.name} type="button" aria-pressed={i === j} onClick={() => setI(j)}>{l.name}</button>
        ))}
      </div>
      <p className="levels-out" aria-live="polite">
        {LEVELS[i].text} <span className="muted">{LEVELS[i].kbd}.</span>
      </p>
    </div>
  );
}
