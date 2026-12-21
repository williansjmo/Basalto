# RFC 0006 — TreeView (v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review

## 1. Problema

Basalto v1 no tiene un control de árbol jerárquico. Las aplicaciones de negocio necesitan mostrar datos jerárquicos (explorador de archivos, organigramas, categorías de productos) con nodos expandibles/colapsables y selección.

## 2. Alcance

### Incluido

- `TreeView`: control de árbol con nodos jerárquicos.
- `TreeNode`: nodo con clave, label, icono opcional, hijos y estado de selección.
- Expandir/colapsar nodos con flecha o clic.
- Selección de un nodo o múltiples nodos (modo single/multiple).
- Carga bajo demanda (lazy-load) para nodos con hijos no cargados.
- Nodos deshabilitados.
- Búsqueda/filtro de nodos por texto.
- Soporte en las 5 implementaciones de UI.

### Fuera de alcance

- Arrastrar y soltar nodos (drag-and-drop).
- Edición inline de etiquetas de nodo.
- Nodos con casillas de selección (checkbox tree).

## 3. API propuesta

```csharp
namespace Basalto.Core.Controls;

/// <summary>Modo de selección del árbol.</summary>
public enum TreeSelectionMode
{
    None,
    Single,
    Multiple,
}

/// <summary>Un nodo del árbol.</summary>
public sealed class TreeNode
{
    public required string Key { get; init; }
    public required string Label { get; init; }
    public string? Icon { get; init; }
    public IReadOnlyList<TreeNode> Children { get; init; } = [];
    public bool IsDisabled { get; init; }
    public bool IsExpanded { get; set; }
    public bool IsSelected { get; set; }
    public bool HasChildren => Children.Count > 0;
    public Func<Task<IReadOnlyList<TreeNode>>>? LoadChildrenAsync { get; init; } // lazy-load
}

/// <summary>Evento de selección de nodo.</summary>
public sealed class TreeNodeSelectedEventArgs : EventArgs
{
    public required string NodeKey { get; init; }
    public required bool IsSelected { get; init; }
}
```

```csharp
public partial class TreeView
{
    /// <summary>Nodos raíz del árbol.</summary>
    public IReadOnlyList<TreeNode> Nodes { get; }

    /// <summary>Modo de selección.</summary>
    public TreeSelectionMode SelectionMode { get; set; } = TreeSelectionMode.Single;

    /// <summary>Nodos seleccionados (claves).</summary>
    public IReadOnlyList<string> SelectedKeys { get; }

    /// <summary>Se dispara cuando cambia la selección de un nodo.</summary>
    public event EventHandler<TreeNodeSelectedEventArgs>? NodeSelected;

    /// <summary>Se dispara cuando un nodo se expande o colapsa.</summary>
    public event EventHandler<TreeNodeExpandedEventArgs>? NodeExpanded;
}
```

## 4. Comportamiento por tecnología

| Tecnología | Comportamiento | Fallback estático |
|---|---|---|
| Blazor Server / WASM / Hybrid | `<ul>`/`<li>` semánticos con `role="tree"`, `role="treeitem"`, `aria-expanded`. | — |
| Razor SSR | `<ul>`/`<li>` renderizados en servidor; expandir/colapsar mediante POST o JS opcional. | Lista HTML estática sin interactividad. |
| WPF | `TreeView` nativo con `TreeViewItem` estilizado. | — |
| WinForms | `TreeView` nativo con theming Basalto. | — |
| MAUI | `TreeView` nativo o colección de `Expander` anidados. | — |

## 5. Accesibilidad

- `role="tree"` en el contenedor raíz.
- `role="treeitem"` en cada nodo con `aria-expanded`, `aria-selected`, `aria-level`.
- Navegación por teclado: flechas arriba/abajo/izquierda/derecha, Home/End, Enter/Espacio para seleccionar o expandir.
- Anuncios de lectores de pantalla para expansión/colapsado y selección.

## 6. Temas y tokens nuevos

- `basalto-treeview`, `basalto-treeview__node`, `basalto-treeview__node--selected`, `basalto-treeview__node--expanded`, `basalto-treeview__node--collapsed`.
- Tokens: `color.treeNodeSurface`, `color.treeNodeSelectedSurface`, `color.treeNodeText`, `color.treeNodeSelectedText`, `color.treeNodeBorder`, `color.treeNodeIndicator`.

## 8. Pruebas

- Núcleo: `TreeNode`, carga bajo demanda, selección single/multiple.
- Componente: renderizado de árbol, expandir/colapsar, selección, carga de hijos.
- Accesibilidad: roles ARIA, navegación por teclado, anuncios de lectores de pantalla.

## 9. Alternativas consideradas

- **Lista anidada simple:** descartado porque no soporta carga bajo demanda ni estados de expansión persistentes.
- **Checkbox tree:** se deja para v2.1.

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo:** 8-12 persona-semanas.
- **Riesgos:** consistencia de navegación por teclado entre plataformas; carga bajo demanda asíncrona en MAUI.

## 11. Decisión

Pendiente de consenso de mantenedores tras periodo mínimo de 7 días de comentarios.