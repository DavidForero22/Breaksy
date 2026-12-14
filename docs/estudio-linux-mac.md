# Estudio: llevar Breaksy a Linux y Mac con Avalonia

Fecha: 12 de diciembre de 2026. Condición: **coste cero** (sin licencias, cuentas de pago ni hardware nuevo).
Es un estudio: no se ha cambiado código.

## Recomendación

**No portarla ahora.** Lo que distingue a Breaksy es que obliga a parar (bloquea el teclado), y eso es
justo lo que peor se traslada: en los escritorios Linux actuales no se puede, y en Mac sin pagar es muy
incómodo. Se reescribiría buena parte de la app para ofrecer en esos sistemas poco más que avisos.

Si aun así quieres hacerlo:

- **Linux sí, con el nivel Ligero.** Es gratis de principio a fin.
- **Mac no**, mientras no tengas un Mac donde probarla.

## Qué funcionaría en cada sistema

| Función | Linux (Wayland, lo habitual) | Mac sin cuenta de pago |
|---|---|---|
| Personaje, estados, sonidos, ajustes | Sí | Sí |
| Personaje en la esquina y siempre visible | Probable a través de XWayland; hay que probarlo | Sí |
| Icono en la bandeja | Sí; en GNOME puede requerir una extensión (Ubuntu la trae) | Sí |
| **Bloquear el teclado** | **No** de forma fiable | Sí, con permiso de Accesibilidad que se pierde en cada actualización |
| Instalar | AppImage, sin avisos de firma | Aviso de seguridad; hay que aprobarla en Ajustes del sistema |
| Actualizarse sola | Sí (Velopack) | Sin confirmar |

### El bloqueo de teclado

- **Linux:** GNOME 50 ya no tiene sesión X11 y KDE Plasma 6.8 la elimina. En Wayland, una app no puede
  quedarse con el teclado del resto del sistema. Quedan dos salidas malas: funcionar solo en sesiones
  X11 (cada vez menos) o leer el teclado a nivel de dispositivo, lo que exige configurarlo con `sudo`
  y deja que otros programas del usuario puedan leer lo que se teclea. No recomiendo ninguna.
- **Mac:** se puede con permiso de Accesibilidad. Sin firma de Apple, cada versión nueva cuenta como
  otra app y hay que volver a dar el permiso. Firmar siempre con un mismo certificado propio podría
  evitarlo, pero no he encontrado a nadie que lo confirme.

## Qué habría que hacer

El código suma 5.861 líneas (C# y XAML):

| Parte | Líneas | Trabajo |
|---|---:|---|
| Estados, ajustes, idiomas, rutas de recursos, modelos | 818 | Se reutiliza con ajustes pequeños (el temporizador usa WPF) |
| ViewModels | 1.053 | Adaptar |
| Código de las ventanas | 781 | Adaptar |
| Actualizaciones | 154 | Adaptar |
| **XAML: ventanas, temas y estilos** | **1.968** | **Reescribir**: Avalonia no tiene los `Trigger` de WPF |
| **Teclado, bandeja, sonido, arranque, tema del sistema** | **1.087** | **Reescribir**, con una variante por sistema |

Sustituciones previstas:

| Hoy (Windows) | En Avalonia |
|---|---|
| `MediaPlayer` | Una biblioteca de audio libre; candidata: Aural (MIT), sin probar |
| `NotifyIcon` con menú dibujado a mano | `TrayIcon`; el menú pasa a tener el aspecto de cada sistema, también en Windows |
| Registro de Windows (arranque) | `~/.config/autostart` en Linux, LaunchAgent en Mac |
| Registro y `SystemEvents` (tema) | Detección de tema incluida en Avalonia |

Avalonia es gratuito (MIT). Su producto para ejecutar apps WPF tal cual, Avalonia XPF, es de pago y
queda descartado.

### Una app o dos

Conviene **una sola app Avalonia para todos los sistemas**. Mantener la de WPF para Windows y otra para
el resto obligaría a hacer cada cambio dos veces. La contrapartida es que el riesgo de la migración
recae también sobre los usuarios de Windows, que hoy son todos.

## Publicación

- **Linux:** desde tu Windows. `release.ps1` añadiría un `dotnet publish -r linux-x64` y un
  `vpk [linux] pack`, que genera el AppImage.
- **Mac:** solo se puede empaquetar en macOS. Los ejecutores de GitHub Actions son gratuitos en
  repositorios públicos como el tuyo, así que haría falta un flujo de trabajo. Velopack documenta la
  firma y notarización de Apple como obligatorias, así que publicar sin ellas queda fuera de lo que
  soporta.

## Fases, si sigues adelante

| Fase | Qué se hace | Cómo se comprueba | Sirve aunque pares después |
|---|---|---|---|
| 0 | Pasar de .NET 8 a .NET 10 (**hecho**) | En tu Windows | Sí |
| 1 | Separar la lógica en un proyecto sin interfaz | En tu Windows | Sí |
| 2 | Interfaz en Avalonia, hasta igualar la actual en Windows | En tu Windows | No |
| 3 | Linux: bandeja, arranque, sonido, AppImage | Máquina virtual gratuita (Ubuntu y Kubuntu) | No |
| 4 | Mac | Hace falta un Mac; GitHub solo permite compilar y pruebas automáticas | No |

**Esfuerzo:** mi parte (escribir y compilar) son unas pocas horas en total, repartidas en varias
sesiones. Lo que marcará el calendario es probar en cada sistema, que no puedo hacer yo en Linux ni en
Mac y no sé estimar.

**Coste en dinero:** cero en todas las fases. Lo que no se compra pagando cero es un Mac para probar ni
la firma de Apple.

## Fuentes

- [Avalonia 12.1: soporte nativo de Wayland, opcional](https://avaloniaui.net/blog/release-12-1)
- [Avalonia: posición de ventanas en Wayland](https://avaloniaui.net/blog/bringing-wayland-support-to-avalonia)
- [GNOME 50 sin sesión X11](https://www.theregister.com/2026/03/19/gnome_50/)
- [KDE Plasma elimina la sesión X11](https://planet.kde.org/david-edmundson-2026-06-02-ex-11-prepping-for-plasmas-last-x11-supported-release/)
- [Velopack: compilar para otros sistemas](https://docs.velopack.io/packaging/cross-compiling)
- [Velopack: firma en macOS](https://docs.velopack.io/packaging/signing)
- [Velopack: Linux](https://docs.velopack.io/packaging/operating-systems/linux)
- [Permiso de Accesibilidad perdido al actualizar con firma ad hoc](https://github.com/pathorsAI/parley/issues/75)
- [Ejecutores de GitHub Actions](https://docs.github.com/en/actions/reference/runners/github-hosted-runners)
- [Aural](https://www.nuget.org/packages/Aural)

Lo que no está comprobado y habría que probar antes de comprometerse: el personaje en la esquina y
siempre visible bajo XWayland, la biblioteca de audio y la actualización automática en Mac.
