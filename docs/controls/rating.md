# Rating

Valoración con estrellas y selección de valor numérico, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `rating.*` en `themes/components.json` (`surface`, `border`, `radius`, `text`, `mutedText`, `disabledText`, `focusRing`, `focusRingWidth`, `starSize`, `starRadius`, `starGap`, `valueColor`, `valueText`, `emptyColor`, `hoverColor`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Value` | `double` | `0` | Valor seleccionado (0 a Max), enlace bidireccional. |
| `Max` | `int` | `5` | Número máximo de estrellas. |
| `Size` | `RatingSize` | `Medium` | Densidad visual (`Small`, `Medium`, `Large`). |
| `ReadOnly` | `bool` | `false` | Solo lectura (sin interacción). |
| `Disabled` | `bool` | `false` | Desactiva el control. |
| `Label` | `string?` | `null` | Etiqueta accesible asociada. |

## Apariencia (Obsidiana + Cobalto)

- Estrellas vacías en `emptyColor` (`border.hairline`).
- Estrellas seleccionadas en `valueColor` (`selection.indicator`).
- Estrellas con medio relleno para valores fraccionarios.
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Estados deshabilitado (`disabledText`) y hover (`hoverColor`).
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.Rating
    @bind-Value="_valor"
    Max="5"
    Size="Basalto.Core.Controls.RatingSize.Medium" />
```

## Accesibilidad

- `role="slider"` con `aria-valuemin`, `aria-valuemax`, `aria-valuenow`.
- Cada estrella tiene `aria-label` con su valor.
- Navegación por teclado y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.Rating` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-rating*` |
| WPF | `Basalto.Wpf.Controls.Rating` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.Rating` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.Rating` (estrellas vectoriales + `ThemeColors`) |
