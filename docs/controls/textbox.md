# TextBox

Campo de texto de una línea basado en `<input>` nativo, con etiqueta opcional, texto de ayuda, estado de error y tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/text-box`
- **Galería Razor:** `/controls/text-box`
- **Componente:** `Basalto.Blazor.Components.TextBox`
- **Tamaño:** `Basalto.Core.Controls.TextBoxSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` / `ValueChanged` | `string?` / `EventCallback<string?>` | — | Enlace bidireccional del valor. |
| `Type` | `string?` | `"text"` | `text`, `password`, `email`, `search`, `tel`, `url` o `number`. Otro valor lanza `ArgumentException`. |
| `Size` | `TextBoxSize` | `Medium` | Altura y relleno horizontal (`32`, `40`, `48` px). |
| `Label` | `string?` | — | Etiqueta asociada mediante `for`/`id`. |
| `Placeholder` | `string?` | — | Texto de ejemplo. |
| `HelperText` | `string?` | — | Texto de ayuda bajo el campo; se enlaza con `aria-describedby`. |
| `ErrorText` | `string?` | — | Mensaje de error con `role="alert"`; activa el estado de error y `aria-invalid="true"`. |
| `Disabled` | `bool` | `false` | Deshabilita el control. |
| `ReadOnly` | `bool` | `false` | Marca el control como solo lectura. |
| `Required` | `bool` | `false` | Aplica `required` y `aria-required`. |
| `Name`, `InputId` | `string?` | id estable | Atributos nativos `name` e `id`. |
| `AutoComplete`, `MaxLength`, `MinLength`, `Pattern`, `InputMode` | varía | — | Atributos nativos de validación y teclado. |

Los atributos adicionales se renderizan sobre el `<input>` nativo.

## Accesibilidad

- `<label for>` vinculado al `id` del campo; si no hay etiqueta visible, use `aria-label` mediante atributos adicionales.
- `aria-describedby` enlaza ayuda y error; `aria-invalid="true"` y `role="alert"` en error.
- Anillo de foco `:focus-visible`, estados hover/disabled con tokens y `@media (forced-colors: active)` para Alto Contraste.
- Transiciones desactivadas con `prefers-reduced-motion: reduce` o `data-bsl-motion="reduced"`.

## Ejemplo

```razor
<TextBox Label="Correo" Type="email"
         HelperText="Nunca compartiremos tu correo."
         Required="true" @bind-Value="_email" />

<TextBox Label="Contraseña" Type="password"
         ErrorText="La contraseña es obligatoria." />
```

## CSS y tokens

Clases: `.bsl-textbox-wrapper`, `.bsl-textbox-wrapper--sm|md|lg`, `.bsl-textbox__label`, `.bsl-textbox__input-wrapper`, `.bsl-textbox`, `.bsl-textbox--sm|md|lg`, `.bsl-textbox--error`, `.bsl-textbox__helper`, `.bsl-textbox__error`.

Tokens en `themes/components.json`: `textbox.height.*`, `textbox.padding-inline.*`, `textbox.radius`, `textbox.focus-ring-width`, `textbox.surface`, `textbox.border`, `textbox.border-hover`, `textbox.border-focus`, `textbox.label`, `textbox.placeholder`, `textbox.disabled-*`, `textbox.error-*`.
