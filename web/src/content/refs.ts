// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Fuentes citadas en la web. Todas comprobadas en su resumen original
// (Europe PMC o la página de la fuente). No añadir nada sin leerlo antes.
// El orden fija el número de cada nota en todas las páginas.

export interface Ref {
  /** Cita corta, tal como aparece en el texto. */
  short: string;
  /** Referencia completa para la lista final. */
  full: string;
  design: string;
  result: string;
  limit: string;
  url: string;
}

export const REFS = {
  talens: {
    short: "Talens-Estarelles et al., 2023",
    full: "Talens-Estarelles, C., Cerviño, A., García-Lázaro, S., Fogelton, A., Sheppard, A. y Wolffsohn, J. S. (2023). The effects of breaks on digital eye strain, dry eye and binocular vision: Testing the 20-20-20 rule. Contact Lens and Anterior Eye, 46(2), 101744.",
    design: "Estudio experimental · 29 usuarios con síntomas · 2 semanas de recordatorios",
    result: "Con recordatorios 20-20-20 bajaron los síntomas de fatiga visual y de ojo seco.",
    limit: "La mejora no se mantuvo una semana después de dejarlos; los signos medibles de la superficie del ojo no cambiaron.",
    url: "https://doi.org/10.1016/j.clae.2022.101744",
  },
  aao: {
    short: "American Academy of Ophthalmology, 2024",
    full: "American Academy of Ophthalmology (2024). Computers, Digital Devices and Eye Strain. Revisado por J. M. Huffman.",
    design: "Página divulgativa de una sociedad médica",
    result: "Frente a una pantalla parpadeamos unas 5–7 veces por minuto en lugar de unas 15. La fatiga visual molesta, pero no causa daño permanente.",
    limit: "Es una recomendación profesional, no un estudio.",
    url: "https://www.aao.org/eye-health/glasses-contacts/computer-usage",
  },
  sheppard: {
    short: "Sheppard y Wolffsohn, 2018",
    full: "Sheppard, A. L. y Wolffsohn, J. S. (2018). Digital eye strain: prevalence, measurement and amelioration. BMJ Open Ophthalmology, 3(1), e000146.",
    design: "Revisión",
    result: "Distingue dos familias de síntomas: los de enfoque y visión binocular, y los de ojo seco. Suelen ser pasajeros.",
    limit: "Revisión narrativa, no sistemática.",
    url: "https://doi.org/10.1136/bmjophth-2018-000146",
  },
  rijal: {
    short: "Rijal et al., 2026",
    full: "Rijal, R., Lin, J.-J., Adhitya, I. P. G. S. y Chai, H.-M. (2026). Computer use duration and body mass index as risk factors for arm, neck, and shoulder complaints among regular computer-using workers: A systematic review and meta-analysis. Work.",
    design: "Revisión sistemática y metaanálisis",
    result: "Usar ordenador o ratón más de 4 horas al día se asocia a más molestias de brazo, cuello y hombro (RR 1,25).",
    limit: "Muestra una asociación, no que una cosa cause la otra.",
    url: "https://doi.org/10.1177/10519815261454977",
  },
  who: {
    short: "Bull et al., 2020",
    full: "Bull, F. C. et al. (2020). World Health Organization 2020 guidelines on physical activity and sedentary behaviour. British Journal of Sports Medicine, 54(24), 1451–1462.",
    design: "Guía de la Organización Mundial de la Salud",
    result: "Recomienda reducir el tiempo sedentario en todas las edades.",
    limit: "La evidencia no permite fijar un límite de tiempo sentado.",
    url: "https://doi.org/10.1136/bjsports-2020-102955",
  },
  redondo: {
    short: "Redondo et al., 2025",
    full: "Redondo, B., Jiménez, R., Vera, J. y Rosenfield, M. (2025). The impact of break schedules on digital eye strain symptoms and ocular accommodation during prolonged near work. Experimental Eye Research, 258, 110463.",
    design: "Ensayo cruzado · 24 adultos jóvenes · 40 minutos de lectura",
    result: "Con pausas cada 10 minutos o cuando cada uno quería hubo menos irritación y fatiga ocular que sin pausas.",
    limit: "Muestra pequeña y sesiones cortas; algunas medidas del enfoque no cambiaron.",
    url: "https://doi.org/10.1016/j.exer.2025.110463",
  },
  johnson: {
    short: "Johnson y Rosenfield, 2023",
    full: "Johnson, S. y Rosenfield, M. (2023). 20-20-20 Rule: Are These Numbers Justified? Optometry and Vision Science, 100(1), 52–56.",
    design: "Ensayo · 30 jóvenes · tarea de 40 minutos en tableta",
    result: "Pausas de 20 segundos cada 5, 10, 20 o 40 minutos no cambiaron los síntomas, la velocidad ni la precisión.",
    limit: "Solo probó pausas de 20 segundos y una sesión corta.",
    url: "https://doi.org/10.1097/OPX.0000000000001971",
  },
  pucker: {
    short: "Pucker et al., 2024",
    full: "Pucker, A. D., Kerr, A. M., Sanderson, J. y Lievens, C. (2024). Digital Eye Strain: Updated Perspectives. Clinical Optometry, 16, 233–246.",
    design: "Revisión",
    result: "La frecuencia de la fatiga visual digital varía mucho entre estudios (del 8 % al 100 %). Entre los síntomas incluye dolor de cuello y hombros; las pausas en el trabajo de cerca están entre los remedios más estudiados.",
    limit: "Revisión narrativa.",
    url: "https://doi.org/10.2147/OPTO.S412382",
  },
  portello: {
    short: "Portello et al., 2013",
    full: "Portello, J. K., Rosenfield, M. y Chu, C. A. (2013). Blink rate, incomplete blinks and computer vision syndrome. Optometry and Vision Science, 90(5), 482–487.",
    design: "Estudio experimental · 21 personas · 15 minutos de lectura",
    result: "Los parpadeos incompletos se relacionaron con más síntomas. Subir el número de parpadeos con un pitido no cambió los síntomas.",
    limit: "Muestra pequeña y una sola sesión.",
    url: "https://doi.org/10.1097/OPX.0b013e31828f09a7",
  },
  shrestha: {
    short: "Shrestha et al., 2018",
    full: "Shrestha, N. et al. (2018). Workplace interventions for reducing sitting at work. Cochrane Database of Systematic Reviews, (12), CD010912.",
    design: "Revisión sistemática Cochrane",
    result: "Pausas cortas frecuentes (1–2 minutos cada 30) redujeron unos 40 minutos al día el tiempo sentado frente a dos pausas de 15 minutos.",
    limit: "Ese dato viene de un solo estudio, con calidad de evidencia baja.",
    url: "https://doi.org/10.1002/14651858.CD010912.pub5",
  },
  leppe: {
    short: "Leppe-Zamora et al., 2025",
    full: "Leppe-Zamora, J. et al. (2025). The effect of computer prompt in breaks of sedentary behaviour among office workers: a systematic review and meta-analysis. International Journal of Behavioral Nutrition and Physical Activity, 22(1), 75.",
    design: "Revisión sistemática y metaanálisis",
    result: "Los avisos en el ordenador redujeron unos 12 minutos el tiempo sentado por jornada y sumaron unos 1000 pasos.",
    limit: "Certeza de la evidencia entre baja y moderada.",
    url: "https://doi.org/10.1186/s12966-025-01781-0",
  },
} satisfies Record<string, Ref>;

export type RefKey = keyof typeof REFS;
export const REF_ORDER = Object.keys(REFS) as RefKey[];
export const refNumber = (k: RefKey) => REF_ORDER.indexOf(k) + 1;
