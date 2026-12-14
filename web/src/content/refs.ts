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
