# Badge

Etiqueta breve basada en `<span>` para estados, categorías o conteos, con tonos semánticos y tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/badge`
- **Galería Razor:** `/controls/badge`
- **Componente:** `Basalto.Blazor.Components.Badge`
- **Tonos:** `Basalto.Core.Controls.BadgeTone` (`Neutral`, `Accent`, `Success`, `Warning`, `Danger`, `Info`)
- **Tamaños:** `Basalto.Core.Controls.BadgeSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Tone` | `BadgeTone` | `Neutral` | Tono semántico que selecciona contenedor y texto. |
| `Size` | `BadgeSize` | `Medium` | Densidad: relleno horizontal y tamaño de fuente (`sm`/`md`/`lg`). |
| `ChildContent` | `RenderFragment?` | — | Texto o contenido corto de la etiqueta. |

Los atributos adicionales se renderizan sobre el `<span>` raíz; si incluye `class`, se fusiona con las clases de Basalto.

## Accesibilidad

- Use texto breve y autoexplicativo; para conteos que dependen del contexto añada `aria-label` (por ejemplo, `aria-label="3 notificaciones"`).
- El color no es el único indicador: incluya una palabra de estado además del tono.
- Solo lectura para tecnologías de asistencia (sin foco ni interacción propios).
- Alto contraste: `forced-colors` aplica fondo `Canvas`, texto `CanvasText` y borde visible.

## Ejemplo

```razor
<Badge Tone="BadgeTone.Success">Activo</Badge>
<Badge Tone="BadgeTone.Warning" Size="BadgeSize.Small">Pendiente</Badge>
<Badge Tone="BadgeTone.Accent" aria-label="3 notificaciones">3</Badge>
```

## CSS y tokens

Clases: `.bsl-badge`, `.bsl-badge--sm|md|lg`, `.bsl-badge--neutral|accent|success|warning|danger|info`.

Tokens en `themes/components.json`: `badge.radius`, `badge.padding-block`, `badge.padding-inline.*`, `badge.font-size.*`, `badge.{neutral,accent,success,warning,danger,info}-{container,content}`.
