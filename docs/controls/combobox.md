# ComboBox

Selector desplegable de valor único basado en `<select>` nativo estilizado, con etiqueta, placeholder, ayuda, error, tamaños y enlace bidireccional.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/combo-box`
- **Galería Razor:** `/controls/combo-box`
- **Componente:** `Basalto.Blazor.Components.ComboBox`
- **Tamaños:** `Basalto.Core.Controls.ComboBoxSize` (`Small`, `Medium`, `Large`)
- **Opción:** `Basalto.Core.Controls.ComboBoxOption` (`Value`, `Label`, `Disabled`)

> **Alcance actual:** esta entrega usa el desplegable nativo del sistema, que aporta teclado (flechas, Inicio/Fin, Intro/Esc), búsqueda por tecleo y compatibilidad con tecnologías de asistencia sin JavaScript. El popup ARIA personalizado con lista virtualizada queda pospuesto (candidato a 1.1/1.3+ según `docs/PROPUESTA-TECNICA.md`).

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` / `ValueChanged` | `string?` / `EventCallback<string?>` | — | Enlace bidireccional del valor seleccionado; `null` o vacío significa sin selección. |
| `Options` | `IReadOnlyList<ComboBoxOption>` | vacío | Opciones en orden. Los valores deben ser únicos y no vacíos y las etiquetas no vacías (si no, `ArgumentException`). |
| `Placeholder` | `string?` | — | Opción deshabilitada y seleccionada mientras no hay valor. |
| `Size` | `ComboBoxSize` | `Medium` | Altura y relleno horizontal (`32`, `40`, `48` px). |
| `Label` | `string?` | — | Etiqueta asociada mediante `for`/`id`. |
| `HelperText` | `string?` | — | Texto de ayuda bajo el control; se enlaza con `aria-describedby`. |
| `ErrorText` | `string?` | — | Mensaje de error con `role="alert"`; activa `aria-invalid="true"` y el estado de error. |
| `Disabled` | `bool` | `false` | Deshabilita el control e ignora cambios. |
| `Required` | `bool` | `false` | Aplica `required` y `aria-required="true"`. |
| `Name`, `InputId` | `string?` | id único | Atributos nativos `name` e `id` (`InputId` fija el id para SSR/snapshots deterministas). |

Los atributos adicionales se renderizan sobre el `<select>` nativo.

## Accesibilidad

- `<label for>` vinculado al `id` del `<select>`; si no hay etiqueta visible, use `aria-label` mediante atributos adicionales.
- `aria-describedby` enlaza ayuda y error; `aria-invalid="true"` y `role="alert"` en error.
- Las opciones deshabilitadas llevan `disabled` nativo y no pueden seleccionarse mediante teclado.
- El icono de flecha es decorativo (`aria-hidden="true"`); el `<select>` nativo conserva el foco, la navegación por teclado y el anuncio del valor seleccionado.
- Anillo de foco `:focus-visible`, estados hover/disabled con tokens y `@media (forced-colors: active)` para Alto Contraste.
- Transiciones desactivadas con `prefers-reduced-motion: reduce` o `data-bsl-motion="reduced"`.

## Validación de opciones

`OnParametersSet` lanza `ArgumentException` si `Options` contiene `null`, valores nulos o vacíos, etiquetas nulas o vacías o valores duplicados. Los cambios hacia valores desconocidos o deshabilitados se ignoran; un cambio al valor vacío limpia la selección (`null`).

## Ejemplo

```razor
<ComboBox Label="Plan"
          Placeholder="Selecciona un plan"
          Options="_planes"
          @bind-Value="_plan" />

<ComboBox Label="País"
          HelperText="Puedes cambiarlo más tarde."
          Required="true"
          Options="_paises" />

@code {
    private static readonly ComboBoxOption[] _planes =
    [
        new("basico", "Básico"),
        new("estandar", "Estándar"),
        new("legacy", "Heredado", Disabled: true),
    ];

    private string? _plan;
}
```

## CSS y tokens

Clases: `.bsl-combobox-wrapper`, `.bsl-combobox-wrapper--sm|md|lg`, `.bsl-combobox__label`, `.bsl-combobox__control`, `.bsl-combobox`, `.bsl-combobox--sm|md|lg`, `.bsl-combobox--error`, `.bsl-combobox__icon`, `.bsl-combobox__helper`, `.bsl-combobox__error`.

Tokens en `themes/components.json`: `combobox.height.*`, `combobox.padding-inline.*`, `combobox.radius`, `combobox.focus-ring-width`, `combobox.surface`, `combobox.border`, `combobox.border-hover`, `combobox.border-focus`, `combobox.label`, `combobox.placeholder`, `combobox.icon`, `combobox.disabled-*`, `combobox.error-*`.
