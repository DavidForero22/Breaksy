import { useEffect, useRef, useState } from "react";
import { Character } from "./Character";
import { Horizon } from "./Horizon";
import { STATE_LABEL, type AppState } from "../lib/characters";
import { MOMENTS, playMoment, type Moment } from "../lib/sound";

// Los primeros dibujos de la aplicación, antes del gato. Se leen del repositorio.
import bocetoAwaken from "../../../assets/character/fallback/awaken.png";
import bocetoWarning from "../../../assets/character/fallback/warning.png";
import bocetoBlocked from "../../../assets/character/fallback/blocked_2.png";
import bocetoSleeping from "../../../assets/character/fallback/sleeping.png";

type Example = "gato" | "boceto";
const EXAMPLES: [Example, string][] = [["gato", "Gato"], ["boceto", "Boceto"]];
const BOCETO: Partial<Record<AppState, string>> = {
  idle: bocetoAwaken,
  warning: bocetoWarning,
  blocked_1: bocetoBlocked,
  sleeping: bocetoSleeping,
};
const SHOWN: AppState[] = ["idle", "warning", "blocked_1", "sleeping"];
const OK = ["image/png", "image/jpeg", "image/gif"];

export function Personalize() {
  const [example, setExample] = useState<Example>("gato");
  const [image, setImage] = useState<string | null>(null);
  const [fileName, setFileName] = useState("");
  const [error, setError] = useState("");
  const [state, setState] = useState<AppState>("idle");
  const [playing, setPlaying] = useState<Moment | null>(null);
  const input = useRef<HTMLInputElement>(null);

  // La imagen se lee en este navegador con una URL local: no se sube a ningún sitio.
  useEffect(() => () => { if (image) URL.revokeObjectURL(image); }, [image]);

  const onFile = (f: File | undefined) => {
    if (!f) return;
    if (!OK.includes(f.type)) { setError("Ese archivo no vale: Breaksy usa PNG, JPG o GIF."); return; }
    setError("");
    setFileName(f.name);
    setImage(URL.createObjectURL(f));
  };

  const clearImage = () => {
    setImage(null);
    setFileName("");
    if (input.current) input.current.value = "";
  };

  // Lo que se ve en cada estado: tu imagen, el boceto o el gato dibujado.
  const shownImage = (s: AppState) => image ?? (example === "boceto" ? BOCETO[s] ?? null : null);
  const imageName = image ? "Tu imagen" : "Boceto";

  const play = (m: Moment) => {
    setPlaying(m);
    const ms = playMoment(image ? "imagen" : example, m);
    window.setTimeout(() => setPlaying((p) => (p === m ? null : p)), ms + 60);
  };

  return (
    <div className="custom">
      <div className="sill">
        <Horizon height={300} base={150} />
        <div className="sill-ledge" />
        <Character className="sill-who" state={state} image={shownImage(state)} imageName={imageName} />
      </div>

      <div className="custom-side">
        <div className="seg" role="group" aria-label="Personaje de ejemplo">
          {EXAMPLES.map(([k, name]) => (
            <button key={k} type="button" aria-pressed={!image && example === k} onClick={() => { clearImage(); setExample(k); }}>{name}</button>
          ))}
        </div>

        <div className="file">
          <input
            ref={input}
            id="tu-imagen"
            className="visually-hidden"
            type="file"
            accept="image/png,image/jpeg,image/gif"
            onChange={(e) => onFile(e.target.files?.[0])}
          />
          <label htmlFor="tu-imagen" className="btn btn-s">Prueba con tu imagen</label>
          {image
            ? <p className="file-note">{fileName} · <button type="button" className="link-btn" onClick={clearImage}>Quitar</button></p>
            : <p className="file-note muted">PNG, JPG o GIF. Se queda en tu navegador: no se sube nada.</p>}
          {error && <p className="file-error" role="alert">{error}</p>}
        </div>

        <div className="states" role="group" aria-label="Ver un estado">
          {SHOWN.map((s) => (
            <button key={s} type="button" className="state" aria-pressed={state === s} onClick={() => setState(s)}>
              <Character state={s} image={shownImage(s)} decorative />
              <span>{STATE_LABEL[s]}</span>
            </button>
          ))}
        </div>

        <p className="sounds-title">Y lo que suena en cada momento:</p>
        <div className="sounds">
          {MOMENTS.map(([m, label]) => (
            <button key={m} type="button" className="snd" data-playing={playing === m || undefined} onClick={() => play(m)}>
              <svg viewBox="0 0 16 16" aria-hidden="true"><path d="M4 2.5v11l9-5.5z" fill="currentColor" /></svg>
              {label}
            </button>
          ))}
        </div>
        <p className="muted small">Sonidos de ejemplo hechos en tu navegador. En la aplicación pones los tuyos.</p>
      </div>
    </div>
  );
}
