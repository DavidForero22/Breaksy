# Investigación: adaptar Breaksy a Linux y Mac

Fecha: 20 de diciembre de 2026. Amplía [el estudio del 12 de diciembre](estudio-linux-mac.md).
El análisis sale de leer el código y fuentes públicas. Después se hizo el primer paso de la recomendación
(ver "Hecho"); de la aplicación en sí no se ha probado nada en Linux ni en Mac.

## Respuesta corta

**Sí se puede adaptar.** Todo lo que hace Breaksy tiene equivalente en Linux y Mac salvo una cosa: el
bloqueo de teclado tal como es en Windows.

| Sistema | ¿Viable? | Bloqueo de teclado | Lo que frena |
|---|---|---|---|
| Linux | Sí | Solo **suave**: pantalla de descanso que recibe las teclas | Reescribir la interfaz y probar en cada escritorio |
| Mac | Sí, técnicamente | Real, con permisos | No hay Mac donde probar; sin pagar 99 USD/año la instalación y los permisos son incómodos |

**Cambio respecto al estudio anterior:** decía que en Wayland el bloqueo no es posible. Sigue siendo
cierto que una app normal no puede quedarse con el teclado en segundo plano, pero hay una vía intermedia
que no se valoró: poner una ventana a pantalla completa con el foco y pedir al escritorio que no
atienda sus atajos. Es lo que hace [Safe Eyes](https://github.com/slgobinath/SafeEyes), un programa de
descansos para Linux.

## Función por función

| Función de Breaksy | Linux | Mac |
|---|---|---|
| Máquina de estados, ajustes, idiomas, packs | Sí, tras corregir las rutas (ver más abajo) | Igual |
| Personaje transparente en la esquina, siempre encima | Probable mediante XWayland; por probar | Sí; por probar sobre apps a pantalla completa |
| Ventana de opciones y aviso central | Como el personaje | Sí |
| Menú del personaje | Sí | Sí |
| Icono en la bandeja | Sí; GNOME puede necesitar la extensión AppIndicator | Sí; el clic abre el menú, no hay evento de clic |
| Notificaciones de la bandeja | Hay que resolverlas aparte | Hay que resolverlas aparte |
| Sonidos (mp3 y wav) | Sí, con una biblioteca | Sí |
| Arrancar con el sistema | `~/.config/autostart` | LaunchAgent |
| Tema claro y oscuro | Lo detecta Avalonia | Lo detecta Avalonia |
| Arrastrar archivos y guardar packs | Sí | Sí |
| Actualizarse sola | Sí, AppImage | Sí, pero Velopack exige firmar y notarizar |
| Bloquear el teclado | Solo suave | Sí, con permisos |

## El bloqueo de teclado

### Linux

| Vía | Qué consigue | Problema | Valoración |
|---|---|---|---|
| **A. Pantalla de descanso + inhibir atajos** | Las teclas van a Breaksy en vez de a tus programas | Se puede salir; GNOME puede pedir permiso | **Recomendada** |
| B. Captura de X11 | Bloqueo real | Solo en sesiones X11, que GNOME 50 ya no tiene | No |
| C. Leer `/dev/input` (evdev) | Bloqueo real en cualquier escritorio | Requiere configurar permisos; abre la puerta a que otros programas lean el teclado | No |
| D. Bloquear la sesión (`loginctl lock-session`) | Bloqueo total | Pide contraseña al volver y oculta al personaje | Posible como opción extra |
| E. Protocolo de bloqueo de sesión de Wayland | Bloqueo total | [GNOME y KDE no lo admiten](https://wayland.app/protocols/ext-session-lock-v1) | No |

Sobre la vía A:

- El [protocolo de inhibir atajos](https://wayland.app/protocols/keyboard-shortcuts-inhibit-unstable-v1)
  figura como admitido en GNOME y KDE. Solo actúa mientras la ventana tiene el foco, y el escritorio
  puede reservarse combinaciones de salida.
- Safe Eyes [hace justo esto](https://raw.githubusercontent.com/slgobinath/SafeEyes/master/safeeyes/ui/break_screen.py):
  en X11 captura el teclado y en Wayland depende del foco y de la inhibición.
- En GNOME puede salir un diálogo de permiso. Una [propuesta abierta en Safe Eyes](https://github.com/slgobinath/SafeEyes/pull/903)
  dice que aparece en cada descanso; quien la revisó solo lo vio la primera vez.
- Obliga a cambiar el diseño: hoy el ratón queda libre y la pantalla no se tapa. Con esta vía habría que
  cubrir todos los monitores para que no se pueda hacer clic en otro programa.
- Avalonia no ofrece esta inhibición, que yo haya visto: habría que llamar a Wayland o X11 desde código
  propio. Es lo primero que habría que prototipar.

Como la app usaría XWayland (ver abajo), hay que comprobar que la inhibición y el foco funcionan desde
ahí. Es la mayor incógnita de Linux.

### Mac

- Se hace con `CGEventTap` en modo activo, el equivalente directo del gancho de Windows.
- Necesita el permiso de Accesibilidad. Algunos proyectos dicen que también Monitorización de entrada
  (observaciones de usuarios, no documentación de Apple).
- Si otro programa activa la entrada segura (campos de contraseña, algunas terminales), el bloqueo
  [deja de recibir las teclas](https://developer.apple.com/library/archive/technotes/tn2150/_index.html).
- Sin firma de Apple, el permiso queda ligado a la compilación exacta y
  [se pierde al actualizar](https://nosleeplab.com/notes/axisprocesstrusted-false-after-rebuild-ad-hoc-signing).
  Un certificado propio fijo podría evitarlo; no está confirmado.

## Ventanas en Linux

Wayland [no deja que una app decida dónde poner sus ventanas](https://avaloniaui.net/blog/bringing-wayland-support-to-avalonia),
y el personaje en la esquina depende de eso. La salida es XWayland: el soporte nativo de Wayland de
Avalonia 12.1 es [experimental y hay que activarlo a propósito](https://avaloniaui.net/blog/release-12-1),
así que basta con no activarlo. Varios proyectos cuentan que en XWayland funcionan la posición y el
"siempre encima", pero son testimonios, no una garantía.

## Qué habría que modificar

El código suma unas 7.400 líneas de C# y XAML.

### Hecho

- La lógica sin interfaz está en `core/` (`Breaksy.Core`, `net10.0`). Sus pruebas puntuales pasan en
  Windows y en Ubuntu (WSL): carpetas, búsqueda de sonidos, exportar e importar packs y el ciclo de estados.
- Los fallos de rutas de la tabla siguiente están corregidos.

### Fallos de rutas fuera de Windows (corregidos)

Las rutas usan `\`, que en Linux y Mac es un carácter normal del nombre y no separa carpetas:

| Archivo | Qué pasaría |
|---|---|
| `src/Services/AssetPaths.cs` (`CustomizableFolders`) | Se crearían carpetas llamadas literalmente `character\idle` |
| `src/Services/SoundService.cs` (claves como `awaken\from_idle`) | No encontraría los sonidos |
| `src/ViewModels/CharacterEditorViewModel.cs` | El editor guardaría en carpetas equivocadas |
| `src/Services/PackService.cs` (importar zip) | Compara `/` con `\`: los packs importados perderían todos sus archivos |

Las claves de sonidos silenciados se siguen guardando en `settings.json` con `\`; solo se convierten al
construir rutas (`AssetPaths.ToLocalPath`), así que nadie pierde sus ajustes.

### Piezas que se reescriben

| Hoy | Sustituto |
|---|---|
| `KeyboardHookService`, `KeyboardHookNative` | Una interfaz común y una implementación por sistema |
| `TrayIconService`, `TrayMenuRenderer` (WinForms y GDI) | `TrayIcon` de Avalonia; el menú pierde el dibujo propio |
| `MediaPlayer` en `SoundService` | Biblioteca de audio. [Aural](https://www.nuget.org/packages/Aural) (MIT, mp3 y wav) es candidata, pero tiene muy poco uso |
| `StartupService` (registro) | Archivo `.desktop` o LaunchAgent |
| `ThemeService` (registro, `SystemEvents`) | Variantes de tema de Avalonia |
| `WindowAnimationHelper`, `MaximizeButtonHelper` | Decoración nativa o de Avalonia |
| `SystemParameters.WorkArea` | `Screens` de Avalonia |
| `MessageBox` | Ventana propia (Avalonia no trae una) |
| Fuente "Segoe MDL2 Assets" (botones de ventana y editor) | Iconos vectoriales |
| `app.manifest`, `net10.0-windows` | `net10.0` |

### La interfaz

Es la parte grande. En `Themes` y `Views` hay unos 60 estilos, 36 plantillas de control, 32 `Trigger`,
29 `DataTrigger` y 4 `MultiDataTrigger`. [Avalonia sustituye los `Trigger` por selectores y
pseudoclases](https://docs.avaloniaui.net/docs/migration/wpf/styling), y para `DataTrigger`
[no hay equivalente directo](https://docs.avaloniaui.net/docs/migration/wpf/). También cambian las
`DependencyProperty` y las sombras.

### Publicación

- **Linux:** se puede empaquetar desde Windows. Velopack genera un
  [AppImage que se actualiza solo](https://docs.velopack.io/packaging/operating-systems/linux).
- **Mac:** [no se puede empaquetar desde Windows](https://docs.velopack.io/packaging/cross-compiling).
  Los [ejecutores macOS de GitHub son gratis en repositorios públicos](https://docs.github.com/en/actions/reference/runners/github-hosted-runners).
  Velopack [exige firma y notarización](https://docs.velopack.io/packaging/signing); eso pide el programa
  de Apple, [99 USD al año](https://developer.apple.com/programs/enroll/). Sin él, cada usuario tiene que
  [aprobar la app en Ajustes del Sistema](https://support.apple.com/102445) y las actualizaciones
  automáticas quedan sin garantía.

## Contexto que conviene saber

- GNOME 48 y posteriores ya traen [recordatorios de descanso integrados](https://help.gnome.org/gnome-help/shell-wellbeing.html).
  Allí Breaksy competiría con algo que viene de serie; su baza sería el personaje.
- [Stretchly](https://hovancik.net/stretchly/about/), multiplataforma, tiene limitaciones conocidas en
  Wayland con sus atajos.

## Recomendación

1. **Hecho:** separar la lógica en un proyecto `net10.0` sin interfaz y corregir las rutas.
2. **Antes de reescribir nada:** un prototipo pequeño en Avalonia, probado en una máquina virtual con
   Ubuntu y Kubuntu, que responda a tres preguntas:
   - ¿El personaje queda en la esquina y encima?
   - ¿La pantalla de descanso retiene el teclado? ¿Sale el diálogo en GNOME cada vez?
   - ¿Aparece el icono de bandeja y suenan los audios?
3. **Si las tres salen bien:** migrar a una sola app Avalonia, primero igualando Windows.
4. **Mac:** dejarlo hasta tener un Mac, propio o de alguien que quiera probar.

Si el bloqueo suave no te convence para Linux, no merece la pena portar: quedaría un recordatorio más.

## Resultado del prototipo (20 de diciembre de 2026)

Probado con [`prototype/linux`](../prototype/linux/README.md) en una máquina virtual con Ubuntu (GNOME
sobre Wayland, un solo monitor). El autor confirma que todo funciona; del registro:

- La captura de X11 desde XWayland fue aceptada, sin tocar ningún ajuste de GNOME
  (`xwayland-allow-grabs` sin activar).
- Durante el descanso llegaron a Breaksy Alt+Tab, Alt+F4, Ctrl+Alt+flechas y Suprimir, sin perder el
  foco en ningún momento.
- El sonido (wav) salió por `pw-play`.

**La pantalla de descanso retiene el teclado en este equipo.** Las tres preguntas salen bien.

## Sin comprobar

- Mac.
- La tecla Super: no aparece en el registro.
- Kubuntu (KDE), sesiones X11, varios monitores, un equipo real y sonidos mp3.
- La tecla exacta con la que GNOME y KDE permiten salir de la inhibición.
- Que `loginctl lock-session` bloquee la pantalla en GNOME y KDE.
- Si macOS frena el temporizador de una app en segundo plano (App Nap).
- Si la licencia de macOS permite una máquina virtual en un PC: no pude leer la cláusula.
- Las tablas de wayland.app son de un sitio de terceros.
