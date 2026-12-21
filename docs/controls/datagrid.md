# DataGrid y BasaltoPagination

Tabla de datos de **solo lectura** con binding en memoria o remoto, paginación, ordenación, selección de fila o celda, navegación completa por teclado, copia TSV y virtualización opcional de filas fijas o variables.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático con enlaces GET en Razor SSR.
- **.NET MAUI:** `Basalto.Maui.Controls.DataGrid` cubre `ItemsSource`, `SetDataProvider<TItem>`, paginación cliente/remota con `BasaltoPagination` público e independiente, columnas explícitas (`DataGridColumn`/`Columns`) o inferidas, observación de `INotifyCollectionChanged` en `ItemsSource`, ordenación de una columna, selección de fila o celda, copia TSV, virtualización opcional con altura fija o variable (`Virtualize`, `RowHeight`, `RowHeightSelector`, `MaxVisibleRows`, `Overscan`) y estados Loading/Empty/Error con reintento y anuncios semánticos; teclado de rejilla y reciclaje de celdas quedan pendientes (ver `docs/maui.md`).
- **Galería Blazor:** `/controls/data-grid` (interactiva)
- **Galería Razor:** `/controls/data-grid` (SSR con `GridQueryString` y enlaces GET)
- **Componentes:** `Basalto.Blazor.Components.DataGrid<TItem>`, `Basalto.Blazor.Components.BasaltoPagination`
- **Columna:** `Basalto.Blazor.Components.GridColumn<TItem>`
- **Enums:** `GridColumnAlignment` (`Start`, `Center`, `End`), `GridSelectionUnit` (`Row`, `Cell`)
- **Núcleo:** `GridDataEngine<TItem>`, `IGridDataProvider<TItem>`, `CollectionDataProvider<TItem>`, `PaginationState`, `SortDescriptor`, `GridQueryString`, `SelectionModel`, `GridKeyboardNavigator`, `ClipboardFormatter`, `HeightIndex`, `VirtualWindow`

> **Alcance v1:** sin edición, filtrado, agrupación, agregados/pies, exportación, detalle maestro, columnas congeladas/reordenables/ocultables, tree, arrastre de columnas ni selección con casillas. La persistencia de selección entre páginas está fuera de v1; al cambiar de página o tamaño de página se limpia la selección.

## Controles avanzados planificados para v2

Basalto v1 cubre los 17 controles de presentación y datos de solo lectura. En v2 se añaden los servicios de negocio y controles avanzados, detallados en `docs/roadmap-v2.md`:

| Grupo | Controles / servicios | RFC |
|-------|----------------------|-----|
| **DataGrid avanzado** | Edición en celda (RFC 0001 borrador), filtrado por columna y global, agrupación con agregados, exportación CSV/TSV/XLSX/PDF, detalle maestro, columnas congeladas/reordenables/ocultables, árbol jerárquico | RFC 0001 (editable); los demás pendientes |
| **Nuevos controles** | Tabs, TreeView, DatePicker, TimePicker, ColorPicker, Slider, Rating, FileInput/Upload, Dialog, Notification/Toast, Tooltip, Skeleton | Pendientes |
| **Gráficos avanzados** | Apilados, 100% apilados, combinados, radar, caja (box-plot), OHLC, waterfall, heatmap, treemap | Pendientes |
| **Utilidades** | QRCode, Barcode, SignaturePad, HtmlEditor (básico) | Pendientes |

Todos requieren RFC aprobado y periodo mínimo de 7 días de comentarios antes de implementar (ver `CONTRIBUTING.md`).

