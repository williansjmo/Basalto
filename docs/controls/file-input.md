# FileInput

Selector de archivo con zona de drop y entrada hexadecimal, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `fileinput.*` en `themes/components.json` (`surface`, `border`, `borderHover`, `borderFocus`, `radius`, `text`, `mutedText`, `disabledSurface`, `disabledBorder`, `disabledText`, `focusRing`, `focusRingWidth`, `trackHeight`, `trackRadius`, `trackColor`, `valueColor`, `buttonSize`, `buttonRadius`, `buttonSurface`, `buttonBorder`, `buttonHoverSurface`, `iconSize`, `dropZoneSurface`, `dropZoneBorder`, `dropZoneBorderStyle`, `placeholder`, `errorText`, `successText`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Value` | `string?` | `null` | Nombre de archivo seleccionado, enlace bidireccional. |
| `Accept` | `string?` | `null` | Filtro de tipos de archivo (ej. `.pdf,.jpg,.png`). |
| `Multiple` | `bool` | `false` | Permite seleccionar varios archivos. |
| `Label` | `string?` | `null` | Etiqueta accesible asociada. |
| `Placeholder` | `string` | `"Seleccionar archivo"` | Texto cuando no hay archivo seleccionado. |
| `HelperText` | `string?` | `null` | Ayuda mostrada bajo el input. |
| `ErrorText` | `string?` | `null` | Estado de error (`aria-invalid`). |
| `Disabled` | `bool` | `false` | Desactiva el control. |
| `ReadOnly` | `bool` | `false` | Solo lectura (sin botón de examinar). |
| `Required` | `bool` | `false` | Indica requisito obligatorio. |

## Apariencia (Obsidiana + Cobalto)

- Zona de drop sobre `surface.raised` con borde `border.control` y radio `md` (10).
- Botón "Examinar" con superficie `surface.raised` y borde `border.control`.
- Barra de progreso opcional con `trackColor` y `valueColor`.
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Estados deshabilitado (`disabledBorder`/`disabledText`) y error (`danger.default`).
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.FileInput
    @bind-Value="_archivo"
    Label="Documento"
    HelperText="Formatos admitidos: PDF, imagen"
    Accept=".pdf,.jpg,.png"
    Required="true" />
```

## Accesibilidad

- `<input type="file">` con `aria-label` descriptivo.
- `aria-invalid`, `aria-required`, `aria-labelledby`/`aria-describedby`.
- Botón de examinar asociado al input oculto mediante `<label for>`.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.FileInput` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-fileinput*` |
| WPF | `Basalto.Wpf.Controls.FileInput` + plantilla en `Themes/Controls.xaml` |
| Windows Forms | `Basalto.WinForms.Controls.FileInput` (owner-draw GDI+) |
| .NET MAUI | `Basalto.Maui.Controls.FileInput` (envuelve `FilePicker` nativo + `ThemeColors`) |
