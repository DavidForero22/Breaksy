// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { useCallback, useEffect, useLayoutEffect, useRef, useState, type KeyboardEvent } from "react";
import { characterInner } from "../lib/characters";
import { useT } from "../lib/i18n";
import { useReducedMotion } from "../lib/useReducedMotion";

// «Tú decides cuánto insiste»: un escritorio dibujado al que cada nivel le suma
// una pieza (diálogo → teclado bloqueado → cartel central). Cada nivel contiene
// al anterior, y eso es lo que se ve: la línea ámbar se rellena y las piezas se acumulan.

const LEVELS = [
  {
    es: { name: "Ligero", sub: "Un aviso, nada más.", text: "Te avisa de que se acabó el tiempo, pero te permite seguir trabajando.", kbd: "Teclado libre" },
    en: { name: "Light", sub: "A notice, nothing more.", text: "It tells you time is up, but lets you keep working.", kbd: "Keyboard free" },
  },
  {
    es: { name: "Intermedio", sub: "Suma el bloqueo del teclado.", text: "El de serie. Bloquea el teclado para impedir que continúes trabajando.", kbd: "Teclado bloqueado · el ratón sigue libre" },
    en: { name: "Intermediate", sub: "Adds the keyboard lock.", text: "The default. It locks the keyboard so you cannot keep working.", kbd: "Keyboard locked · mouse still free" },
    std: true,
  },
  {
    es: { name: "Estricto", sub: "Suma una ventana en el centro de la pantalla.", text: "Te avisa, te anula el teclado y te pone una ventana de aviso que no puedes cerrar. La opción más estricta.", kbd: "Teclado bloqueado y aviso central · el ratón sigue libre" },
    en: { name: "Strict", sub: "Adds a window in the middle of the screen.", text: "It warns you, disables your keyboard and shows a notice window you cannot close. The strictest option.", kbd: "Keyboard locked and central notice · mouse still free" },
  },
] as const;

/* ── Glifos ─────────────────────────────────────────────────────────── */
const GLYPHS = [
  <>
    <path d="M5 4.5h14A1.5 1.5 0 0 1 20.5 6v9a1.5 1.5 0 0 1-1.5 1.5h-6.5L8.5 20v-3.5H5A1.5 1.5 0 0 1 3.5 15V6A1.5 1.5 0 0 1 5 4.5z" />
    <path d="M7.5 9h9M7.5 12h5.5" />
  </>,
  <>
    <rect x="2.5" y="8" width="19" height="11" rx="2" />
    <path d="M6.5 12h.01M10 12h.01M14 12h.01M17.5 12h.01M7 15.5h10" />
    <path className="lv-gl-x" d="M5 4.5l14 16M19 4.5l-14 16" />
  </>,
  <>
    <path d="M12 3.5l9.5 16.5h-19z" />
    <path d="M12 9.5v5M12 17.3h.01" />
  </>,
];

/* ── Teclado en perspectiva ─────────────────────────────────────────── */
const KB = { xlt: 166, xrt: 474, xlb: 128, xrb: 512, yt: 404, yb: 472 };
const KROWS = [
  { s: "1234567890", a: 0.02, b: 0.98 },
  { s: "qwertyuiop", a: 0.05, b: 0.98 },
  { s: "asdfghjklñ", a: 0.08, b: 0.95 },
  { s: "zxcvbnm,.-", a: 0.12, b: 0.92 },
  { s: " ", a: 0.24, b: 0.74 },
];

function buildKeyboard() {
  const pad = 0.08, rh = (1 - 2 * pad) / KROWS.length;
  const f = (n: number) => n.toFixed(1);
  const P = (u: number, v: number) => {
    const xl = KB.xlt + (KB.xlb - KB.xlt) * v, xr = KB.xrt + (KB.xrb - KB.xrt) * v;
    return `${f(xl + (xr - xl) * u)} ${f(KB.yt + (KB.yb - KB.yt) * v)}`;
  };
  const quad = (u0: number, v0: number, u1: number, v1: number) => `M${P(u0, v0)}L${P(u1, v0)}L${P(u1, v1)}L${P(u0, v1)}Z`;
  const keys: { ch: string; d: string }[] = [];
  KROWS.forEach((r, ri) => {
    const v0 = pad + ri * rh + rh * 0.14, v1 = pad + (ri + 1) * rh - rh * 0.14;
    if (r.s === " ") { keys.push({ ch: " ", d: quad(r.a, v0, r.b, v1) }); return; }
    const kw = (r.b - r.a) / r.s.length;
    [...r.s].forEach((ch, i) => keys.push({ ch, d: quad(r.a + i * kw + kw * 0.1, v0, r.a + (i + 1) * kw - kw * 0.1, v1) }));
  });
  return { body: quad(0, 0, 1, 1), keys };
}
const KEYBOARD = buildKeyboard();

