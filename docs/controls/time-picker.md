# TimePicker

Selector de hora con controles de incremento y selección única, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `timepicker.*` en `themes/components.json` (`surface`, `border`, `borderHover`, `borderFocus`, `radius`, `text`, `mutedText`, `disabledSurface`, `disabledBorder`, `disabledText`, `focusRing`, `focusRingWidth`, `hourSurface`, `hourText`, `hoverSurface`, `incrementIcon`, `decrementIcon`, `timeSize`, `headerFontSize`, `timeFontSize`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Time` | `TimeSpan?` | `null` | Hora seleccionada (enlace bidireccional). |
| `Size` | `TimePickerSize` | `Medium` | Densidad visual (`Small`, `Medium`, `Large`). |
| `Label` | `string?` | `null` | Etiqueta accesible asociada. |
| `Placeholder` | `string` | `"Seleccionar hora"` | Texto cuando no hay hora seleccionada. |
| `HelperText` | `string?` | `null` | Ayuda mostrada bajo el input. |
| `ErrorText` | `string?` | `null` | Estado de error (`aria-invalid`). |
| `IsRequired` | `bool` | `false` | Indica requisito obligatorio. |
| `IsReadOnly` | `bool` | `false` | Solo lectura (sin controles de incremento). |

## Apariencia (Obsidiana + Cobalto)

- Contenedor sobre `surface.raised` con borde `border.control` y radio `md` (10).
- Botones de incremento/decremento con foco y halo (`focus.halo`).
- Hora seleccionada resaltada en `hourSurface`/`hourText`.
- Estados deshabilitado/solo lectura en borde `border.hairline` y superficie `surface.sunken`.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.TimePicker
    @bind-Time="_hora"
    Label="Hora de entrega"
    HelperText="Formato HH:mm"
    Required="true"
    Size="Basalto.Core.Controls.TimePickerSize.Medium" />
```

## Accesibilidad

- Controles de incremento con `aria-label` descriptivos.
- `aria-invalid`, `aria-required`, `aria-labelledby`/`aria-describedby`.
- Navegación por teclado y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.TimePicker` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-timepicker*` |
| WPF | `Basalto.Wpf.Controls.TimePicker` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.TimePicker` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.TimePicker` (envuelve el nativo + `ThemeColors`) |
