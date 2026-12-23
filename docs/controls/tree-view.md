# TreeView

Árbol navegable con expansión de nodos y selección única, disponible en las siete tecnologías sobre `Basalto.Core`.

- **Estado:** preview (Core + Blazor + WPF + WinForms + .NET MAUI); Razor SSR renderiza el marcado estático.
- **Tokens:** bloque `treeview.*` en `themes/components.json` (`surface`, `border`, `radius`, `text`, `mutedText`, `disabledText`, `activeText`, `activeSurface`, `hoverSurface`, `focusRing`, `focusRingWidth`, `indent`, `nodeHeight`, `expanderSize`, `selectionIndicator`, `selectionIndicatorWidth`).

## API

| Miembro | Tipo | Predeterminado | Descripción |
|---------|------|----------------|-------------|
| `Items` | `IReadOnlyList<TreeNode<string>>` | vacía | Nodos raíz del árbol. |
| `SelectedKey` | `string?` | `null` | Clave del nodo seleccionado (enlace bidireccional). |
| `Disabled` | `bool` | `false` | Desactiva todo el árbol. |

`TreeNode<TKey>` (en `Basalto.Core.Controls`) expone `Key`, `Label`, `IsExpanded`, `IsSelected`, `Children`, `CanSelect`, `CanExpand`, `Data` y el helper `AddChild`.

## Apariencia (Obsidiana + Cobalto)

- Árbol sobre `surface.raised` con borde `border.hairline` y radio `md` (10).
- Nodos con indentación configurable (`indent`, 16 px por defecto) y altura fija (`nodeHeight`, 32 px).
- Nodo seleccionado con borde izquierdo de 3 px en `selection.indicator`, fondo `selection.container` y texto `selection.onContainer`.
- Nodo con hover en `surface.sunken`; deshabilitado en borde `border.hairline` y texto `disabledText`.
- Expander con flecha (▸/▾) para expandir/colapsar nodos.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Ejemplo (Blazor)

```razor
<Basalto.Blazor.Components.TreeView
    Items="_rootNodes"
    @bind-SelectedKey="_selectedKey" />
```

## Accesibilidad

- `role="tree"` en el contenedor y `role="treeitem"` en cada nodo.
- `aria-expanded`, `aria-selected` y `aria-level` en cada nodo.
- Navegación por clic y foco visible con halo.
- Respetan `prefers-reduced-motion` y `forced-colors: active`.

## Hosts

| Tecnología | Implementación |
|------------|----------------|
| Blazor Server / WASM / Hybrid | `Basalto.Blazor.Components.TreeView` + CSS `basalto.css` |
| Razor SSR | Marcado estático con clases `bsl-treeview*` |
| WPF | `Basalto.Wpf.Controls.TreeView` (estilizado sobre `TreeView` nativo) |
| Windows Forms | `Basalto.WinForms.Controls.TreeView` (wrapper sobre `TreeView` nativo) |
| .NET MAUI | `Basalto.Maui.Controls.TreeView` (nodos apilados + `ThemeColors`) |
