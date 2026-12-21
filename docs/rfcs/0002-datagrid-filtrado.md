# RFC 0002 — DataGrid filtrado (v2)

- **Estado:** Borrador
- **Autor(es):** Mantenedores de Basalto
- **Fecha:** 2026-12-21
- **Áreas afectadas:** core | web | razor | wpf | winforms | maui | themes | docs | a11y
- **Etiquetas:** needs-rfc, needs-api-review, breaking-change

## 1. Problema

El `DataGrid` de Basalto v1 es de solo lectura y no permite filtrar filas. Las aplicaciones de negocio necesitan reducir el conjunto de datos mostrado por criterios de columna (ej. "solo pedidos de la región Norte", "importe mayor a 1000") y por búsqueda global. Sin filtrado, el consumidor debe paginar manualmente grandes volúmenes de datos.

## 2. Alcance

### Incluido

- `IGridDataFilter<T>`: interfaz de filtrado con operadores por columna (`=`, `!=`, `>`, `<`, `>=`, `<=`, `contains`, `startsWith`, `endsWith`, `isNull`, `isNotNull`, `in`, `notIn`, `between`).
- `GridDataRequest.Filters`: lista de `FilterDescriptor` (columna, operador, valor, tipo de datos).
- `DataGrid<T>` expone `FilterDescriptors` (lista pública, two-way opcional) y evento `Filtering`/`Filtered`.
- Modo memoria: `CollectionDataProvider<TItem>` aplica filtros síncronamente sobre `ItemsSource`.
- Modo remoto: `GridDataEngine<TItem>` envía `FilterDescriptors` al proveedor en `GridDataRequest`.
- Barra de filtro global opcional (`SearchText`) que aplica `contains` sobre todas las columnas visibles.
- Cada filtro activo se muestra como "chip" removible junto al paginador.
- Soporte en las 5 implementaciones de UI.

### Fuera de alcance

- Filtrado anidado (condiciones AND/OR complejas entre columnas).
- Guardado/carga de filtros persistentes (estado en URL solo mediante `GridQueryString`, existente).
- Editor visual de filtros (constructor de consultas visual).

## 3. API propuesta

```csharp
namespace Basalto.Core.Data;

/// <summary>Operador de filtro para una columna.</summary>
public enum FilterOperator
{
    Equals,
    NotEquals,
    GreaterThan,
    LessThan,
    GreaterThanOrEqual,
    LessThanOrEqual,
    Contains,
    StartsWith,
    EndsWith,
    IsNull,
    IsNotNull,
    In,
    NotIn,
    Between,
}

/// <summary>Descriptor de filtro para una columna.</summary>
public sealed class FilterDescriptor
{
    public required string ColumnKey { get; init; }
    public required FilterOperator Operator { get; init; }
    public required object? Value { get; init; }
    public object? Value2 { get; init; } // para Between
    public Type? DataType { get; init; }
}

/// <summary>Resultado de aplicación de filtros.</summary>
public sealed class GridDataFilterResult<TItem>
{
    public required IReadOnlyList<TItem> Items { get; init; }
    public required int TotalCount { get; init; }
    public required IReadOnlyList<FilterDescriptor> AppliedFilters { get; init; }
}

/// <summary>Interfaz de filtrado para proveedores de datos.</summary>
public interface IGridDataFilter<TItem>
{
    GridDataFilterResult<TItem> Apply(IReadOnlyList<TItem> items, IReadOnlyList<FilterDescriptor> filters);
}
```

```csharp
public partial class DataGrid<TItem>
{
    /// <summary>Descriptores de filtro activos.</summary>
    public IReadOnlyList<FilterDescriptor> FilterDescriptors { get; }

    /// <summary>Texto de filtro global (aplica contains sobre columnas visibles).</summary>
    public string? SearchText { get; set; }

    /// <summary>Se dispara antes de aplicar filtros (permite cancelar o modificar).</summary>
    public event EventHandler<GridDataFilteringEventArgs<TItem>>? Filtering;

    /// <summary>Se dispara tras aplicar filtros.</summary>
    public event EventHandler<GridDataFilteredEventArgs<TItem>>? Filtered;
}
```

## 4. Comportamiento por tecnología

| Tecnología | Comportamiento | Fallback estático |
|---|---|---|
| Blazor Server / WASM / Hybrid | `<input>` de búsqueda global + chips de filtro por columna; `aria-live="polite"` para anuncios de resultados. | — |
| Razor SSR | Filtro mediante enlaces GET (`?filter=col:op:val&search=texto`); `GridQueryString` soporta serialización de filtros. | Formulario HTML con `<input>` y botones de filtro. |
| WPF | `TextBox` de búsqueda + `DataGrid` de filtros activos con botón de remover. | — |
| WinForms | `TextBox` de búsqueda + lista de filtros activos. | — |
| MAUI | `Entry` de búsqueda + chips de filtro; `SemanticScreenReader` anuncia resultados. | — |

## 5. Accesibilidad

- Cada chip de filtro es removible con `Enter`/`Espacio` y anuncia "filtro removido: [columna] [operador]".
- Barra de búsqueda global con `role="search"`, `aria-label` y `aria-live="polite"`.
- Contador de resultados ("Mostrando X de Y filtrados de Z total") en región `aria-live="polite"`.
- Estados de filtro activo indicados visualmente y semánticamente.

## 6. Rendimiento y virtualización

- Filtros aplicados antes de paginación; el total se recalcula y el paginador se ajusta.
- Con virtualización activa, el viewport se reinicia al aplicar un filtro nuevo.

## 7. Temas y tokens nuevos

- `basalto-grid-filter-chip` (fondo, borde, texto, botón de remover).
- `basalto-grid-search-input` (borde, foco, placeholder).
- Tokens: `color.gridFilterChipSurface`, `color.gridFilterChipText`, `color.gridFilterChipRemove`, `color.gridSearchBorder`, `color.gridSearchFocus`.

## 8. Pruebas

- Núcleo: `FilterDescriptor` serialización, `IGridDataFilter<T>` implementaciones, `GridDataEngine` con filtros.
- Componente: bUnit (Blazor), pruebas STA (WPF/WinForms), build multi-TFM (MAUI).
- Accesibilidad: axe-core, navegación por teclado en chips de filtro, lectores de pantalla.

## 9. Alternativas consideradas

- **Filtro solo en memoria:** descartado porque no escala a datos remotos grandes.
- **Constructor de consultas visual:** descartado por complejidad inicial; se deja para v2.1.

## 10. Esfuerzo estimado y riesgos

- **Esfuerzo:** 8-12 persona-semanas.
- **Riesgos:** sincronización de filtros con paginación remota; serialización de operadores en `GridQueryString`.

## 11. Decisión

Pendiente de consenso de mantenedores tras periodo mínimo de 7 días de comentarios.