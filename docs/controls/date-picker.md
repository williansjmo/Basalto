# DatePicker

Selector de fecha con calendario mensual, enlace bidireccional y validación, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `datepicker.*` en `themes/components.json` (`surface`, `border`, `borderHover`, `borderFocus`, `radius`, `text`, `mutedText`, `disabledSurface`, `disabledBorder`, `disabledText`, `focusRing`, `focusRingWidth`, `todaySurface`, `todayText`, `selectedSurface`, `selectedText`, `hoverSurface`, `navigationIcon`, `daySize`, `headerFontSize`, `weekdayFontSize`, `dayFontSize`).
- **Escalas:** `Small` (32 DIP), `Medium` (40 DIP), `Large` (48 DIP).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Value` | `DateTime?` | `null` | Fecha seleccionada (enlace bidireccional). |
| `Size` | `DatePickerSize` | `Medium` | Densidad visual. |
| `Label` | `string?` | `null` | Etiqueta accesible asociada. |
| `Placeholder` | `string` | `"Seleccionar fecha"` | Texto cuando no hay fecha seleccionada. |
| `HelperText` | `string?` | `null` | Ayuda mostrada bajo el input. |
| `ErrorText` | `string?` | `null` | Estado de error (`aria-invalid`). |
| `IsRequired` | `bool` | `false` | Indica requisito obligatorio. |
| `IsReadOnly` | `bool` | `false` | Solo lectura (sin edición ni popup). |
| `MinimumDate` / `MaximumDate` | `DateTime` | ±100 años | Rango de fechas seleccionables. |

## Apariencia (Obsidiana + Cobalto)

- Contenedor sobre `surface.raised` con borde `border.control` y radio `md` (10).
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Día de hoy resaltado con borde de acento; día seleccionado con fondo `selection.container` y texto `selection.onContainer`.
- Estados deshabilitado/solo lectura en borde `border.hairline` y superficie `surface.sunken`.
- Calendario con animación de entrada (desactivada con `prefers-reduced-motion`) y ajuste a colores del sistema en `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.DatePicker
    @bind-Value="_fecha"
    Label="Fecha de nacimiento"
    HelperText="Formato DD/MM/AAAA"
    Required="true"
    Size="Basalto.Core.Controls.DatePickerSize.Medium" />
```

## Accesibilidad

- `aria-haspopup="grid"`, `aria-expanded`, `aria-invalid`, `aria-required`, `aria-labelledby`/`aria-describedby`.
- Navegación de meses y selección de día por teclado y ratón/táctil.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.DatePicker` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-datepicker*` |
| WPF | `Basalto.Wpf.Controls.DatePicker` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.DatePicker` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.DatePicker` (envuelve el nativo) |