const norm = (ch: string) => {
  ch = ch.toLowerCase();
  return ch === "ñ" ? ch : ch.normalize("NFD").replace(/[̀-ͯ]/g, "");
};
/** Reinicia y relanza la animación de una tecla (o del aspa). */
function flash(el: Element | null | undefined, cls: "is-hit" | "is-nope") {
  if (!el) return;
  el.classList.remove("is-hit", "is-nope");
  void el.getBoundingClientRect();
  el.classList.add(cls);
}

const CAT = characterInner("gato", "blocked_1");
const SEED = { es: "Casi termino el informe, solo falta", en: "Almost done with the report, just need" };

export function Levels() {
  const { lang, t } = useT();
  const reduced = useReducedMotion();
  const [level, setLevel] = useState(reduced ? 1 : 0);
  // null = sin tocar: se muestra la frase de ejemplo en el idioma elegido.
  const [typed, setTyped] = useState<string | null>(null);
  const buf = typed ?? SEED[lang];
  const [caretX, setCaretX] = useState(114);
  const root = useRef<HTMLDivElement>(null);
  const textRef = useRef<SVGTextElement>(null);
  const xRef = useRef<SVGGElement>(null);
  const keyRefs = useRef(new Map<string, SVGPathElement>());
  const touched = useRef(false);
  const shown = buf.slice(-36);

  const pick = (l: number) => { touched.current = true; setLevel(l); };

  // Al llegar a la sección, el escritorio se monta solo: del Ligero al Intermedio (el de serie).
  useEffect(() => {
    if (reduced) { setLevel(1); return; }
    const el = root.current;
    if (!el || !("IntersectionObserver" in window)) { setLevel(1); return; }
    let timer: number | undefined;
    const io = new IntersectionObserver(([e]) => {
      if (!e.isIntersecting) return;
      io.disconnect();
      timer = window.setTimeout(() => { if (!touched.current) setLevel(1); }, 700);
    }, { threshold: 0.3 });
    io.observe(el);
    return () => { io.disconnect(); window.clearTimeout(timer); };
  }, [reduced]);

  const measure = useCallback(() => {
    const el = textRef.current;
    setCaretX(112 + (el && shown ? el.getComputedTextLength() : 0) + 2);
  }, [shown]);
  useLayoutEffect(measure, [measure]);
  useEffect(() => { void document.fonts?.ready.then(measure); }, [measure]);

  function onKeyDown(e: KeyboardEvent<HTMLDivElement>) {
    if (e.ctrlKey || e.metaKey || e.altKey) return;
    const bs = e.key === "Backspace";
    if (e.key.length !== 1 && !bs) return;
    e.preventDefault();
    const key = bs ? undefined : keyRefs.current.get(norm(e.key));
    if (level === 0) {
      setTyped((cur) => { const b = cur ?? SEED[lang]; return bs ? b.slice(0, -1) : b + e.key; });
      flash(key, "is-hit");
    } else {
      flash(key, "is-nope");
      flash(xRef.current, "is-nope");
    }
  }

  return (
    <div className="levels" data-level={level} ref={root}>
      <div className="levels-side">
        <h3>{t("Tú decides cómo te detiene", "You decide how it stops you")}</h3>
        <ol className="lv-steps">
          {LEVELS.map((lv, i) => { const l = lv[lang]; return (
            <li key={lv.es.name} className={`${i <= level ? "on" : ""} ${i < level ? "link" : ""}`}>
              <button type="button" className="lv-step" aria-pressed={level === i} onClick={() => pick(i)}>
                <i className="lv-node" />
                <span>
                  <b>{l.name}{"std" in lv && <span className="lv-std">{t("de serie", "default")}</span>}</b>
                  <span className="lv-sub">{l.sub}</span>
                </span>
                <svg className="lv-gl" viewBox="0 0 24 24" aria-hidden="true">{GLYPHS[i]}</svg>
              </button>
            </li>
          ); })}
        </ol>
        <p className="levels-out" aria-live="polite">
          {LEVELS[level][lang].text} <span className="muted">{LEVELS[level][lang].kbd}.</span>
        </p>
      </div>

      <div
        className="lv-fig"
        tabIndex={0}
        role="group"
        aria-label={t("Escritorio de muestra. Con el foco aquí puedes teclear para probar el bloqueo.", "Sample desktop. With focus here you can type to try the lock.")}
        onKeyDown={onKeyDown}
      >
        <svg className="lv-scene" viewBox="0 0 640 490" aria-hidden="true">
          <line x1="0" y1="390" x2="640" y2="390" className="lv-desk" />

          {/* Monitor */}
          <path className="lv-obj" d="M290 328h60l10 44h-80z" />
          <rect className="lv-obj" x="236" y="372" width="168" height="12" rx="6" />
          <rect className="lv-obj" x="70" y="10" width="500" height="318" rx="18" />
          <rect className="lv-screen" x="88" y="28" width="464" height="262" rx="6" />
          <circle className="lv-led" cx="320" cy="309" r="3.2" />

          {/* Lo que estás haciendo */}
          <rect className="lv-bar lv-bar-t" x="112" y="54" width="132" height="9" rx="4.5" />
          <rect className="lv-bar" x="112" y="76" width="330" height="8" rx="4" />
          <rect className="lv-bar" x="112" y="94" width="286" height="8" rx="4" />
          <rect className="lv-bar" x="112" y="112" width="344" height="8" rx="4" />
          <rect className="lv-bar" x="112" y="130" width="198" height="8" rx="4" />
          {buf ? null : <text className="lv-ph" x="112" y="176">{t("Haz clic y teclea…", "Click and type…")}</text>}
          <text className="lv-typed" x="112" y="176" ref={textRef}>{shown}</text>
          <rect className="lv-caret" x={caretX} y="162" width="2" height="19" />

          {/* Estricto: cartel central */}
          <g className="lv-notice">
            <rect x="140" y="54" width="360" height="92" rx="14" className="lv-notice-box" />
            <path d="M196 72 232 134H160Z" className="lv-sign" />
            <path d="M196 90v22" className="lv-sign-mark" />
            <circle cx="196" cy="123.5" r="4" className="lv-sign-dot" />
            <text className="lv-notice-t" x="262" y="112">{t("¡A descansar!", "Time to rest!")}</text>
          </g>

          {/* Ligero: diálogo y gato */}
          <g className="lv-dialog">
            <path d="M440 224 458 236 440 248Z" className="lv-dlg-box" />
            <rect x="262" y="202" width="178" height="72" rx="10" className="lv-dlg-box" />
            <rect x="438" y="225" width="3.5" height="22" className="lv-dlg-patch" />
            <text className="lv-dlg-tx" x="276" y="230">{t("Hora de descansar", "Time for a break")}</text>
            <rect x="276" y="241" width="80" height="22" rx="11" className="lv-btn-p" />
            <text className="lv-btn-tx lv-btn-tx-p" x="316" y="256" textAnchor="middle">{t("Descansar", "Rest")}</text>
            <rect x="363" y="241.5" width="62" height="21" rx="10.5" className="lv-btn-s" />
            <text className="lv-btn-tx" x="394" y="256" textAnchor="middle">+5 min</text>
          </g>
          <svg x="460" y="182" width="84" height="108" viewBox="0 0 140 180" dangerouslySetInnerHTML={{ __html: CAT }} />

          {/* Intermedio: teclado bloqueado */}
          <g className="lv-kb">
            <path className="lv-kbody" d={KEYBOARD.body} />
            {KEYBOARD.keys.map((k) => (
              <path key={k.ch} className="lv-k" d={k.d} ref={(n) => { if (n) keyRefs.current.set(k.ch, n); }} />
            ))}
            <g className="lv-xg" ref={xRef}>
              <path className="lv-x" pathLength={1} d="M170 410C260 430 360 452 468 468" />
              <path className="lv-x" pathLength={1} d="M472 408C380 432 270 452 168 470" />
            </g>
          </g>

          {/* Ratón */}
          <path className="lv-cable" d="M582 406C582 396 560 394 540 390" />
          <path className="lv-obj" d="M566 424q0-18 16-18t16 18v20q0 18-16 18t-16-18z" />
          <path className="lv-cable" d="M566 428h32M582 406v22" />
          <text className="lv-note lv-note-free" x="582" y="484" textAnchor="middle">{t("ratón libre", "mouse free")}</text>
          <text className="lv-note lv-note-lock" x="60" y="428" textAnchor="middle">{t("teclado", "keyboard")}</text>
          <text className="lv-note lv-note-lock" x="60" y="450" textAnchor="middle">{t("bloqueado", "locked")}</text>
          <path className="lv-note lv-arrow" d="M96 440q14-6 28-2M115 432l9 6-10 6" />
        </svg>
      </div>
    </div>
  );
}
