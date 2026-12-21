# RFC 0003 — DataGrid agrupación (v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review, breaking-change

## 1. Problema

El `DataGrid` v1 muestra filas planas. Las aplicaciones de negocio necesitan agrupar filas por columna (ej. "agrupar pedidos por región", "agrupar facturas por cliente") con filas de grupo colapsables y agregados por grupo (conteo, suma, promedio).

## 2. Alcance

### Incluido

- `IGridDataGroup<T>`: interfaz de agrupación con clave de grupo y agregados.
- `GridDataRequest.GroupDescriptors`: lista de `GroupDescriptor` (columna, dirección, agregados).
- Fila de grupo expandible/colapsable con flecha y resumen de agregados.
- Agregados por grupo: `Count`, `Sum`, `Avg`, `Min`, `Max`.
- Fila de totales generales al final del grid.
- Modo memoria y remoto (filtros + ordenación + agrupación combinables).
- Soporte en las 5 implementaciones de UI.

### Fuera de alcance

- Agrupación jerárquica multinivel (grupo dentro de grupo).
- Arrastrar columnas para agrupar (drag-and-drop).
- Exportación de grupos con estructura jerárquica.

## 3. API propuesta

```csharp
namespace Basalto.Core.Data;

/// <summary>Dirección de agrupación.</summary>
public enum GroupDirection
{
    Ascending,
    Descending,
}

/// <summary>Función de agregado.</summary>
public enum AggregateFunction
{
    Count,
    Sum,
    Avg,
    Min,
    Max,
}

/// <summary>Descriptor de agrupación para una columna.</summary>
public sealed class GroupDescriptor
{
    public required string ColumnKey { get; init; }
    public required GroupDirection Direction { get; init; }
    public required IReadOnlyList<AggregateFunction> Aggregates { get; init; }
}

/// <summary>Grupo de filas con agregados.</summary>
public sealed class GridDataGroup<TItem>
{
    public required string ColumnKey { get; init; }
    public required object? KeyValue { get; init; }
    public required IReadOnlyList<TItem> Items { get; init; }
    public required IReadOnlyDictionary<string, object?> Aggregates { get; init; }
    public bool IsExpanded { get; set; } = true;
}

/// <summary>Resultado de aplicación de agrupación.</summary>
public sealed class GridDataGroupResult<TItem>
{
    public required IReadOnlyList<GridDataGroup<TItem>> Groups { get; init; }
    public required int TotalCount { get; init; }
    public required IReadOnlyList<GroupDescriptor> AppliedGroups { get; init; }
}
```

```csharp
public partial class DataGrid<TItem>
{
    /// <summary>Descriptores de agrupación activos.</summary>
    public IReadOnlyList<GroupDescriptor> GroupDescriptors { get; }

    /// <summary>Grupos computados (vacío si no hay agrupación).</summary>
    public IReadOnlyList<GridDataGroup<TItem>> Groups { get; }

    /// <summary>Se dispara antes de aplicar agrupación.</summary>
    public event EventHandler<GridDataGroupingEventArgs<TItem>>? Grouping;

    /// <summary>Se dispara tras aplicar agrupación.</summary>
    public event EventHandler<GridDataGroupedEventArgs<TItem>>? Grouped;
}
```

## 4. Comportamiento por tecnología

| Tecnología | Comportamiento | Fallback estático |
|---|---|---|
| Blazor Server / WASM / Hybrid | Fila de grupo con flecha expandir/colapsar; agregados mostrados en fila de resumen. | — |
| Razor SSR | Grupos renderizados como `<section>` con `<details>`/`<summary>` para expandir/colapsar. | Tabla plana con filas de grupo como `<tr>` con `role="rowgroup"`. |
| WPF | `Expander` por grupo con fila de agregados integrada. | — |
| WinForms | `TreeView`-like o filas de grupo con `+`/`-` para expandir. | — |
| MAUI | `Expander` nativo o fila de grupo con gesto táctil. | — |

## 5. Accesibilidad

- Fila de grupo con `role="rowgroup"`, `aria-expanded`, `aria-label` con nombre del grupo y conteo.
- Botón de expandir/colapsar con `aria-controls` apuntando al `id` del grupo de filas.
- Fila de totales con `aria-label="Totales generales"` y `role="row"`.

## 6. Rendimiento y virtualización

- Agrupación computada antes de virtualización; solo grupos visibles se renderizan.
- Overscan aplicado sobre grupos, no sobre filas individuales.

## 7. Temas y tokens nuevos

- `basalto-grid-group-row` (fondo, borde, flecha de expansión).
- `basalto-grid-group-summary` (fondo diferenciado, texto de agregados).
- Tokens: `color.gridGroupRowSurface`, `color.gridGroupRowText`, `color.gridGroupSummarySurface`, `color.gridGroupSummaryText`.

## 8. Pruebas

- Núcleo: `GroupDescriptor`, `GridDataGroup<TItem>`, agregados numéricos.
- Componente: renderizado de filas de grupo, expandir/colapsar, agregados correctos.
- Accesibilidad: `aria-expanded`, navegación por teclado entre grupos.

## 9. Alternativas consideradas

- **Agrupación solo visual (sin datos):** descartado porque pierde valor para exportación y APIs.
- **Agrupación multinivel:** descartado por complejidad; se deja para v2.1.

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo:** 10-14 persona-semanas.
- **Riesgos:** sincronización de grupos con paginación y ordenación remota; renderizado de grupos en Razor SSR.

## 11. Decisión

Pendiente de consenso de mantenedores tras periodo mínimo de 7 días de comentarios.