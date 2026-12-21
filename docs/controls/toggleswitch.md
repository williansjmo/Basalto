# ToggleSwitch

Interruptor booleano de encendido/apagado basado en `<input type="checkbox" role="switch">` nativo, con etiqueta opcional y tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/toggle-switch`
- **Galería Razor:** `/controls/toggle-switch`
- **Componente:** `Basalto.Blazor.Components.ToggleSwitch`
- **Tamaño:** `Basalto.Core.Controls.ToggleSwitchSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` / `ValueChanged` | `bool` / `EventCallback<bool>` | `false` | Enlace bidireccional del estado activado. |
| `Size` | `ToggleSwitchSize` | `Medium` | Pista y pulgar de `28×16`/`12`, `36×20`/`16` o `44×24`/`20` px. |
| `Label` | `string?` | — | Si se indica, el interruptor se envuelve en `<label>` con el texto. |
| `Disabled` | `bool` | `false` | Deshabilita la interacción y aplica estilos de deshabilitado. |
| `Name`, `InputId` | `string?` | id estable | Atributos nativos `name` e `id`. |

Los atributos adicionales se renderizan sobre el `<input>` nativo.

## Accesibilidad

- Semántica `role="switch"` con `aria-checked` sincronizado con `Value`.
- `<label>` implícito cuando hay texto; activación con Espacio y foco visible en la pista.
- Pista y pulgar decorativos (`aria-hidden="true"`).
- Alto Contraste con `Field`, `FieldText`, `Highlight`, `HighlightText` y `GrayText`.
- Movimiento reducido desactiva las transiciones de pista y pulgar.

## Ejemplo

```razor
<ToggleSwitch @bind-Value="_notifications" Label="Notificaciones" />
<ToggleSwitch Size="ToggleSwitchSize.Large" Value="true" Label="Modo compacto" />
<ToggleSwitch Disabled="true" Label="No disponible" />
```

## CSS y tokens

Clases: `.bsl-toggle-wrapper`, `.bsl-toggle-wrapper--sm|md|lg`, `.bsl-toggle`, `.bsl-toggle--sm|md|lg`, `.bsl-toggle__track`, `.bsl-toggle__track--sm|md|lg`, `.bsl-toggle__thumb`, `.bsl-toggle__label`.

Tokens en `themes/components.json`: `toggleswitch.track-width.*`, `toggleswitch.track-height.*`, `toggleswitch.thumb-size.*`, `toggleswitch.radius`, `toggleswitch.focus-ring-width`, `toggleswitch.track-on`, `toggleswitch.track-on-hover`, `toggleswitch.track-off`, `toggleswitch.track-off-hover`, `toggleswitch.track-disabled`, `toggleswitch.thumb`, `toggleswitch.thumb-disabled`, `toggleswitch.label`, `toggleswitch.disabled-label`, `toggleswitch.border-focus`.
