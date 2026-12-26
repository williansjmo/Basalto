# Slider

Deslizador para seleccionar un valor numérico dentro de un rango, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `slider.*` en `themes/components.json` (`surface`, `border`, `borderHover`, `borderFocus`, `radius`, `text`, `mutedText`, `disabledSurface`, `disabledBorder`, `disabledText`, `focusRing`, `focusRingWidth`, `trackHeight`, `trackRadius`, `trackColor`, `thumbSize`, `thumbRadius`, `thumbColor`, `valueColor`, `tickSize`, `tickColor`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Value` | `double` | `0` | Valor seleccionado, enlace bidireccional. |
| `Minimum` | `double` | `0` | Valor mínimo. |
| `Maximum` | `double` | `100` | Valor máximo. |
| `Step` | `double` | `1` | Incremento de paso. |
| `Vertical` | `bool` | `false` | Apila el deslizador en vertical cuando es `true`. |
| `Disabled` | `bool` | `false` | Desactiva el deslizador. |

## Apariencia (Obsidiana + Cobalto)

- Pista sobre `surface.raised`/`trackColor` con borde `border.hairline`.
- Barra de progreso en `valueColor` (`selection.indicator`).
- Thumb (control deslizante) en `thumbColor`.
- Foco con halo (`focus.halo`) y anillo `focus.ring`.
- Estados deshabilitado (`disabledBorder`/`disabledText`) y error opcional.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.Slider
    @bind-Value="_valor"
    Minimum="0"
    Maximum="100"
    Step="1"
    Vertical="false" />
```

## Accesibilidad

- `role="slider"` con `aria-valuemin`, `aria-valuemax`, `aria-valuenow`.
- Navegación por teclado (flechas, Inicio, Fin) y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.Slider` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-slider*` |
| WPF | `Basalto.Wpf.Controls.Slider` (estilo sobre `Slider` nativo) |
| Windows Forms | `Basalto.WinForms.Controls.Slider` (wrapper sobre `TrackBar` nativo) |
| .NET MAUI | `Basalto.Maui.Controls.Slider` (pista y pulgar propios + `ThemeColors`, horizontal y vertical) |