## DataGrid: parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `ItemsSource` | `IReadOnlyList<TItem>?` | `null` | Origen en memoria. Excluyente con `DataProvider`. |
| `DataProvider` | `IGridDataProvider<TItem>?` | `null` | Origen paginado/remoto (`GetPageAsync`). Excluyente con `ItemsSource`. |
| `Columns` | `IReadOnlyList<GridColumn<TItem>>` | vacío | Columnas en orden; claves y encabezados únicos no vacíos (si no, `ArgumentException`). |
| `SortComparer` | `SortComparer<TItem>?` | `null` | Comparador opcional para ordenar en memoria; si se omite, se construye uno con `SortKeySelector`/`TextSelector`. |
| `PageSize` | `int` | `25` | Filas por página inicial. |
| `PageSizeOptions` | `IReadOnlyList<int>?` | `10, 25, 50, 100` | Tamaños ofrecidos por el selector; el tamaño actual siempre se incluye. |
| `MaxVisiblePages` | `int` | `7` | Máximo de entradas visibles (páginas más elipsis); mínimo `5`. |
| `ResetPageOnSort` | `bool` | `true` | Vuelve a la página 1 al ordenar; con `false` conserva la página (y la ajusta si el total se reduce). |
| `SelectionMode` | `SelectionMode` | `Single` | Modo de selección (`None`, `Single`, `Multiple`). |
| `SelectionUnit` | `GridSelectionUnit` | `Row` | Selección por fila completa o por celda. |
| `SelectionChanged` | `EventCallback<GridSelectionChange>` | - | Notifica una instantánea tras cambiar la selección o la celda activa. |
| `Sorting` | `EventCallback<IReadOnlyList<SortDescriptor>>` | - | Descriptores que se van a aplicar, antes de aplicarlos (orden externo). |
| `Sorted` | `EventCallback<IReadOnlyList<SortDescriptor>>` | - | Descriptores activos después de aplicar el clic. |
| `PageChanged` | `EventCallback<GridPageChange>` | - | Índice de página (base 0), tamaño y total tras cambiar de página o de tamaño. |
| `OnCopy` | `EventCallback<string>` | - | Recibe el TSV generado al pulsar Ctrl+C sobre una celda con selección. |
| `Virtualize` | `bool` | `true` | Activa la ventana virtual cuando hay un viewport medido; desactivado renderiza todas las filas. |
| `RowHeight` | `double` | `36` | Altura fija de fila en píxeles para la virtualización. |
| `RowHeightSelector` | `Func<TItem, double>?` | `null` | Altura por fila en píxeles (virtualización variable). |
| `Overscan` | `int` | `2` | Filas extra renderizadas antes y después del viewport. |
| `AriaLabel` | `string?` | `null` | Nombre accesible de la tabla (`aria-label`). |
| `LoadingText` / `EmptyText` / `ErrorText` / `RetryText` | `string` | `Cargando.` / `No hay datos para mostrar.` / `No se pudieron cargar los datos.` / `Reintentar` | Textos de estado y del botón de reintento. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-datagrid` (la clase se fusiona con `ClassMerge`).

Propiedades de solo lectura: `Pagination` (`PaginationState`), `SortDescriptors` (`IReadOnlyList<SortDescriptor>`) y `Selection` (`GridSelectionChange`).

## DataGrid: comportamiento

### Binding y estados

- **En memoria (`ItemsSource`):** `CollectionDataProvider<TItem>` ejecuta la consulta de forma síncrona; escucha `INotifyCollectionChanged` en fuentes `ObservableCollection<T>` (los cambios en vivo actualizan la página y ajustan la paginación si el total se reduce). Sustituir `ItemsSource` por otra instancia reinicia selección y página.
- **Remoto (`DataProvider`):** `GridDataEngine<TItem>` gestiona los estados Idle/Loading/Ready/Empty/Error, cancela peticiones sustituidas y descarta respuestas obsoletas; `RefreshAsync()` está disponible en la instancia. Mientras carga con filas visibles muestra `LoadingText` y `aria-busy="true"`; un error conserva las filas anteriores, muestra el banner con `ErrorText` y el botón de reintento (`RetryAsync()` del motor). Sin filas visibles y sin error, la tabla muestra una fila de mensaje (`EmptyText` o `LoadingText`). `TotalCount` nulo oculta resumen y páginas numeradas.

### Paginación y `BasaltoPagination`

El pie del grid es el componente público reutilizable `BasaltoPagination`: primera/anterior/siguiente/última página, números con elipsis, selector de tamaño de página y resumen "Mostrando X–Y de Z". `BasaltoPagination` también puede usarse suelto con `PageIndex`, `PageSize`, `TotalCount`, `MaxVisiblePages`, `PageSizeOptions`, `PageChanged`, `PageSizeChanged`, `ShowPageSizeSelector`, `ShowSummary`, `NavigationLabel` y `PageSizeLabel`. Cambiar de tamaño vuelve a la página 0 y notifica `PageSizeChanged`; en el grid, los cambios de página o tamaño limpian la selección.

### Ordenación

- Un clic en el botón de encabezado cicla ascendente → descendente → sin ordenar (`SortCycle`).
- `Mayús+clic` añade o quita columnas del orden multiclumna (el primero es el primario). En `SortKeySelector` se compara el valor tipado; sin él se compara el texto.
- `aria-sort="ascending"|"descending"` en el `<th>` activo; el icono es decorativo.
- Con `ResetPageOnSort="true"` (predeterminado) se vuelve a la página 0; con `false` se conserva la página actual y el motor la ajusta si el nuevo total queda fuera de rango. El clic notifica `Sorting` (antes) y `Sorted` (después) para ordenación externa.

### Selección y portapapeles

- `SelectionUnit="Row"`: clic selecciona la fila; `Ctrl+clic` alterna en modo múltiple; `Mayús+clic` extiende el rango desde el ancla. Los modos `None`/`Single`/`Multiple` provienen de `Basalto.Core.Selection.SelectionMode`.
- `SelectionUnit="Cell"`: el clic selecciona la celda (más `Ctrl`/`Mayús` como extensión en modo múltiple); las filas exponen `aria-selected` solo en modo fila y las celdas en modo celda.
- `Ctrl+C` sobre una celda con selección emite TSV mediante `ClipboardFormatter` (escape de tabuladores, saltos de línea y comillas) y lo entrega en `OnCopy`.

### Teclado

`GridKeyboardNavigator` mueve la celda activa con flechas, `Inicio`/`Fin` (con `Ctrl` a los extremos de la tabla), `RePág`/`AvPág` (según el alto del viewport), `Tab`/`Mayús+Tab` dentro de la rejilla y extensión de selección con `Mayús`. La celda activa usa tabindex móvil (`0`/`-1`). En modo virtual, si el destino queda fuera de la ventana visible, el módulo JS `basalto.js` desplaza el viewport y enfoca la celda destino (`scrollViewportTo`, `focusCell`).

### Virtualización

Con `Virtualize="true"` y un viewport medido (el módulo JS llama a `OnViewportMetrics(scrollTop, viewportHeight)`), solo se renderizan las filas de la ventana visible más `Overscan`, con filas espaciadoras superior e inferior (`HeightIndex`/`VirtualWindow`). `RowHeightSelector` habilita alturas variables por fila. La virtualización solo aplica en hosts interactivos; en Razor SSR se pagina con enlaces GET. El componente libera el módulo y el `DotNetObjectReference` en `DisposeAsync` (idempotente).

## Razor SSR con `GridQueryString`

En Razor Pages estáticas el grid se pagina y ordena con enlaces GET (`?page=2&pageSize=10&sort=amount&dir=desc`); `GridQueryString.TryParse` valida los parámetros (página 1, tamaño por defecto, orden con `dir`/`nulls`; `null`/valor inválido devuelve `false`) y `GridQueryString.Create` reconstruye la URL con página base 1. La galería Razor muestra el flujo completo con `DataGridModel` y enlaces para paginación, tamaño y orden, más una instancia independiente de `BasaltoPagination`.

```csharp
if (!GridQueryString.TryParse(Request.QueryString.Value, out GridDataRequest? request, defaultPageSize: 10, maxPageSize: 100))
{
    request = new GridDataRequest { PageIndex = 0, PageSize = 10 };
}

