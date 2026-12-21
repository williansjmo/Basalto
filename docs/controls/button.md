# Button

Botón de acción estilizado con variantes, tamaños, icono opcional y estados de carga y deshabilitado.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid), estático en Razor SSR, Preview en WPF, Preview en WinForms, Preview en .NET MAUI.
- **Componente:** `Basalto.Blazor.Components.Button`, `Basalto.Wpf.Controls.Button`, `Basalto.WinForms.Controls.Button`, `Basalto.Maui.Controls.Button`.
- **Variantes:** `Basalto.Core.Controls.ButtonVariant` (`Primary`, `Secondary`, `Outline`, `Ghost`, `Danger`).
- **Tamaños:** `Basalto.Core.Controls.ButtonSize` (`Small`, `Medium`, `Large`).

## Parámetros (Blazor/Razor)

| Parámetro | Tipo | Predeterminado | Descripción |
|-----------|------|----------------|-------------|
| `Variant` | `ButtonVariant` | `Primary` | Estilo visual del botón. |
| `Size` | `ButtonSize` | `Medium` | Altura y relleno horizontal (`sm`/`md`/`lg`). |
| `Type` | `string?` | `"button"` | `button`, `submit` o `reset`. |
| `Disabled` | `bool` | `false` | Deshabilita el control (cursor de flecha, fondo atenuado). |
| `Loading` | `bool` | `false` | Muestra un spinner en lugar del contenido y deshabilita el botón. |
| `Icon` | `IconData?` | — | Icono decorativo mostrado junto al label. |
| `IconPlacement` | `ButtonIconPlacement` | `Start` | Posición del icono respecto al texto (`Start`/`End`). |
| `ChildContent` | `RenderFragment?` | — | Contenido o label del botón. |

Los atributos adicionales se renderizan sobre el `<button>` nativo; si incluye `class`, se fusiona con las clases de Basalto.

## Estados visuales (todas las tecnologías interactivas)

| Estado | Comportamiento visual |
|--------|----------------------|
| Habilitado | Fondo del variante activo, cursor de mano (`Hand`). |
| Hover | Fondo con opacidad del estado hover (`AccentHover`, `SurfaceSunken` con opacidad). |
| Presionado | Fondo del estado presionado (`AccentPressed`). |
| Focus | Anillo de foco (`FocusRing`) alrededor del botón. |
| Disabled | Fondo `SurfaceSunken`, texto `OnSurfaceDisabled`, cursor de flecha (`Arrow`). |
| Loading | Spinner en lugar del contenido, deshabilitado, `aria-busy="true"` en web. |

Los estados disabled son consistentes en WPF, WinForms, .NET MAUI y Blazor: fondo atenuado, texto desaturado y borde transparente.

## Accesibilidad

- `<button>` nativo con `type="button"` por defecto; use `type="submit"` o `type="reset"` según corresponda.
- `aria-busy="true"` en estado de carga.
- `aria-disabled="true"` en estado deshabilitado.
- El icono es decorativo (`aria-hidden="true`); use `Label` en `IconButton` para el nombre accesible.
- Alto contraste: `forced-colors` aplica colores del sistema y elimina efectos de sombra.
- Movimiento reducido: transiciones desactivadas con `prefers-reduced-motion` o `data-bsl-motion="reduced"`.

## Ejemplo

```razor
<Button Variant="ButtonVariant.Primary" Size="ButtonSize.Medium">
    Guardar cambios
</Button>

<Button Variant="ButtonVariant.Outline" IsLoading="true">
    Cargando...
</Button>

<Button Variant="ButtonVariant.Danger" Disabled="true">
    Eliminar
</Button>

<IconButton Icon="icon-trash" Label="Eliminar elemento" Variant="ButtonVariant.Danger" />
```

## CSS y tokens

Clases: `.bsl-button`, `.bsl-button--primary|secondary|outline|ghost|danger`, `.bsl-button--sm|md|lg`, `.bsl-button--loading`, `.bsl-button--disabled`.

Tokens en `themes/components.json`: `button.height.*`, `button.padding-inline.*`, `button.radius`, `button.focus-ring-width`, `button.surface`, `button.border`, `button.border-hover`, `button.border-focus`, `button.label`, `button.disabled-*`, `button.error-*`.
