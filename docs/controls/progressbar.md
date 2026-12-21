# ProgressBar

Indicador lineal de progreso con semántica `role="progressbar"`, modo determinado o indeterminado y tres tamaños.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/progress-bar`
- **Galería Razor:** `/controls/progress-bar`
- **Componente:** `Basalto.Blazor.Components.ProgressBar`
- **Tamaños:** `Basalto.Core.Controls.ProgressBarSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` | `double?` | `null` | Valor actual. `null` activa el modo indeterminado. |
| `Min` | `double` | `0` | Valor mínimo del rango. |
| `Max` | `double` | `100` | Valor máximo del rango; debe ser finito y mayor que `Min`. |
| `Size` | `ProgressBarSize` | `Medium` | Grosor de la barra (`4`, `8`, `12` px). |
| `Label` | `string?` | — | Etiqueta visible sobre la barra, enlazada con `aria-labelledby`. |
| `LabelId` | `string?` | id único por instancia | `id` nativo de la etiqueta; fíjelo para SSR/snapshots deterministas o para referenciarlo desde fuera. |
| `ValueText` | `string?` | — | Texto legible del valor expuesto como `aria-valuetext`. |

Los atributos adicionales se renderizan sobre el elemento con `role="progressbar"`, no sobre el contenedor.

## Accesibilidad

- `role="progressbar"` con `aria-valuemin` y `aria-valuemax`; en modo determinado añade `aria-valuenow` limitado al rango.
- En modo indeterminado se omite `aria-valuenow` (no se anuncia un porcentaje falso) y la animación se desactiva con `prefers-reduced-motion: reduce` o `data-bsl-motion="reduced"`.
- `ValueText` permite anunciar unidades reales («3 de 10 archivos»). Si no hay `Label`, proporcione `aria-label` mediante atributos adicionales.
- Alto contraste: `forced-colors` usa `Canvas`, borde `CanvasText` e indicador `Highlight`.

## Validación

`OnParametersSet` lanza `ArgumentOutOfRangeException` si `Max` no es finito, si `Max <= Min` o si `Value` no es finito (y no es `null`).

## Ejemplo

```razor
<ProgressBar Label="Carga" Value="25" />
<ProgressBar Label="Sincronización" Value="60" ValueText="60 de 100 archivos" />
<ProgressBar ValueText="Calculando" />
<ProgressBar Min="0" Max="20" Value="5" Label="5 de 20" />
```

## CSS y tokens

Clases: `.bsl-progressbar-wrapper`, `.bsl-progressbar__label`, `.bsl-progressbar`, `.bsl-progressbar--sm|md|lg`, `.bsl-progressbar--indeterminate`, `.bsl-progressbar__indicator`.

Tokens en `themes/components.json`: `progressbar.height.*`, `progressbar.radius`, `progressbar.track`, `progressbar.indicator`, `progressbar.label`.
