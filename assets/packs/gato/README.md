# Paquete «Gato»

Un gato dibujado a línea para los 10 estados de Breaksy. Se genera desde
`web-b/src/lib/characters.ts` (el mismo dibujo que usa la web B):

```powershell
cd web-b
bun run build:cat
```

| Archivo | Para qué |
|---|---|
| `gato-sprites.svg` | Hoja con los 10 estados. Cada uno es un `<symbol id="gato-<estado>">`. |
| `svg/gato_<estado>.svg` | Cada estado por separado, para editarlo. |
| `character/<estado>/gato_<estado>.png` | 280×360 con transparencia, listo para la aplicación. |

La aplicación solo admite `.png`, `.jpg`, `.jpeg` y `.gif`, así que para usarlo
hoy se añade cada PNG a la lista de imágenes de su estado en la configuración.
La carpeta `character/` sigue la misma estructura que `assets/character/` por si
más adelante se convierte en un paquete seleccionable.

No usa ni copia los sprites de serie de la aplicación.
