import type { ReactNode } from "react";
import type { CharacterState } from "../lib/character";
import { es } from "./es";

export type Lang = "es" | "en";

/** Lenguas con textos completos. El inglés se añadirá aquí (en.tsx) más adelante. */
export const availableLangs: Lang[] = ["es"];

export interface Step {
  time: string;
  title: string;
  text: ReactNode;
  image: CharacterState;
  alt: string;
}

export interface Content {
  lang: Lang;
  locale: string;
  siteTitle: string;
  nav: { home: string; more: string; docs: string; github: string; menu: string; close: string; primary: string };
  footer: { code: string; versions: string; docs: string };
  prefs: { language: string; soon: string; theme: string; light: string; dark: string };
  download: { button: string; meta: (version: string) => string; portable: ReactNode; smartscreen: ReactNode; smartscreenNote: ReactNode };
  home: {
    title: string;
    headline: ReactNode;
    lead: ReactNode;
    cycleTitle: ReactNode;
    cycleIntro: ReactNode;
    steps: Step[];
    levelsTitle: ReactNode;
    levels: { name: string; text: string; note?: string }[];
    customTitle: ReactNode;
    customNote: ReactNode;
    customText: ReactNode;
    readGuide: string;
  };
  more: {
    title: string;
    headline: ReactNode;
    sections: { context: string; contribute: string; versions: string };
    problemTitle: string;
    problem: ReactNode;
    ideaTitle: string;
    idea: ReactNode;
    ideaNote: ReactNode;
    ruleTitle: string;
    rule: ReactNode;
    ruleNote: ReactNode;
    contributeTitle: string;
    requirements: ReactNode;
    steps: ReactNode[];
    docsNote: ReactNode;
    readFirst: ReactNode;
    versionsTitle: string;
    latest: string;
  };
  docs: {
    title: string;
    groups: { use: string; develop: string };
    onThisPage: string;
    index: string;
    prev: string;
    next: string;
    edit: string;
    diagramError: string;
    loadError: string;
  };
  notFound: { title: string; text: ReactNode; back: string };
}

export function useContent(): Content {
  return es;
}
