# IconButton

Botón de icono nativo basado en `<button>` con etiqueta accesible obligatoria, variantes Basalto, tamaños, estado de carga y icono SVG en línea decorativo.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/icon-button`
- **Galería Razor:** `/controls/icon-button`
- **Componente:** `Basalto.Blazor.Components.IconButton`
- **Variantes:** `Basalto.Core.Controls.ButtonVariant` (`Primary`, `Secondary`, `Outline`, `Ghost`, `Danger`) — predeterminado: `Ghost`
- **Tamaños:** `Basalto.Core.Controls.ButtonSize` (`Small`, `Medium`, `Large`) — predeterminado: `Medium`
- **Tipo nativo:** `button` (default), `submit` o `reset`

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Icon` | `IconData` | — | Icono SVG renderizado dentro del botón. **Obligatorio**. |
| `Label` | `string` | — | Nombre accesible aplicado como `aria-label`. **Obligatorio** (los botones solo-icono no tienen texto visible). |
| `Variant` | `ButtonVariant` | `Ghost` | Énfasis visual del botón. |
| `Size` | `ButtonSize` | `Medium` | Densidad del botón. |
| `Type` | `string?` | `"button"` | Atributo nativo `<c>type</c>`: `button`, `submit` o `reset`. |
| `Disabled` | `bool` | `false` | Deshabilita el botón (`<c>disabled</c>`). |
| `Loading` | `bool` | `false` | Operación en curso: deshabilita, expone `<c>aria-busy="true"</c>` y reemplaza el icono con un spinner. |
| `OnClick` | `EventCallback<MouseEventArgs>` | — | Callback invocado al activar el botón mientras está habilitado. |

Los atributos adicionales se renderizan sobre el `<button>` nativo.

## Accesibilidad

- `Label` es obligatorio y se usa como `aria-label`; debe ser breve y descriptivo (por ejemplo, `"Cerrar"`, `"Menú principal"`).
- El color no es el único indicador: el ícono debe ser reconocible por sí solo.
- `aria-busy="true"` cuando `Loading` es `true`.
- Alto contraste: `forced-colors` aplica fondo `Canvas`, texto `CanvasText` y borde visible.

## Ejemplo

```razor
<IconButton Icon="@IconCatalog.Close" Label="Cerrar" OnClick="HandleClose" />
<IconButton Icon="@IconCatalog.Menu" Label="Menú principal" Variant="ButtonVariant.Secondary" />
<IconButton Icon="@IconCatalog.Save" Label="Guardar" Loading="true" />
```

## CSS y tokens

Clases: `.bsl-button`, `.bsl-icon-button`, `.bsl-button--sm|md|lg`, `.bsl-button--primary|secondary|outline|ghost|danger`, `.bsl-button__spinner`.

Tokens en `themes/components.json`: `button.*`, `icon-button.*`.
