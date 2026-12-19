// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Pantalla de carga: un ojo aparece, parpadea y crece hasta dejar ver la web por la pupila.
// Va fuera de React para pintarse antes que nada. Sale una vez por sesión, y nunca con
// las animaciones reducidas.
(function () {
  var veil = document.getElementById("splash");
  try {
    if (sessionStorage.getItem("breaksy.splash")) return veil.remove();
    sessionStorage.setItem("breaksy.splash", "1");
  } catch (e) { /* sin almacenamiento: sale en cada carga */ }
  if (matchMedia("(prefers-reduced-motion: reduce)").matches) return veil.remove();

  var DURATION = 2100;
  var HOLD_AT = 1150;   // antes de crecer se espera a las fuentes y al contenido
  var MAX_WAIT = 1500;  // pero nunca más que esto
  var PUPIL = 23;       // pupila dilatada (el iris mide 26)

  var $ = function (id) { return document.getElementById("splash-" + id); };
  var set = function (id, attrs) { for (var k in attrs) $(id).setAttribute(k, attrs[k]); };
  var seg = function (t, a, b) { return Math.min(1, Math.max(0, (t - a) / (b - a))); };
  var io = function (x) { return x < .5 ? 4 * x * x * x : 1 - Math.pow(-2 * x + 2, 3) / 2; };

  function frame(t) {
    var cx = innerWidth / 2, cy = innerHeight / 2, R = Math.hypot(innerWidth, innerHeight) / 2;
    var appear = seg(t, 0, 320), grow = seg(t, 1150, DURATION);
    var open = 1 - .96 * Math.pow(Math.sin(Math.PI * seg(t, 520, 800)), 2);
    var pop = .4 + .6 * (1 + 2.7 * Math.pow(appear - 1, 3) + 1.7 * Math.pow(appear - 1, 2));
    // Todo el ojo crece al mismo ritmo y sin cambiar de forma, hasta que la pupila tapa la pantalla
    var s = pop * Math.exp(Math.log(R / (PUPIL * .72) * 1.05) * grow);
    var sa = 90 * s, sh = 54 * s * open;
    var d = "M" + (cx - sa) + " " + cy + "Q" + cx + " " + (cy - 2 * sh) + " " + (cx + sa) + " " + cy +
      "Q" + cx + " " + (cy + 2 * sh) + " " + (cx - sa) + " " + cy + "Z";
    var lit = open > .06 ? 1 : 0;

    set("clip", { d: d }); set("white", { d: d }); set("lid", { d: d });
    $("lid").style.strokeWidth = 3.5 + 8.5 * grow;
    set("hole", { cx: cx, cy: cy, r: PUPIL * s * io(seg(t, 1150, 1750)) });
    set("iris", { cx: cx, cy: cy, r: 26 * s, opacity: lit });
    set("pupil", { cx: cx, cy: cy, r: 11 * s, opacity: lit });
    set("glint", { cx: cx + 9 * s, cy: cy - 9 * s, r: 4.5 * s, opacity: lit * (1 - seg(grow, 0, .4)) });
    $("eye").style.opacity = 1 - Math.pow(1 - appear, 3);

    var blur = "blur(" + 14 * (1 - io(seg(t, 1350, 1850))) + "px)";
    $("blur").style.backdropFilter = $("blur").style.webkitBackdropFilter = blur;
  }

  var fontsReady = false;
  function loadFonts() {
    if (!document.fonts) { fontsReady = true; return; }
    var done = function () { fontsReady = true; };
    Promise.all([
      document.fonts.load('700 1em "Bricolage Grotesque Variable"'),
      document.fonts.load('400 1em "Figtree Variable"'),
    ]).then(done, done);
  }

  veil.style.display = "block";
  frame(0);
  loadFonts();

  var last, t = 0, waited = 0;
  function step(now) {
    // Tope por fotograma: si el navegador se atasca, la animación espera en vez de saltarse trozos
    var delta = last === undefined ? 0 : Math.min(now - last, 40);
    last = now;
    var root = document.getElementById("root");
    var ready = fontsReady && root && root.firstChild;
    if (!ready && t + delta > HOLD_AT && waited < MAX_WAIT) { waited += delta; t = HOLD_AT; }
    else t += delta;
    if (t >= DURATION) return veil.remove();
    frame(t);
    requestAnimationFrame(step);
  }
  // El ojo no empieza hasta que el JavaScript de la web ha arrancado, que es cuando más se atasca
  function start() { requestAnimationFrame(function () { requestAnimationFrame(step); }); }
  if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", start);
  else start();
  setTimeout(function () { veil.remove(); }, 8000); // por si algo falla: la web nunca se queda tapada
})();
