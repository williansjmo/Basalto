# ColorPicker

Selector de color con paleta, matiz y entrada hexadecimal, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `colorpicker.*` en `themes/components.json` (`surface`, `border`, `borderHover`, `borderFocus`, `radius`, `text`, `mutedText`, `disabledSurface`, `disabledBorder`, `disabledText`, `focusRing`, `focusRingWidth`, `swatchSize`, `swatchRadius`, `hueSliderHeight`, `previewSize`, `textInputRadius`, `dataSeries`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Color` / `Value` | `string?` | `null` | Color seleccionado en formato hexadecimal (`#RRGGBB`), enlace bidireccional. |
| `Label` | `string?` | `null` | Etiqueta accesible asociada. |
| `Placeholder` | `string` | `"#2D5BFF"` | Texto cuando no hay color seleccionado. |
| `HelperText` | `string?` | `null` | Ayuda mostrada bajo el input. |
| `ErrorText` | `string?` | `null` | Estado de error (`aria-invalid`). |
| `Disabled` | `bool` | `false` | Desactiva todo el selector. |
| `ReadOnly` | `bool` | `false` | Solo lectura (sin controles de incremento ni selector de muestra). |

## Apariencia (Obsidiana + Cobalto)

- Contenedor sobre `surface.raised` con borde `border.control` y radio `md` (10).
- Previsualización de color con borde `border.control`.
- Deslizador de matiz (`hue`) y muestra de color (`swatchSize`, `swatchRadius`).
- Paleta de muestrama rápida basada en `dataSeries`.
- Estados deshabilitado (`disabledBorder`/`disabledText`) y error (`danger.default`).
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.ColorPicker
    @bind-Color="_color"
    Label="Color principal"
    HelperText="Formato hexadecimal #RRGGBB"
    Required="true" />
```

## Accesibilidad

- Controles de entrada con `aria-label` descriptivos.
- `aria-invalid`, `aria-required`, `aria-labelledby`/`aria-describedby`.
- Navegación por teclado y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.ColorPicker` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-colorpicker*` |
| WPF | `Basalto.Wpf.Controls.ColorPicker` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.ColorPicker` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.ColorPicker` (controles nativos + `ThemeColors`) |
