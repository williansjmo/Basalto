# ToggleButton

Botón de alternancia nativo basado en `<button>` que expone su estado seleccionado a través de `<c>aria-pressed</c>` y enlace bidireccional `<c>Value</c>`/`<c>ValueChanged</c>`.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/toggle-button`
- **Galería Razor:** `/controls/toggle-button`
- **Componente:** `Basalto.Blazor.Components.ToggleButton`
- **Variantes:** `Basalto.Core.Controls.ButtonVariant` (`Primary`, `Secondary`, `Outline`, `Ghost`, `Danger`) — predeterminado: `Secondary`
- **Tamaños:** `Basalto.Core.Controls.ButtonSize` (`Small`, `Medium`, `Large`) — predeterminado: `Medium`
- **Tipo nativo:** `button` (default), `submit` o `reset`
- **Colocación del icono:** `Basalto.Core.Controls.ButtonIconPlacement` (`Start`, `End`) — predeterminado: `Start`

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Value` | `bool` | `false` | Si el botón de alternancia está seleccionado (presionado). |
| `ValueChanged` | `EventCallback<bool>` | — | Callback invocado con el valor negado al activar el botón. |
| `Variant` | `ButtonVariant` | `Secondary` | Énfasis visual del botón. |
| `Size` | `ButtonSize` | `Medium` | Densidad del botón. |
| `Type` | `string?` | `"button"` | Atributo nativo `<c>type</c>`: `button`, `submit` o `reset`. |
| `Disabled` | `bool` | `false` | Deshabilita el botón (`<c>disabled</c>`). |
| `Loading` | `bool` | `false` | Operación en curso: deshabilita, expone `<c>aria-busy="true"</c>` y reemplaza el icono con un spinner. |
| `Icon` | `IconData?` | `null` | Icono SVG decorativo opcional renderizado junto a la etiqueta. |
| `IconPlacement` | `ButtonIconPlacement` | `Start` | Si el icono se renderiza antes o después de la etiqueta. |
| `ChildContent` | `RenderFragment?` | `null` | Etiqueta o contenido personalizado del botón. |

Los atributos adicionales se renderizan sobre el `<button>` nativo.

## Accesibilidad

- `<c>aria-pressed="true</c>"` cuando está seleccionado, `<c>aria-pressed="false"</c>` cuando no.
- `aria-busy="true"` cuando `Loading` es `true`.
- Alto contraste: `forced-colors` aplica fondo `Canvas`, texto `CanvasText` y borde visible.

## Ejemplo

```razor
<ToggleButton @bind-Value="@IsBold" Label="Negrita" Icon="@IconCatalog.Bold" />
<ToggleButton @bind-Value="@IsItalic" Label="Cursiva" Icon="@IconCatalog.Italic" Variant="ButtonVariant.Outline" />
```

## CSS y tokens

Clases: `.bsl-button`, `.bsl-toggle-button`, `.bsl-button--sm|md|lg`, `.bsl-button--primary|secondary|outline|ghost|danger`, `.bsl-button__spinner`, `.bsl-button__content`.

Tokens en `themes/components.json`: `button.*`, `toggle-button.*`.
