// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

// Fuentes citadas en la web. Todas contrastadas el 13 de diciembre de 2026 con su
// resumen o texto original (la de la AAO, a través de un buscador: su web no
// admite lectura automática). No añadir nada sin leerlo antes.
// El orden fija el número de cada nota: es el de su primera aparición en
// «Investigación».

export interface Ref {
  /** Cita corta, tal como aparece en el texto. */
  short: string;
  /** Referencia completa para la lista final. */
  full: string;
  design: string;
  result: string;
  url: string;
}

export const REFS = {
  aao: {
    short: "American Academy of Ophthalmology",
    full: "American Academy of Ophthalmology. Computers, Digital Devices, and Eye Strain. Consultada el 13 de diciembre de 2026.",
    design: "Página divulgativa de una sociedad médica",
    result: "La fatiga visual por pantallas no causa daño permanente. Solemos parpadear unas 15 veces por minuto y, ante una pantalla, unas 5–7.",
    url: "https://www.aao.org/eye-health/tips-prevention/computer-usage",
  },
  liu: {
    short: "Liu et al., 2026",
    full: "Liu, Z., He, Q., Liu, Y., Wei, R. y Yang, H. (2026). Global Prevalence and Risk Factors of Digital Eye Strain: A Systematic Review and Meta-Analysis. Ophthalmic and Physiological Optics.",
    design: "Revisión sistemática y metaanálisis · estudios publicados hasta julio de 2026",
    result: "Estima una prevalencia mundial de fatiga visual digital del 63 %. Usar pantallas muchas horas, la mala iluminación y no seguir la regla 20-20-20 se asociaron a tenerla.",
    url: "https://doi.org/10.1007/s44402-026-00219-9",
  },
  argiles: {
    short: "Argilés et al., 2015",
    full: "Argilés, M., Cardona, G., Pérez-Cabré, E. y Rodríguez, M. (2015). Blink rate and incomplete blinks in six different controlled hard-copy and electronic reading conditions. Investigative Ophthalmology & Visual Science, 56(11), 6679–6685.",
    design: "Estudio experimental · 50 personas sin ojo seco · lecturas de 6 minutos",
    result: "Al leer se parpadeó menos que al mirar un paisaje, tanto en papel como en pantalla. Solo en pantalla aumentaron los parpadeos incompletos.",
    url: "https://doi.org/10.1167/iovs.15-16967",
  },
  portello: {
    short: "Portello et al., 2013",
    full: "Portello, J. K., Rosenfield, M. y Chu, C. A. (2013). Blink rate, incomplete blinks and computer vision syndrome. Optometry and Vision Science, 90(5), 482–487.",
    design: "Estudio experimental · 21 personas · 15 minutos de lectura en pantalla",
    result: "De media, un 16 % de los parpadeos quedaron incompletos, y cuantos más había, más síntomas. Parpadear más a menudo siguiendo un pitido no cambió los síntomas.",
    url: "https://doi.org/10.1097/OPX.0b013e31828f09a7",
  },
  sheppard: {
    short: "Sheppard y Wolffsohn, 2018",
    full: "Sheppard, A. L. y Wolffsohn, J. S. (2018). Digital eye strain: prevalence, measurement and amelioration. BMJ Open Ophthalmology, 3(1), e000146.",
    design: "Revisión",
    result: "Distingue dos familias de síntomas: los del enfoque y la visión con los dos ojos, y los de ojo seco. Suelen ser pasajeros, aunque pueden ser frecuentes y persistentes.",
    url: "https://doi.org/10.1136/bmjophth-2018-000146",
  },
  rijal: {
    short: "Rijal et al., 2026",
    full: "Rijal, R., Lin, J.-J., Adhitya, I. P. G. S. y Chai, H.-M. (2026). Computer use duration and body mass index as risk factors for arm, neck, and shoulder complaints among regular computer-using workers: A systematic review and meta-analysis. Work.",
    design: "Revisión sistemática y metaanálisis de estudios de seguimiento",
    result: "Usar el ordenador o el ratón más de 4 horas al día se asocia a un riesgo un 25 % mayor de molestias en brazo, cuello y hombro.",
    url: "https://doi.org/10.1177/10519815261454977",
  },
  pucker: {
    short: "Pucker et al., 2024",
    full: "Pucker, A. D., Kerr, A. M., Sanderson, J. y Lievens, C. (2024). Digital Eye Strain: Updated Perspectives. Clinical Optometry, 16, 233–246.",
    design: "Revisión",
    result: "Incluye el dolor de cuello y hombros entre los síntomas, y las pausas en el trabajo de cerca entre los remedios más estudiados. Recoge que Jeffrey Anshel propuso la regla 20-20-20 a finales de los noventa como forma fácil de recordar las pausas.",
    url: "https://doi.org/10.2147/OPTO.S412382",
  },
  who: {
    short: "Bull et al., 2020",
    full: "Bull, F. C. et al. (2020). World Health Organization 2020 guidelines on physical activity and sedentary behaviour. British Journal of Sports Medicine, 54(24), 1451–1462.",
    design: "Guía de la Organización Mundial de la Salud",
    result: "A partir de los 5 años recomienda limitar el tiempo sedentario. En adultos, cambiarlo por actividad de cualquier intensidad, también ligera, aporta beneficios.",
    url: "https://doi.org/10.1136/bjsports-2020-102955",
  },
  shrestha: {
    short: "Shrestha et al., 2018",
    full: "Shrestha, N. et al. (2018). Workplace interventions for reducing sitting at work. Cochrane Database of Systematic Reviews, (12), CD010912.",
    design: "Revisión sistemática Cochrane · este dato viene de un estudio, con evidencia de calidad baja",
    result: "Pausas de 1–2 minutos cada media hora redujeron unos 40 minutos al día el tiempo sentado, frente a dos pausas de 15 minutos.",
    url: "https://doi.org/10.1002/14651858.CD010912.pub5",
  },
  leppe: {
    short: "Leppe-Zamora et al., 2025",
    full: "Leppe-Zamora, J. et al. (2025). The effect of computer prompt in breaks of sedentary behaviour among office workers: a systematic review and meta-analysis. International Journal of Behavioral Nutrition and Physical Activity, 22(1), 75.",
    design: "Revisión sistemática y metaanálisis · 18 estudios, 1.164 oficinistas",
    result: "Los avisos en el ordenador, solos o con otras medidas, redujeron unos 12 minutos el tiempo sentado por jornada y sumaron unos 1.000 pasos.",
    url: "https://doi.org/10.1186/s12966-025-01781-0",
  },
  talens: {
    short: "Talens-Estarelles et al., 2023",
    full: "Talens-Estarelles, C., Cerviño, A., García-Lázaro, S., Fogelton, A., Sheppard, A. y Wolffsohn, J. S. (2023). The effects of breaks on digital eye strain, dry eye and binocular vision: Testing the 20-20-20 rule. Contact Lens and Anterior Eye, 46(2), 101744.",
    design: "29 usuarios con síntomas · antes y después de 2 semanas de recordatorios, sin grupo de control",
    result: "Bajaron los síntomas de fatiga visual y de ojo seco y mejoró la flexibilidad del enfoque. Una semana después de dejar los recordatorios, los síntomas habían vuelto; la superficie del ojo no cambió.",
    url: "https://doi.org/10.1016/j.clae.2022.101744",
  },
  vishal: {
    short: "Vishal et al., 2026",
    full: "Vishal, B., Roshni, M., Raj, K., Supriya, A. y Singh, R. (2026). Effect of the 20-20-20 rule during laptop gaming on binocular vision and dry eye parameters in healthy adults. Strabismus.",
    design: "100 adultos sanos · 40 minutos de videojuego, con y sin la regla",
    result: "Quienes siguieron la regla perdieron menos capacidad de enfocar de cerca y de coordinar los dos ojos.",
    url: "https://doi.org/10.1080/09273972.2026.2748362",
  },
  johnson: {
    short: "Johnson y Rosenfield, 2023",
    full: "Johnson, S. y Rosenfield, M. (2023). 20-20-20 Rule: Are These Numbers Justified? Optometry and Vision Science, 100(1), 52–56.",
    design: "30 jóvenes · 40 minutos de lectura en tableta",
    result: "Los síntomas aumentaron en todas las sesiones. Las pausas de 20 segundos cada 5, 10 o 20 minutos no cambiaron síntomas, velocidad ni precisión frente a no parar.",
    url: "https://doi.org/10.1097/OPX.0000000000001971",
  },
  redondo: {
    short: "Redondo et al., 2025",
    full: "Redondo, B., Jiménez, R., Vera, J. y Rosenfield, M. (2025). The impact of break schedules on digital eye strain symptoms and ocular accommodation during prolonged near work. Experimental Eye Research, 258, 110463.",
    design: "Ensayo cruzado · 24 adultos jóvenes · 40 minutos de lectura sin pausas, con una, cada 10 minutos o a demanda",
    result: "Con pausas cada 10 minutos o a demanda hubo menos irritación y fatiga ocular que sin pausas.",
    url: "https://doi.org/10.1016/j.exer.2025.110463",
  },
} satisfies Record<string, Ref>;

