# Web pública de Breaksy · «Mirar lejos»

React + Vite, con Bun, desplegada en Vercel. Solo en español y con el tema oscuro por defecto.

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
| `/personalizacion` | Personajes y sonidos |
| `/saber-mas` | Contexto, salud visual con fuentes, contribuir, licencia y referencias |
| `/descargas` | Instalador, versión portable e historial de versiones (lee `../version.json`) |

- Personajes: `src/lib/characters.ts`, fuente única para la web y para el paquete «Gato». Nunca se usan los sprites de serie de la aplicación.
- Fuentes científicas: `src/content/refs.ts`. Todas comprobadas en su fuente; no añadir ninguna sin leerla.
- La documentación enlaza a `docs/es` en GitHub.
