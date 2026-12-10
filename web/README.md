# Web pública de Breaksy

Sitio en React + Vite. Se gestiona con [Bun](https://bun.sh) y se despliega en Vercel.

## Comandos

```powershell
cd web
bun install
bun run dev        # http://localhost:5173
bun run build      # comprueba tipos y genera dist/
bun run preview    # sirve dist/ en local
```

## De dónde sale el contenido

La web no copia nada del resto del repositorio; lo lee en el momento de compilar:

| Qué | De dónde |
|---|---|
| Documentación | `docs/es/*.md` y `docs/en/*.md` (lista y rutas en `src/docs/registry.ts`) |
| Historial de versiones | `version.json` (cada versión lleva `changes.es` y `changes.en`) |
| Imágenes del personaje | `assets/character/fallback/*.png` |

Al actualizar un `.md` de `docs/` se actualiza la web. Los diagramas `mermaid` se dibujan con los colores de la web.

## Estructura

```
web/
├── design/            # Exploración visual (propuestas.html), no forma parte del sitio
├── public/            # Favicon
├── src/
│   ├── app/           # Rutas, layout y preferencias (tema, personaje)
│   ├── components/    # Fila de libreta, cabecera, pie, personaje, markdown...
│   ├── content/       # Textos de la web por idioma (es.tsx; en.tsx más adelante)
│   ├── docs/          # Registro de documentos y adaptación de los .md
│   ├── lib/           # Enlaces, versiones, imágenes del personaje
│   ├── pages/         # Inicio, Saber más, Documentación, 404
│   └── styles/        # tokens.css (identidad Cuaderno), base, libreta, docs
├── index.html
├── vite.config.ts
└── vercel.json
```

## Diseño

Identidad "Cuaderno", la misma que la app (`src/Themes/Cuaderno.*.xaml`): papel, tinta, rayado azul y margen rojo. Todo el texto cae sobre una línea de 32 px (`--line`); a la izquierda de la línea roja van las notas a mano del personaje (Patrick Hand), y el personaje vive en la esquina inferior derecha, como en la app.

## Despliegue en Vercel

- **Root Directory**: `web`.
- Deja activada la opción *Include files outside of the Root Directory in the Build Step*: la compilación lee `../docs`, `../assets` y `../version.json`.
- `vercel.json` ya define la instalación (`bun install`), la compilación (`bun run build`) y la reescritura de rutas a `index.html`.
