import { Link } from "react-router-dom";
import type { Content } from ".";
import { links } from "../lib/links";
import { Underline } from "../components/Underline";

export const es: Content = {
  lang: "es",
  locale: "es-ES",
  siteTitle: "Breaksy",
  nav: {
    home: "Inicio",
    more: "Saber más",
    docs: "Documentación",
    github: "GitHub",
    menu: "Menú",
    close: "Cerrar",
    primary: "Principal",
  },
  footer: {
    code: "Código en GitHub",
    versions: "Historial de versiones",
    docs: "Documentación",
  },
  prefs: { language: "Idioma", soon: "Inglés: próximamente", theme: "Tema", light: "Tema claro", dark: "Tema oscuro" },
  download: {
    button: "Descargar para Windows",
    meta: (v) => `Instalador · v${v} · Windows 10 y 11`,
    portable: (
      <>
        <a className="strong-link" href={links.portable}>O la versión portable</a>, sin instalar nada. Las dos se actualizan solas.
      </>
    ),
    smartscreen: (
      <>
        Windows avisará de que<br />no está firmado: pulsa<br />«Más información» y<br />«Ejecutar de todas formas»
      </>
    ),
    smartscreenNote: (
      <>Windows avisará de que no está firmado: pulsa «Más información» y «Ejecutar de todas formas».</>
    ),
  },
  home: {
    title: "Breaksy · descansos de vista obligatorios para Windows",
    headline: (
      <>Cada 20 minutos, alguien te va a pedir que <Underline>apartes la vista</Underline>.</>
    ),
    lead: (
      <>
        Breaksy es una aplicación para Windows con un personaje dibujado a mano que cuenta tu tiempo de
        trabajo. Cuando toca descansar, te avisa; si lo ignoras, se impacienta; y si sigues, bloquea el
        teclado hasta que descanses 40 segundos.
      </>
    ),
    cycleTitle: <>Así es un <Underline>ciclo</Underline></>,
    cycleIntro: "Por defecto: 20 minutos de trabajo y 40 segundos de descanso. Todo se puede cambiar.",
    steps: [
      {
        time: "00:00",
        title: "Haces clic en el personaje",
        text: "y empieza a contar. Debajo verás su estado y el tiempo que queda.",
        image: "awaken",
        alt: "El personaje despierto y contento",
      },
      {
        time: "20:00",
        title: "Se acaba el tiempo.",
        text: "Te avisa con amabilidad: tienes un minuto antes del bloqueo.",
        image: "warning",
        alt: "El personaje inquieto: aviso",
      },
      {
        time: "21:00",
        title: "Primer bloqueo.",
        text: "El teclado se detiene y eliges: descansar ya o pedir 5 minutos más. La prórroga solo se puede pedir una vez por ciclo.",
        image: "serious_warning",
        alt: "El personaje enfadado: bloqueo",
      },
      {
        time: "+5 min",
        title: "Último aviso y bloqueo definitivo.",
        text: "Ya no hay más prórrogas: solo queda descansar.",
        image: "blocked_2",
        alt: "El personaje con gafas de sol: bloqueo definitivo",
      },
      {
        time: "40 s",
        title: "Duerme mientras descansas.",
        text: "El teclado sigue bloqueado; aparta la vista y mira algo lejano.",
        image: "sleeping",
        alt: "El personaje dormido",
      },
      {
        time: "y espera",
        title: "Suena la alarma y espera tu clic.",
        text: "Si no estás delante del ordenador, no se gasta tiempo de trabajo.",
        image: "waiting",
        alt: "El personaje sonriendo",
      },
    ],
    levelsTitle: "Tú decides cuánto insiste",
    levels: [
      { name: "Ligero", text: "Solo avisos: cambia de cara y suena, pero nunca bloquea." },
      { name: "Intermedio", text: "Bloquea el teclado cuando se acaba el tiempo.", note: "el de serie" },
      { name: "Estricto", text: "Bloquea el teclado y además muestra una advertencia en el centro de la pantalla." },
    ],
    customTitle: "Hazlo tuyo",
    customNote: (
      <>puedes cambiarme la cara.<br />no me ofendo.</>
    ),
    customText: (
      <>
        Cambia la imagen y el sonido de cada estado desde el editor integrado o copiando archivos en una
        carpeta. La interfaz está en español y en inglés, tiene icono junto al reloj de Windows y puede
        arrancar con el sistema.
      </>
    ),
    readGuide: "Leer la guía de usuario",
  },
  more: {
    title: "Saber más · Breaksy",
    headline: (
      <>De dónde viene Breaksy y cómo <Underline>echar una mano</Underline>.</>
    ),
    sections: { context: "contexto", contribute: "contribuir", versions: "versiones" },
    problemTitle: "El problema",
    problem: (
      <>
        Es fácil perder la noción del tiempo y encadenar horas frente a la pantalla sin descansar la vista.
        Los temporizadores del móvil fallan porque dependen de que te acuerdes de volver a activarlos
        después de cada descanso, y ese hábito se abandona enseguida.
      </>
    ),
    ideaTitle: "La idea",
    idea: (
      <>
        Un personaje anclado en la esquina, siempre visible por encima del resto de ventanas. No hay que
        acordarse de nada: él cuenta, él avisa y, si hace falta, él bloquea.
      </>
    ),
    ideaNote: (
      <>nadie se acuerda de<br />reactivar la alarma</>
    ),
    ruleTitle: "La regla 20-20-20",
    rule: (
      <>
        Cada 20 minutos, mirar algo a 20 pies (unos 6 metros) durante 20 segundos. Breaksy mantiene los
        20 minutos, pero da 40 segundos de descanso: los primeros se pierden apartando la vista o buscando
        un punto lejano.
      </>
    ),
    ruleNote: "20 s × 2 = 40 s",
    contributeTitle: "Contribuir",
    requirements: (
      <>
        Necesitas Windows 10 u 11 y el <a href={links.dotnet}>SDK de .NET 8</a>.
      </>
    ),
    steps: [
      <>Abre un <a href={links.issues}>issue</a> contando qué quieres cambiar.</>,
      <>Haz un fork y trabaja en una rama propia.</>,
      <>Abre un pull request enlazando el issue.</>,
    ],
    docsNote: (
      <>la arquitectura y la máquina<br />de estados están en<br />Documentación</>
    ),
    readFirst: (
      <>
        Antes de tocar código, lee <Link to="/docs/desarrollo-local">Desarrollo local</Link> y{" "}
        <Link to="/docs/arquitectura">Arquitectura</Link>.
      </>
    ),
    versionsTitle: "Historial de versiones",
    latest: "la última",
  },
  docs: {
    title: "Documentación",
    groups: { use: "Para usar Breaksy", develop: "Para desarrollar" },
    onThisPage: "En esta página",
    index: "Índice",
    prev: "Anterior",
    next: "Siguiente",
    edit: "Editar en GitHub",
    diagramError: "No se ha podido dibujar el diagrama.",
    loadError: "No se ha podido cargar este documento. Prueba a recargar la página.",
  },
  notFound: {
    title: "Página no encontrada · Breaksy",
    text: <>Esta página no existe. Quizá buscabas la <Link to="/docs">documentación</Link>.</>,
    back: "Volver al inicio",
  },
};
