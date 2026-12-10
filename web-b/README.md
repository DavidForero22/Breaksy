# Web pública de Breaksy · diseño B «Mirar lejos»

Rediseño en paralelo a `web/` para poder compararlos. Mismo stack (React + Vite, Bun, Vercel),
otro puerto. Solo en español y con el tema oscuro por defecto.

```powershell
cd web-b
bun install
bun run dev        # http://localhost:5174
bun run build      # comprueba tipos y genera dist/
bun run build:cat  # regenera el paquete «Gato» en ../assets/packs/gato
```

| Ruta | Página |
|---|---|
| `/` | Inicio: ventana, cuatro molestias, demo de 20 s, ciclo y niveles, personalización, descarga |
| `/por-que-descansar` | Salud visual con fuentes, estudios, límites y referencias |
| `/saber-mas` | Contexto, requisitos, contribuir e historial de versiones (lee `../version.json`) |

- Personajes: `src/lib/characters.ts`, fuente única para la web y para el paquete «Gato». Nunca se usan los sprites de serie de la aplicación.
- Fuentes científicas: `src/content/refs.ts`. Todas comprobadas en su fuente; no añadir ninguna sin leerla.
- La documentación enlaza a `docs/es` en GitHub.
