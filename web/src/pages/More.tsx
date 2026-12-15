// SPDX-License-Identifier: GPL-3.0-only
// Copyright (C) 2026 DavidForero22
// Additional term under GPL section 7(b): see NOTICE.

import { Link } from "react-router-dom";
import { Chapter } from "../components/Chapters";
import { Icon } from "../components/Icon";
import { docsLinks, links } from "../lib/links";
import { useTitle } from "../lib/useTitle";

export function More() {
	useTitle("Saber más · Breaksy");
	return (
		<>
			<section className="page-hero" aria-labelledby="pr-title">
				<div className="wrap">
					<h1 id="pr-title">Saber más.</h1>
					<p className="lead">De dónde sale Breaksy y cómo colaborar.</p>
				</div>
			</section>

			<div className="wrap more-solo">
				<div className="more-col">
					<h2>Origen</h2>
					<div className="paragraph">
						<h3>El problema</h3>
						<p>
							Esta idea nació durante una época dura de mi vida, entre febrero y
							mayo de 2026. Durante esos meses, estaba preparando mi Proyecto de
							Fin de Curso (PFC) para la Formación Profesional en Desarrollo de
							Aplicaciones Web (DAW) a la par que realizaba mis prácticas en
							empresas.
						</p>
						<p>
							Fui muy exigente con mi PFC (Chaos INC.), acabando haciendo
							jornadas de <i>13-14 horas diarias</i> trabajando durante semanas
							y meses. Evidentemente esto se vio reflejado en mi salud y mi
							vista, de hecho me compré unas gafas con lente azul en una óptica
							que sigo usando a día de hoy.
						</p>
						<p>
							En esta misma óptica me recomendaron el método 20-20-20 que
							menciono varias veces en esta web. Me gustó, al final de los días
							no notaba la vista tan cargada y veía bien de nuevo. Sin embargo,
							la forma en que lo hacía era molesta: me ponía un cronómetro en el
							móvil de 20 minutos y cada vez que sonaba, lo reiniciaba.
						</p>
						<p>
							Llegó un punto en el que dejaba de hacerle caso al cronómetro, o
							de plano se me olvidaba reiniciarlo o iniciarlo.
						</p>
					</div>
					<div className="paragraph">
						<h3>La solución</h3>
						<p>
							Pensé... "¿Y si hubiese una forma de OBLIGARME a cumplir con estos
							descansos? Dado que siempre acabo priorizando el trabajo...". Tras
							una investigación técnica de diferentes ideas que se me
							ocurrieron, acabé creando la aplicación que es hoy.
						</p>
						<p>
							Desde el inicio quería que esta aplicación fuese gratuita y de
							código abierto. Cualquier persona con el mismo problema que tenía
							podría usarla y aquellos que tengan conocimiento técnico, podrían
							crear versiones propias o modificar mi versión. No soy una persona
							a la que le guste privatizar sus proyectos, ya me podrían pagar por
							esto o algo. XD
						</p>
						<p>
							Hice mucho énfasis en la personalización dado que me gustaría
							tener personajes de series y juegos que me gustasen (ejem ejem
							Itsuki Nakano...).
						</p>
					</div>

					<Chapter
						id="contribuir"
						title="Contribuir"
						intro={
							<>
								Breaksy es software libre y su código está en GitHub: puedes
								proponer las modificaciones que desees o consultar por tu cuenta
								el código. Para compilarlo necesitas Windows 10 u 11 y el{" "}
								<a href={links.dotnet} target="_blank" rel="noreferrer">
									SDK de .NET 10
								</a>
								.
							</>
						}
					>
						<ol className="steps">
							<li>
								<b className="num">1</b>
								<span>
									Abre un{" "}
									<a href={links.issues} target="_blank" rel="noreferrer">
										issue
									</a>{" "}
									contando qué quieres cambiar.
								</span>
							</li>
							<li>
								<b className="num">2</b>
								<span>Haz un fork y trabaja en una rama propia.</span>
							</li>
							<li>
								<b className="num">3</b>
								<span>Abre un pull request que enlace el issue.</span>
							</li>
						</ol>
						<p className="more-link">
							Antes de tocar código, recomiendo leer{" "}
							<Link to={docsLinks.localDev}>Desarrollo local</Link> y{" "}
							<Link to={docsLinks.architecture}>Arquitectura</Link>.
						</p>
						<div className="license">
							<h3>Licencia</h3>
							<ul className="ticks">
								<li>
									El código es{" "}
									<a href={links.license} target="_blank" rel="noreferrer">
										GPL 3.0
									</a>
									: puedes usarlo, modificarlo y redistribuirlo, también
									cobrando.
								</li>
								<li>
									Si distribuyes una versión modificada, publica su código con
									la misma licencia e indica qué has cambiado.
								</li>
								<li>
									Conserva la atribución «Breaksy, de DavidForero22» y el enlace
									al repositorio, también en su «Acerca de» (
									<a href={links.notice} target="_blank" rel="noreferrer">
										término adicional
									</a>
									).
								</li>
								<li>
									Los dibujos y sonidos son{" "}
									<a
										href={links.assetsLicense}
										target="_blank"
										rel="noreferrer"
									>
										CC BY-SA 4.0
									</a>
									: cita al autor, indica los cambios y comparte igual.
								</li>
								<li>
									Lo que aportes con un pull request se publica bajo estas
									mismas licencias.
								</li>
							</ul>
						</div>
						<ul className="doc-links">
							<li>
								<Link to={docsLinks.userGuide}>
									Guía de usuario
									<Icon name="arrow" />
								</Link>
							</li>
							<li>
								<Link to={docsLinks.levels}>
									Niveles de interrupción
									<Icon name="arrow" />
								</Link>
							</li>
							<li>
								<Link to={docsLinks.index}>
									Toda la documentación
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
