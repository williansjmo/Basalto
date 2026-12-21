# CheckBox

Casilla de selección booleana basada en `<input type="checkbox">` nativo, con etiqueta opcional, estado indeterminado y tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/check-box`
- **Galería Razor:** `/controls/check-box`
- **Componente:** `Basalto.Blazor.Components.CheckBox`
- **Tamaño:** `Basalto.Core.Controls.CheckBoxSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` / `ValueChanged` | `bool` / `EventCallback<bool>` | `false` | Enlace bidireccional del estado marcado. |
| `Indeterminate` | `bool` | `false` | Estado visual indeterminado (`aria-checked="mixed"`). |
| `Size` | `CheckBoxSize` | `Medium` | Caja de `16`, `20` o `24` px. |
| `Label` | `string?` | — | Si se indica, la casilla se envuelve en `<label>` con el texto. |
| `Disabled` | `bool` | `false` | Deshabilita la interacción y aplica estilos de deshabilitado. |
| `Name`, `InputId` | `string?` | id estable | Atributos nativos `name` e `id`. |

Los atributos adicionales se renderizan sobre el `<input>` nativo (por ejemplo `aria-label` cuando no hay etiqueta visible).

## Accesibilidad

- `<label>` implícito cuando hay texto; el `<input>` conserva semántica nativa y foco por teclado (Espacio).
- `aria-checked` refleja `true`, `false` o `mixed`.
- La caja visual es decorativa (`aria-hidden="true"`); el foco visible se dibuja en `.bsl-checkbox__box` mediante `:focus-visible`.
- Paleta de Alto Contraste con `Field`, `FieldText`, `Highlight`, `HighlightText` y `GrayText`.
- Movimiento reducido respetado en las transiciones del marcador.

## Ejemplo

```razor
<CheckBox @bind-Value="_accept" Label="Aceptar términos" />
<CheckBox Value="true" Indeterminate="true" Label="Selección parcial" />
<CheckBox Disabled="true" Label="No disponible" />
```

## CSS y tokens

Clases: `.bsl-checkbox-wrapper`, `.bsl-checkbox-wrapper--sm|md|lg`, `.bsl-checkbox`, `.bsl-checkbox--sm|md|lg`, `.bsl-checkbox--indeterminate`, `.bsl-checkbox__box`, `.bsl-checkbox__box--sm|md|lg`, `.bsl-checkbox__checkmark`, `.bsl-checkbox__indeterminate`, `.bsl-checkbox__label`.

Tokens en `themes/components.json`: `checkbox.size.*`, `checkbox.radius`, `checkbox.focus-ring-width`, `checkbox.border`, `checkbox.border-hover`, `checkbox.border-focus`, `checkbox.checkmark`, `checkbox.disabled-*`, `checkbox.indeterminate-*`.
