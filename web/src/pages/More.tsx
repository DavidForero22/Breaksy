// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { Chapter } from "../components/Chapters";
import { Icon } from "../components/Icon";
import { useT } from "../lib/i18n";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";

export function More() {
	const { t } = useT();
	useTitle(t("Saber más · Breaksy", "Learn more · Breaksy"));
	return (
		<>
			<section className="page-hero" aria-labelledby="pr-title">
				<div className="wrap">
					<h1 id="pr-title">{t("Saber más.", "Learn more.")}</h1>
					<p className="lead">{t("De dónde sale Breaksy y cómo colaborar.", "Where Breaksy comes from and how to contribute.")}</p>
				</div>
			</section>

			<div className="wrap more-solo">
				<div className="more-col">
					<h2>{t("Origen", "Origin")}</h2>
					<div className="paragraph">
						<h3>{t("El problema", "The problem")}</h3>
						<p>
							{t(
								"Esta idea nació durante una época dura de mi vida, entre febrero y mayo de 2026. Durante esos meses, estaba preparando mi Proyecto de Fin de Curso (PFC) para la Formación Profesional en Desarrollo de Aplicaciones Web (DAW) a la par que realizaba mis prácticas en empresas.",
								"This idea was born during a rough time in my life, between February and May 2026. During those months I was preparing my end-of-course project (PFC) for my vocational training in Web Application Development (DAW) while also doing my internships at companies.",
							)}
						</p>
						<p>
							{t(
								<>Fui muy exigente con mi PFC (Chaos INC.), acabando haciendo jornadas de <i>13-14 horas diarias</i> trabajando durante semanas y meses. Evidentemente esto se vio reflejado en mi salud y mi vista, de hecho me compré unas gafas con lente azul en una óptica que sigo usando a día de hoy.</>,
								<>I was very demanding with my PFC (Chaos INC.), ending up working <i>13-14 hours a day</i> for weeks and months. Obviously this showed in my health and my eyesight; in fact, I bought blue-light glasses at an optician's shop that I still use to this day.</>,
							)}
						</p>
						<p>
							{t(
								"En esta misma óptica me recomendaron el método 20-20-20 que menciono varias veces en esta web. Me gustó, al final de los días no notaba la vista tan cargada y veía bien de nuevo. Sin embargo, la forma en que lo hacía era molesta: me ponía un cronómetro en el móvil de 20 minutos y cada vez que sonaba, lo reiniciaba.",
								"At that same optician's they recommended the 20-20-20 method, which I mention several times on this site. I liked it: at the end of the day my eyes didn't feel so strained and I could see well again. However, the way I did it was annoying: I'd set a 20-minute timer on my phone and restart it every time it went off.",
							)}
						</p>
						<p>
							{t(
								"Llegó un punto en el que dejaba de hacerle caso al cronómetro, o de plano se me olvidaba reiniciarlo o iniciarlo.",
								"There came a point where I stopped paying attention to the timer, or I simply forgot to restart it or start it.",
							)}
						</p>
					</div>
					<div className="paragraph">
						<h3>{t("La solución", "The solution")}</h3>
						<p>
							{t(
								"Pensé... \"¿Y si hubiese una forma de OBLIGARME a cumplir con estos descansos? Dado que siempre acabo priorizando el trabajo...\". Tras una investigación técnica de diferentes ideas que se me ocurrieron, acabé creando la aplicación que es hoy.",
								"I thought... \"What if there were a way to FORCE myself to take these breaks? Since I always end up putting work first...\". After some technical research into the different ideas that came to mind, I ended up creating the app it is today.",
							)}
						</p>
						<p>
							{t(
								"Desde el inicio quería que esta aplicación fuese gratuita y de código abierto. Cualquier persona con el mismo problema que tenía podría usarla y aquellos que tengan conocimiento técnico, podrían crear versiones propias o modificar mi versión. No soy una persona a la que le guste privatizar sus proyectos, ya me podrían pagar por esto o algo. XD",
								"From the start I wanted this app to be free and open source. Anyone with the same problem I had could use it, and those with technical knowledge could create their own versions or modify mine. I'm not someone who likes to keep my projects private — well, they could pay me for this or something. XD",
							)}
						</p>
						<p>
							{t(
								"Hice mucho énfasis en la personalización dado que me gustaría tener personajes de series y juegos que me gustasen (ejem ejem Itsuki Nakano...).",
								"I put a lot of emphasis on customization because I'd like to have characters from series and games I like (ahem ahem Itsuki Nakano...).",
							)}
						</p>
					</div>

					<Chapter
						id="contribuir"
						title={t("Contribuir", "Contribute")}
						intro={t(
							<>
								Breaksy es software libre y su código está en GitHub: puedes
								proponer las modificaciones que desees o consultar por tu cuenta
								el código. Para compilarlo necesitas Windows 10 u 11 y el{" "}
								<a href={links.dotnet} target="_blank" rel="noreferrer">
									SDK de .NET 10
								</a>
								.
							</>,
							<>
								Breaksy is free software and its code is on GitHub: you can
								propose any changes you like or browse the code on your own.
								To build it you need Windows 10 or 11 and the{" "}
								<a href={links.dotnet} target="_blank" rel="noreferrer">
									.NET 10 SDK
								</a>
								.
							</>,
						)}
					>
						<ol className="steps">
							<li>
								<b className="num">1</b>
								<span>
									{t(
										<>
											Abre un{" "}
											<a href={links.issues} target="_blank" rel="noreferrer">
												issue
											</a>{" "}
											contando qué quieres cambiar.
										</>,
										<>
											Open an{" "}
											<a href={links.issues} target="_blank" rel="noreferrer">
												issue
											</a>{" "}
											describing what you want to change.
										</>,
									)}
								</span>
							</li>
							<li>
								<b className="num">2</b>
								<span>{t("Haz un fork y trabaja en una rama propia.", "Fork the repository and work on your own branch.")}</span>
							</li>
							<li>
								<b className="num">3</b>
								<span>{t("Abre un pull request que enlace el issue.", "Open a pull request that links the issue.")}</span>
							</li>
						</ol>
						<p className="more-link">
							{t(
								<>
									Antes de tocar código, recomiendo leer{" "}
									<Link to={docsLinks.localDev}>Desarrollo local</Link> y{" "}
									<Link to={docsLinks.architecture}>Arquitectura</Link>.
								</>,
								<>
									Before touching any code, I recommend reading{" "}
									<Link to={docsLinks.localDev}>Local development</Link> and{" "}
									<Link to={docsLinks.architecture}>Architecture</Link>.
								</>,
							)}
						</p>
						<div className="license">
							<h3>{t("Licencia", "License")}</h3>
							<ul className="ticks">
								<li>
									{t(
										<>
											El código es{" "}
											<a href={links.license} target="_blank" rel="noreferrer">
												GPL 3.0
											</a>
											: puedes usarlo, modificarlo y redistribuirlo, también
											cobrando.
										</>,
										<>
											The code is{" "}
											<a href={links.license} target="_blank" rel="noreferrer">
												GPL 3.0
											</a>
											: you can use it, modify it and redistribute it, even
											charging for it.
										</>,
									)}
								</li>
								<li>
									{t(
										"Si distribuyes una versión modificada, publica su código con la misma licencia e indica qué has cambiado.",
										"If you distribute a modified version, publish its source code under the same license and state what you changed.",
									)}
								</li>
								<li>
									{t(
										<>
											Conserva la atribución «Breaksy, de DavidForero22» y el enlace
											al repositorio, también en su «Acerca de» (
											<a href={links.notice} target="_blank" rel="noreferrer">
												término adicional
											</a>
											).
										</>,
										<>
											Keep the attribution “Breaksy, by DavidForero22” and the link
											to the repository, also in its “About” (
											<a href={links.notice} target="_blank" rel="noreferrer">
												additional term
											</a>
											).
										</>,
									)}
								</li>
								<li>
									{t(
										<>
											Los dibujos y sonidos son{" "}
											<a href={links.assetsLicense} target="_blank" rel="noreferrer">
												CC BY-SA 4.0
											</a>
											: cita al autor, indica los cambios y comparte igual.
										</>,
										<>
											The drawings and sounds are{" "}
											<a href={links.assetsLicense} target="_blank" rel="noreferrer">
												CC BY-SA 4.0
											</a>
											: credit the author, indicate the changes and share alike.
										</>,
									)}
								</li>
								<li>
									{t(
										"Lo que aportes con un pull request se publica bajo estas mismas licencias.",
										"Whatever you contribute with a pull request is published under these same licenses.",
									)}
								</li>
							</ul>
						</div>
						<ul className="doc-links">
							<li>
								<Link to={docsLinks.userGuide}>
									{t("Guía de usuario", "User guide")}
									<Icon name="arrow" />
								</Link>
							</li>
							<li>
								<Link to={docsLinks.levels}>
									{t("Niveles de interrupción", "Interruption levels")}
									<Icon name="arrow" />
								</Link>
							</li>
							<li>
								<Link to={docsLinks.index}>
									{t("Toda la documentación", "All the documentation")}
									<Icon name="arrow" />
								</Link>
							</li>
						</ul>
					</Chapter>
				</div>
			</div>
		</>
	);
}
