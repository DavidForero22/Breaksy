# Web pública de Breaksy · «Mirar lejos»

React + Vite, con Bun, desplegada en Vercel. En español (la documentación, también en inglés) y con el tema oscuro por defecto.

```powershell
cd web
bun install
bun run dev        # http://localhost:5173
bun run build      # comprueba tipos y genera dist/
bun run build:cat  # regenera el paquete «Gato» en ../assets/packs/gato
```

| Ruta | Página |
|---|---|
| `/` | Inicio |
| `/personalizacion` | Personajes de ejemplo y cómo se personaliza la aplicación |
| `/investigacion` | Salud visual y pausas con fuentes, estudios y referencias |
| `/saber-mas` | La idea de Breaksy, cómo contribuir y licencia |
| `/descargas` | Instalador, versión portable e historial de versiones (lee `../version.json`) |
| `/docs/<es\|en>/<documento>` | Documentación: lista de documentos, índice del archivo y buscador |

- Personajes: `src/lib/characters.ts`, fuente única para la web y para el paquete «Gato». Nunca se usan los sprites de serie de la aplicación.
- Fuentes científicas: `src/content/refs.ts`. Todas comprobadas en su fuente; no añadir ninguna sin leerla.
- Idioma: el selector ES/EN de la cabecera está en todas las páginas y se guarda (`src/app/prefs.tsx`), pero solo la documentación está traducida.
- Documentación: se lee de `../docs/es` y `../docs/en` al compilar (`src/content/docs.ts`); se edita solo allí. Los dos idiomas deben tener los mismos apartados en el mismo orden.