export type RefKey = keyof typeof REFS;
export const REF_ORDER = Object.keys(REFS) as RefKey[];
export const refNumber = (k: RefKey) => REF_ORDER.indexOf(k) + 1;

/** Los mismos textos en inglés. La URL es la misma en los dos idiomas. */
type RefText = Pick<Ref, "short" | "full" | "design" | "result">;

const REFS_EN: Record<RefKey, RefText> = {
  aao: {
    short: "American Academy of Ophthalmology",
    full: "American Academy of Ophthalmology. Computers, Digital Devices, and Eye Strain. Accessed December 13, 2026.",
    design: "Public-information page from a medical society",
    result: "Eye strain from screens does not cause permanent damage. We tend to blink about 15 times per minute, and only about 5–7 when facing a screen.",
  },
  liu: {
    short: "Liu et al., 2026",
    full: "Liu, Z., He, Q., Liu, Y., Wei, R. & Yang, H. (2026). Global Prevalence and Risk Factors of Digital Eye Strain: A Systematic Review and Meta-Analysis. Ophthalmic and Physiological Optics.",
    design: "Systematic review and meta-analysis · studies published up to July 2026",
    result: "Estimates a global prevalence of digital eye strain of 63%. Long hours on screens, poor lighting and not following the 20-20-20 rule were associated with having it.",
  },
  argiles: {
    short: "Argilés et al., 2015",
    full: "Argilés, M., Cardona, G., Pérez-Cabré, E. & Rodríguez, M. (2015). Blink rate and incomplete blinks in six different controlled hard-copy and electronic reading conditions. Investigative Ophthalmology & Visual Science, 56(11), 6679–6685.",
    design: "Experimental study · 50 people without dry eye · 6-minute readings",
    result: "People blinked less when reading than when looking at a landscape, on paper and on screen alike. Incomplete blinks increased only on screen.",
  },
  portello: {
    short: "Portello et al., 2013",
    full: "Portello, J. K., Rosenfield, M. & Chu, C. A. (2013). Blink rate, incomplete blinks and computer vision syndrome. Optometry and Vision Science, 90(5), 482–487.",
    design: "Experimental study · 21 people · 15 minutes of reading on screen",
    result: "On average, 16% of blinks were incomplete, and the more there were, the more symptoms. Blinking more often by following a beep did not change symptoms.",
  },
  sheppard: {
    short: "Sheppard & Wolffsohn, 2018",
    full: "Sheppard, A. L. & Wolffsohn, J. S. (2018). Digital eye strain: prevalence, measurement and amelioration. BMJ Open Ophthalmology, 3(1), e000146.",
    design: "Review",
    result: "Distinguishes two families of symptoms: those of focusing and two-eyed vision, and those of dry eye. They are usually temporary, although they can be frequent and persistent.",
  },
  rijal: {
    short: "Rijal et al., 2026",
    full: "Rijal, R., Lin, J.-J., Adhitya, I. P. G. S. & Chai, H.-M. (2026). Computer use duration and body mass index as risk factors for arm, neck, and shoulder complaints among regular computer-using workers: A systematic review and meta-analysis. Work.",
    design: "Systematic review and meta-analysis of follow-up studies",
    result: "Using a computer or mouse more than 4 hours a day is associated with a 25% higher risk of arm, neck and shoulder complaints.",
  },
  pucker: {
    short: "Pucker et al., 2024",
    full: "Pucker, A. D., Kerr, A. M., Sanderson, J. & Lievens, C. (2024). Digital Eye Strain: Updated Perspectives. Clinical Optometry, 16, 233–246.",
    design: "Review",
    result: "Lists neck and shoulder pain among the symptoms, and breaks during close work among the best-studied remedies. Notes that Jeffrey Anshel proposed the 20-20-20 rule in the late nineties as an easy way to remember breaks.",
  },
  who: {
    short: "Bull et al., 2020",
    full: "Bull, F. C. et al. (2020). World Health Organization 2020 guidelines on physical activity and sedentary behaviour. British Journal of Sports Medicine, 54(24), 1451–1462.",
    design: "World Health Organization guideline",
    result: "From age 5 it recommends limiting sedentary time. In adults, replacing it with activity of any intensity, including light, brings benefits.",
  },
  shrestha: {
    short: "Shrestha et al., 2018",
    full: "Shrestha, N. et al. (2018). Workplace interventions for reducing sitting at work. Cochrane Database of Systematic Reviews, (12), CD010912.",
    design: "Cochrane systematic review · this finding comes from a single study, with low-quality evidence",
    result: "Breaks of 1–2 minutes every half hour cut sitting time by about 40 minutes a day, compared with two 15-minute breaks.",
  },
  leppe: {
    short: "Leppe-Zamora et al., 2025",
    full: "Leppe-Zamora, J. et al. (2025). The effect of computer prompt in breaks of sedentary behaviour among office workers: a systematic review and meta-analysis. International Journal of Behavioral Nutrition and Physical Activity, 22(1), 75.",
    design: "Systematic review and meta-analysis · 18 studies, 1,164 office workers",
    result: "Computer prompts, alone or with other measures, cut sitting time by about 12 minutes per workday and added about 1,000 steps.",
  },
  talens: {
    short: "Talens-Estarelles et al., 2023",
    full: "Talens-Estarelles, C., Cerviño, A., García-Lázaro, S., Fogelton, A., Sheppard, A. & Wolffsohn, J. S. (2023). The effects of breaks on digital eye strain, dry eye and binocular vision: Testing the 20-20-20 rule. Contact Lens and Anterior Eye, 46(2), 101744.",
    design: "29 users with symptoms · before and after 2 weeks of reminders, no control group",
    result: "Eye strain and dry eye symptoms went down and focusing flexibility improved. One week after the reminders stopped, the symptoms had returned; the surface of the eye did not change.",
  },
  vishal: {
    short: "Vishal et al., 2026",
    full: "Vishal, B., Roshni, M., Raj, K., Supriya, A. & Singh, R. (2026). Effect of the 20-20-20 rule during laptop gaming on binocular vision and dry eye parameters in healthy adults. Strabismus.",
    design: "100 healthy adults · 40 minutes of gaming, with and without the rule",
    result: "Those who followed the rule lost less of their ability to focus up close and to coordinate both eyes.",
  },
  johnson: {
    short: "Johnson & Rosenfield, 2023",
    full: "Johnson, S. & Rosenfield, M. (2023). 20-20-20 Rule: Are These Numbers Justified? Optometry and Vision Science, 100(1), 52–56.",
    design: "30 young people · 40 minutes of reading on a tablet",
    result: "Symptoms increased in every session. Breaks of 20 seconds every 5, 10 or 20 minutes did not change symptoms, speed or accuracy compared with not stopping.",
  },
  redondo: {
    short: "Redondo et al., 2025",
    full: "Redondo, B., Jiménez, R., Vera, J. & Rosenfield, M. (2025). The impact of break schedules on digital eye strain symptoms and ocular accommodation during prolonged near work. Experimental Eye Research, 258, 110463.",
    design: "Crossover trial · 24 young adults · 40 minutes of reading with no breaks, one break, a break every 10 minutes or on demand",
    result: "With breaks every 10 minutes or on demand there was less eye irritation and fatigue than with no breaks.",
  },
};

/** Texto de una referencia en el idioma pedido. */
export function refText(k: RefKey, lang: "es" | "en"): Ref {
  const r: Ref = REFS[k];
  return lang === "en" ? { ...r, ...REFS_EN[k] } : r;
}
