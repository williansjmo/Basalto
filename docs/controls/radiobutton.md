# RadioButton

Opción excluyente dentro de un grupo basada en `<input type="radio">` nativo, con etiqueta opcional y tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/radio-button`
- **Galería Razor:** `/controls/radio-button`
- **Componente:** `Basalto.Blazor.Components.RadioButton`
- **Tamaño:** `Basalto.Core.Controls.RadioButtonSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` / `ValueChanged` | `bool` / `EventCallback<bool>` | `false` | Estado seleccionado; el callback se invoca con `true` al seleccionar. |
| `Name` | `string` | — | **Obligatorio** (`[EditorRequired]`); comparte grupo entre radios con el mismo valor. |
| `Size` | `RadioButtonSize` | `Medium` | Círculo de `16`, `20` o `24` px. |
| `Label` | `string?` | — | Si se indica, el radio se envuelve en `<label>` con el texto. |
| `Disabled` | `bool` | `false` | Deshabilita la interacción y aplica estilos de deshabilitado. |
| `InputId` | `string?` | id estable | Atributo nativo `id`. |

Los atributos adicionales se renderizan sobre el `<input>` nativo.

## Accesibilidad

- Los radios con el mismo `Name` forman un grupo nativo con navegación por flechas y un único `Tab` por grupo.
- Use un contenedor con `role="radiogroup"` y `aria-labelledby` para nombrar el grupo.
- `aria-hidden="true"` en el círculo decorativo; el foco visible se dibuja mediante `:focus-visible`.
- Paleta de Alto Contraste con `Field`, `FieldText`, `Highlight`, `HighlightText` y `GrayText`.
- Movimiento reducido respetado en las transiciones del punto.

## Ejemplo

```razor
<div role="radiogroup" aria-labelledby="plan-title">
    <h2 id="plan-title">Plan</h2>
    <RadioButton Name="plan" Label="Básico"
                 Value="@(_plan == "basico")"
                 ValueChanged="@(v => { if (v) { _plan = "basico"; } })" />
    <RadioButton Name="plan" Label="Estándar"
                 Value="@(_plan == "estandar")"
                 ValueChanged="@(v => { if (v) { _plan = "estandar"; } })" />
</div>
```

## CSS y tokens

Clases: `.bsl-radio-wrapper`, `.bsl-radio-wrapper--sm|md|lg`, `.bsl-radio`, `.bsl-radio--sm|md|lg`, `.bsl-radio__circle`, `.bsl-radio__circle--sm|md|lg`, `.bsl-radio__dot`, `.bsl-radio__label`.

Tokens en `themes/components.json`: `radiobutton.size.*`, `radiobutton.radius`, `radiobutton.focus-ring-width`, `radiobutton.border`, `radiobutton.border-hover`, `radiobutton.border-focus`, `radiobutton.dot`, `radiobutton.disabled-*`.