PaginationState pagination = new(request.PageIndex, request.PageSize, totalCount);
string nextUrl = GridQueryString.Create(pagination, request.SortDescriptors);
```

## Ejemplo Blazor

```razor
<DataGrid ItemsSource="_orders"
          Columns="_columns"
          PageSize="10"
          PageSizeOptions="_pageSizes"
          SelectionMode="SelectionMode.Multiple"
          AriaLabel="Pedidos"
          SelectionChanged="HandleSelection"
          Sorted="HandleSorted"
          PageChanged="HandlePage"
          OnCopy="HandleCopy" />

@code {
    private static readonly IReadOnlyList<GridColumn<OrderRow>> _columns =
    [
        new GridColumn<OrderRow>
        {
            Key = "id",
            Header = "Pedido",
            TextSelector = order => order.Id,
            SortKeySelector = order => order.Id,
        },
        new GridColumn<OrderRow>
        {
            Key = "amount",
            Header = "Importe",
            TextSelector = order => order.Amount.ToString("N0"),
            SortKeySelector = order => order.Amount,
            Alignment = GridColumnAlignment.End,
        },
    ];
}
```

## Accesibilidad

- Tabla semántica con `role="grid"`, `<th scope="col" role="columnheader">` y `aria-sort`; celdas `role="gridcell"` con tabindex móvil.
- `aria-label`, `aria-colcount`, `aria-rowcount` (total + 1 cuando se conoce el total), `aria-multiselectable` en modo múltiple y `aria-busy` al cargar.
- Mensajes de estado y error en regiones vivas (`aria-live="polite"` / `role="alert"`); botón de reintento enfocable.
- Paginación en `<nav aria-label="Paginación">`, página actual como `span` con `aria-current="page"`, botones deshabilitados con `disabled` nativo y resumen con `aria-live="polite"`.
- Iconos decorativos con `aria-hidden="true"`, foco visible con tokens y bloques `forced-colors` para Alto Contraste; movimiento reducido respetado por las transiciones.

## CSS y tokens

Clases: `.bsl-datagrid`, `.bsl-datagrid__viewport`, `.bsl-datagrid__viewport--virtual`, `.bsl-datagrid__table`, `.bsl-datagrid__table--variable`, `.bsl-datagrid__header` (`--center`, `--end`), `.bsl-datagrid__sort`, `.bsl-datagrid__sort-label`, `.bsl-datagrid__sort-icon`, `.bsl-datagrid__row` (`--selected`), `.bsl-datagrid__cell` (`--center`, `--end`, `--selected`), `.bsl-datagrid__message`, `.bsl-datagrid__spacer`, `.bsl-datagrid__status`, `.bsl-datagrid__error`, `.bsl-datagrid__error-text`, `.bsl-datagrid__retry`, `.bsl-pagination`, `.bsl-pagination__summary`, `.bsl-pagination__controls`, `.bsl-pagination__size`, `.bsl-pagination__size-label`, `.bsl-pagination__select`, `.bsl-pagination__pages`, `.bsl-pagination__item`, `.bsl-pagination__page` (`--current`), `.bsl-pagination__nav`, `.bsl-pagination__nav-icon` (`--double`), `.bsl-pagination__ellipsis`.

Tokens en `themes/components.json`: `grid.*` (`rowHeight`, `headerHeight`, `cellPaddingInline`, `radius`, `surface`, `headerSurface`, `headerText`, `text`, `mutedText`, `border`, `rowHover`, `rowSelected`, `rowSelectedText`, `focusRing`, `focusRingWidth`, `errorText`, `errorSurface`, `viewportMaxHeight`) y `pagination.*` (`gap`, `paddingBlock`, `paddingInline`, `radius`, `buttonRadius`, `buttonSize`, `surface`, `text`, `mutedText`, `border`, `buttonHoverSurface`, `currentSurface`, `currentText`, `disabledText`, `focusRing`, `focusRingWidth`, `selectRadius`). La altura de fila se pasa a CSS con la variable local `--_bsl-datagrid-row-height`.
