# ProgressRing

Indicador circular de progreso en SVG en línea con semántica `role="progressbar"`, modo determinado o indeterminado y tres diámetros.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/progress-ring`
- **Galería Razor:** `/controls/progress-ring`
- **Componente:** `Basalto.Blazor.Components.ProgressRing`
- **Tamaños:** `Basalto.Core.Controls.ProgressRingSize` (`Small`, `Medium`, `Large`)

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` | `double?` | `null` | Valor actual. `null` activa el modo indeterminado. |
| `Min` | `double` | `0` | Valor mínimo del rango. |
| `Max` | `double` | `100` | Valor máximo del rango; debe ser finito y mayor que `Min`. |
| `Size` | `ProgressRingSize` | `Medium` | Diámetro del anillo (`32`, `48`, `64` px). |
| `Label` | `string?` | — | Nombre accesible aplicado como `aria-label` en la raíz. |
| `ValueText` | `string?` | — | Texto legible del valor expuesto como `aria-valuetext`. |

Los atributos adicionales se renderizan sobre la raíz con `role="progressbar"`.

## Accesibilidad

- `role="progressbar"` en el `<div>` raíz con `aria-valuemin`, `aria-valuemax` y `aria-valuenow` limitado al rango en modo determinado.
- El SVG interno es decorativo (`aria-hidden="true"`, `focusable="false"`); el nombre accesible se pasa con `Label` o atributos adicionales.
- En modo indeterminado se omite `aria-valuenow`; la rotación y las transiciones se desactivan con `prefers-reduced-motion: reduce` o `data-bsl-motion="reduced"`.
- Alto contraste: pista en `CanvasText` e indicador en `Highlight`.

## Validación

`OnParametersSet` lanza `ArgumentOutOfRangeException` si `Max` no es finito, si `Max <= Min` o si `Value` no es finito (y no es `null`).

## Ejemplo

```razor
<ProgressRing Label="Carga" Value="25" />
<ProgressRing Label="Sincronización" Value="60" ValueText="60 %" />
<ProgressRing Label="Calculando" />
<ProgressRing Min="0" Max="20" Value="5" Label="5 de 20" />
```

## CSS y tokens

Clases: `.bsl-progressring`, `.bsl-progressring--sm|md|lg`, `.bsl-progressring--indeterminate`, `.bsl-progressring__svg`, `.bsl-progressring__track`, `.bsl-progressring__indicator`.

Tokens en `themes/components.json`: `progressring.size.*`, `progressring.stroke-width`, `progressring.track`, `progressring.indicator`.
