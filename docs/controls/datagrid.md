# DataGrid y BasaltoPagination

Tabla de datos con binding en memoria o remoto, paginación, ordenación, selección de fila o celda, navegación completa por teclado, copia TSV, virtualización opcional de filas fijas o variables, **edición opcional en celda con validación** y **filtrado por columna o global**.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático con enlaces GET en Razor SSR; WPF, WinForms y MAUI con edición en celda y filtrado.
- **Edición en celda:** Implementada en Core + Blazor (`EditMode="GridEditMode.Cell"`), WPF, WinForms y MAUI (contratos, estado y render visual del editor). Validación con `ValidationRules`/`ValidationEngine`; eventos `CellEditRequested`/`CellEditEnded` y `CellEditEnding` en Blazor (`CellEditCommitting` en WPF, WinForms y MAUI).
- **Filtrado:** Implementado en Core + Blazor + WPF + WinForms + MAUI (`IGridDataFilter<TItem>`, `FilterDescriptor`, `FilterOperator` con operadores `=`, `!=`, `>`, `<`, `contains`, `startsWith`, filtro global con clave `*`); `GridQueryString` serializa filtros en URLs GET para Razor SSR.
- **.NET MAUI:** `Basalto.Maui.Controls.DataGrid` cubre `ItemsSource`, `SetDataProvider<TItem>`, paginación cliente/remota con `BasaltoPagination` público e independiente, columnas explícitas (`DataGridColumn`/`Columns`) o inferidas, observación de `INotifyCollectionChanged` en `ItemsSource`, ordenación de una columna, selección de fila o celda, copia TSV, virtualización opcional con altura fija o variable (`Virtualize`, `RowHeight`, `RowHeightSelector`, `MaxVisibleRows`, `Overscan`) y estados Loading/Empty/Error con reintento y anuncios semánticos; teclado de rejilla y reciclaje de celdas quedan pendientes (ver `docs/maui.md`).
- **Galería Blazor:** `/controls/data-grid` (interactiva, incluye grid editable con validación)
- **Galería Razor:** `/controls/data-grid` (SSR con `GridQueryString` y enlaces GET)
- **Componentes:** `Basalto.Blazor.Components.DataGrid<TItem>`, `Basalto.Blazor.Components.BasaltoPagination`
- **Columna:** `Basalto.Blazor.Components.GridColumn<TItem>`
- **Enums:** `GridColumnAlignment` (`Start`, `Center`, `End`), `GridSelectionUnit` (`Row`, `Cell`), `GridEditorKind` (`Text`, `Number`, `Date`, `CheckBox`, `Multiline`), `GridEditMode` (`None`, `Cell`)
- **Núcleo:** `GridDataEngine<TItem>`, `IGridDataProvider<TItem>`, `IGridDataFilter<TItem>`, `IGridDataEditor<TItem, TValue>`, `CollectionDataProvider<TItem>`, `EditableCollectionDataProvider<TItem>`, `PaginationState`, `SortDescriptor`, `FilterDescriptor`, `FilterOperator`, `GridQueryString`, `SelectionModel`, `GridKeyboardNavigator`, `ClipboardFormatter`, `HeightIndex`, `VirtualWindow`, `DataGridCellEditContext<TItem, TValue>`, `DataGridCellEditRequestedEventArgs<TItem>`, `DataGridCellEditEndingEventArgs<TItem, TValue>`, `DataGridCellEditEndedEventArgs<TItem, TValue>`, `CellEditState`, `CellEditResult`

> **Alcance v1:** `EditMode` es `None` por defecto, por lo que el grid v1 sigue siendo de solo lectura; sin agrupación, agregados/pies, exportación, detalle maestro, columnas congeladas/reordenables/ocultables, tree, arrastre de columnas ni selección con casillas. La persistencia de selección entre páginas está fuera de v1; al cambiar de página o tamaño de página se limpia la selección. La edición en celda (`GridEditMode.Cell`) y el filtrado por columna/global son adiciones v2 opcionales que no rompen el contrato v1.

## Controles avanzados planificados para v2

Basalto v1 cubre los 17 controles de presentación y datos de solo lectura. En v2 se añaden los servicios de negocio y controles avanzados, detallados en `docs/roadmap-v2.md`:

| Grupo | Controles / servicios |
|-------|----------------------|
| **DataGrid avanzado** | Edición en celda (preview), filtrado por columna y global, agrupación con agregados, exportación CSV/TSV/XLSX/PDF, detalle maestro, columnas congeladas/reordenables/ocultables, árbol jerárquico |
| **Nuevos controles** | Tabs, TreeView, DatePicker, TimePicker, ColorPicker, Slider, Rating, FileInput/Upload, Dialog, Notification/Toast, Tooltip, Skeleton |
| **Gráficos avanzados** | Apilados, 100% apilados, combinados, radar, caja (box-plot), OHLC, waterfall, heatmap, treemap |
| **Utilidades** | QRCode, Barcode, SignaturePad, HtmlEditor (básico) |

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
| `EditMode` | `GridEditMode` | `None` | `None` mantiene la solo lectura v1; `Cell` permite editar una celda a la vez. |
| `AutoCommitOnFocusLost` | `bool` | `true` | Al perder el foco del editor o activar otra celda, `true` valida y confirma la edición; `false` la cancela. |
| `CellEditRequested` | `EventCallback<DataGridCellEditRequestedEventArgs<TItem>>` | - | Se invoca al iniciar la edición, tras activar la celda y antes de mostrar el editor. |
| `CellEditEnding` | `EventCallback<DataGridCellEditEndingEventArgs<TItem, object?>>` | - | Se invoca antes de confirmar una edición válida; `Cancel = true` detiene la confirmación y mantiene el editor abierto. |
| `CellEditEnded` | `EventCallback<DataGridCellEditEndedEventArgs<TItem, object?>>` | - | Se invoca al terminar la edición: confirmada (`Committed = true`), cancelada o con error de validación. |
| `Virtualize` | `bool` | `true` | Activa la ventana virtual cuando hay un viewport medido; desactivado renderiza todas las filas. |
| `FilterDescriptors` | `IReadOnlyList<FilterDescriptor>` | vacío | Filtros de columna aplicados antes de ordenar y paginar. Cada descriptor tiene clave de columna, operador y valor. Usa clave `*` para filtro global sobre cualquier propiedad de texto. |
| `RowHeight` | `double` | `36` | Altura fija de fila en píxeles para la virtualización. |
| `RowHeightSelector` | `Func<TItem, double>?` | `null` | Altura por fila en píxeles (virtualización variable). |
| `Overscan` | `int` | `2` | Filas extra renderizadas antes y después del viewport. |
| `AriaLabel` | `string?` | `null` | Nombre accesible de la tabla (`aria-label`). |
| `LoadingText` / `EmptyText` / `ErrorText` / `RetryText` | `string` | `Cargando.` / `No hay datos para mostrar.` / `No se pudieron cargar los datos.` / `Reintentar` | Textos de estado y del botón de reintento. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-datagrid` (la clase se fusiona con `ClassMerge`).

Propiedades de solo lectura: `Pagination` (`PaginationState`), `SortDescriptors` (`IReadOnlyList<SortDescriptor>`), `Selection` (`GridSelectionChange`) y `EditingCells` (`IReadOnlyDictionary<(int Row, int Column), DataGridCellEditContext<TItem, object?>>` con la celda en edición, vacío si no hay ninguna).

Métodos públicos de edición: `BeginEditAsync(int rowIndex, int columnIndex)`, `CommitEditAsync()` y `CancelEditAsync()`. `BeginEditAsync` lanza `InvalidOperationException` si `EditMode` no es `Cell` o la columna no es editable, y `ArgumentOutOfRangeException` si algún índice está fuera de rango; si ya hay una celda en edición la finaliza antes (confirma o cancela según `AutoCommitOnFocusLost`) y no cambia de celda si `CellEditEnding` lo cancela o la validación falla.

### Columnas editables (`GridColumn<TItem>`)

| Propiedad | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Editable` | `bool` | `false` | Habilita la edición de la columna cuando el grid usa `GridEditMode.Cell`. Exige `EditValueSelector` (si no, `ArgumentException` al renderizar). |
| `EditorKind` | `GridEditorKind` | `Text` | Editor renderizado: `Text` (`<input type="text">`), `Number` (`type="number" step="any"`), `Date` (`type="date"`), `CheckBox` (`<input type="checkbox">`) o `Multiline` (`<textarea>`). |
| `EditValueSelector` | `Func<TItem, object?>?` | `null` | Obtiene el valor actual de la celda al iniciar la edición. |
| `EditValueSetter` | `Action<TItem, object?>?` | `null` | Aplica el valor confirmado al elemento de fila. Si se omite en Blazor, el consumidor persiste el valor en `CellEditEnding`/`CellEditEnded` o en `CellEditRequested`/fuente. En WPF, WinForms y MAUI, si se omite, se intenta escribir la propiedad pública escribible cuyo nombre coincida con la clave/encabezado de la columna (y en WinForms, el valor de la celda en modo sin enlace). |
| `EditValueType` | `Type?` | `null` | Tipo destino del parser de texto por defecto cuando el valor actual es `null` o se necesita un tipo concreto. Si se omite se usa el tipo del valor actual o `double`/`DateOnly`/`bool`/`string` según `EditorKind`. |
| `EditValueFormatter` | `Func<object?, string?>?` | `null` | Convierte el valor actual en texto del editor. Por defecto `Date` usa `yyyy-MM-dd` y el resto `IFormattable` con cultura invariante. |
| `EditValueParser` | `Func<string?, object?>?` | `null` | Convierte el texto en valor. Las excepciones `FormatException`, `ArgumentException`, `InvalidCastException` y `OverflowException` se reportan como error de validación. |
| `EditValidator` | `Func<object?, IReadOnlyList<string>>?` | `null` | Valida el valor propuesto y devuelve mensajes de error (los mensajes vacíos se ignoran). Suele combinarse con `ValidationRules` o reglas propias. |

### Edición en celda

- **Inicio:** doble clic sobre una celda editable, `Enter` o `F2` con la celda enfocada, o `BeginEditAsync`. Solo se edita una celda a la vez; la celda activa pasa a ser la celda en edición y se emite `CellEditRequested`.
- **Editores:** `Text`, `Number` y `Date` usan `<input>` con `value` enlazado mediante `@oninput`; `Multiline` usa `<textarea>`; `CheckBox` confirma inmediatamente al cambiar.
- **Confirmación:** `Enter` confirma en editores de una línea; en `Multiline`, `Enter` inserta salto de línea y `Ctrl+Enter`/`Meta+Enter` confirma. Al perder el foco del editor (o al activar otra celda) se confirma si `AutoCommitOnFocusLost` es `true`, o se cancela si es `false`. `CommitEditAsync()` confirma por programación.
- **Cancelación:** `Escape` o `CancelEditAsync()` descartan el valor propuesto, limpian el error de la celda y emiten `CellEditEnded` con `Committed = false` y `State = Cancelled`.
- **Validación:** antes de confirmar se convierte el texto con `EditValueParser` o el parser integrado y se llama a `EditValidator`. Si hay errores o el texto no se puede convertir, la edición termina en `CellEditState.Error`, el valor no se aplica, la celda expone `aria-invalid="true"`, `title` y la clase `bsl-datagrid__cell--error`, y se muestra la región `role="alert"` enlazada con `aria-describedby`. Volver a editar la celda limpia su error.
- **Eventos y contexto:** `CellEditEnding` recibe `DataGridCellEditContext<TItem, object?>` con `CurrentValue`, `ProposedValue`, `CurrentItem`, `RowIndex`, `ColumnIndex`, `ColumnKey` y `State = Editing`; modificando `ProposedValue` se cambia el valor aplicado y `Cancel = true` reabre el editor. `CellEditEnded` recibe el contexto final (`Committed`, `Cancelled` o `Error`), `Errors` y `Committed`.
- **Descartes:** cambiar de página o de tamaño, ordenar, refrescar o sustituir los datos descarta la edición activa emitiendo `CellEditEnded` con estado `Cancelled` y limpia los errores de celda. Cambiar `EditMode` a `None` también descarta el estado de edición.
- **Persistencia:** el grid no persiste cambios por sí mismo; con `EditValueSetter` actualiza la fila en memoria y el consumidor debe guardar en su repositorio dentro de `CellEditEnding`/`CellEditEnded` (por ejemplo, si usa `DataProvider` remoto, llamar a su servicio y después a `RefreshAsync()`).
- **Restricciones de datos:** `EditValueSetter` no se invoca si la validación falla o `CellEditEnding.Cancel` es `true`. Si la columna usa `EditValueSetter`, el valor actualizado se ve en la celda al confirmar; si se omite, Blazor vuelve a mostrar el valor del origen y los hosts nativos intentan escribir la propiedad/celda correspondiente como se indica en la tabla de columnas.

### Edición en hosts nativos (WPF, WinForms y MAUI)

Los hosts nativos reutilizan los contratos de `Basalto.Core` (`GridEditMode`, `GridColumnEditMetadata`, `DataGridCellEditContext<object, object?>`, `DataGridCellEditRequestedEventArgs<object>`, `DataGridCellEditEndingEventArgs<object, object?>` y `DataGridCellEditEndedEventArgs<object, object?>`), no `GridColumn<TItem>`:

- **Metadata:** `RegisterColumnEditMetadata(columnIndex, new GridColumnEditMetadata { ... })` con las mismas opciones (`Editable`, `EditorKind`, `EditValueSelector`, `EditValueSetter`, `EditValueType`, `EditValueFormatter`, `EditValueParser`, `EditValidator`). `CanEditCell(rowIndex, columnIndex)` indica si la celda es editable.
- **Estado y eventos:** `EditMode` (`None` por defecto; `Cell` habilita la edición y ajusta el modo solo lectura nativo), `AutoCommitOnFocusLost`, `EditingCells`, `CellEditRequested`, `CellEditCommitting` (con `Cancel = true` para mantener el editor abierto) y `CellEditEnded`.
- **Métodos:** `BeginEditAsync`/`CommitEditAsync`/`CancelEditAsync` en WPF y `BeginEdit`/`CommitEdit`/`CancelEdit` en WinForms y MAUI. En WinForms `EditMode` y `CancelEdit` ocultan (`new`) los miembros de `DataGridView`.
- **Editores nativos:** WPF usa los editores de columna de `DataGrid` (`TextBox`, `CheckBox`, etc.) aplicando el formateador al entrar en edición; WinForms usa los editores de `DataGridView` (`TextBoxBase`, `CheckBox`, etc.) con `EditingControlShowing`; MAUI construye `Entry`, `Editor` y `Switch` en la celda.
- **Confirmar y cancelar:** en WPF y WinForms `Enter`/pérdida de foco valida y confirma, y `Escape` cancela; en MAUI se confirma con `Entry.Completed`, al alternar `Switch` o al perder el foco según `AutoCommitOnFocusLost`.
- **Errores de validación:** el valor no se aplica y la celda queda marcada. WPF resalta el borde con `BasaltoBrushGridCellErrorBorder` y muestra los mensajes en el `ToolTip`; WinForms asigna `DataGridViewCell.ErrorText` y usa los colores `DangerContainer`/`GridCellErrorText`; MAUI pinta la celda con los colores de error del tema.
- **Cambiar `EditMode` a `None`:** cierra el editor nativo y descarta la edición y los errores.

```csharp
private static readonly ValidationRule<string> CustomerRequired =
    ValidationRules.Required("El cliente es obligatorio.", "required");

private static readonly GridColumn<OrderRow>[] Columns =
[
    new GridColumn<OrderRow>
    {
        Key = "customer",
        Header = "Cliente",
        TextSelector = order => order.Customer,
        SortKeySelector = order => order.Customer,
        Editable = true,
        EditorKind = GridEditorKind.Text,
        EditValueSelector = order => order.Customer,
        EditValueSetter = (order, value) => order.Customer = value as string ?? string.Empty,
        EditValidator = value => value is string customer && CustomerRequired.IsValid(customer)
            ? []
            : [CustomerRequired.Message],
    },
    new GridColumn<OrderRow>
    {
        Key = "amount",
        Header = "Importe",
        TextSelector = order => order.Amount.ToString("N0", CultureInfo.InvariantCulture),
        SortKeySelector = order => order.Amount,
        Alignment = GridColumnAlignment.End,
        Editable = true,
        EditorKind = GridEditorKind.Number,
        EditValueType = typeof(int),
        EditValueSelector = order => order.Amount,
        EditValueSetter = (order, value) => order.Amount = Convert.ToInt32(value, CultureInfo.InvariantCulture),
    },
];
```

Para validaciones de formulario más amplias, `ValidationEngine` de `Basalto.Core` coordina reglas `ValidationRule<T>` por campo; el grid delega en `EditValidator` por columna, por lo que puede adaptarse el resultado de `ValidationEngine` (o usar las mismas reglas de `ValidationRules`) sin acoplar el control al formulario.

### Filtrado

Un `FilterDescriptor` combina una clave de columna (`Key`), un operador (`Operator`) y un valor (`Value`, que puede ser `null`). Todos los descriptores activos se combinan con **Y lógico** y se evalúan **antes de ordenar y paginar**, por lo que `TotalCount` y la paginación reflejan solo las filas que cumplen los filtros.

| Operador | Símbolo | Query (`fop`) | Semántica |
|---|---|---|---|
| `FilterOperator.Equals` | `=` | `eq` | Igualdad de valores (`Equals`); sensible al tipo y a mayúsculas en texto. |
| `FilterOperator.NotEquals` | `!=` | `ne` | Negación de `Equals`. |
| `FilterOperator.GreaterThan` | `>` | `gt` | Compara con `IComparable` si ambos valores tienen el mismo tipo; si no, compara el texto con cultura invariante sin distinguir mayúsculas. `null` es menor que cualquier valor. |
| `FilterOperator.LessThan` | `<` | `lt` | Inverso de `GreaterThan`. |
| `FilterOperator.Contains` | `contains` | `co` | Subcadena en el texto del valor, sin distinguir mayúsculas. |
| `FilterOperator.StartsWith` | `startsWith` | `sw` | Prefijo del texto del valor, sin distinguir mayúsculas. |

- **Columnas:** `Key` se resuelve por reflexión contra una propiedad pública de instancia cuyo nombre coincida sin distinguir mayúsculas; si la propiedad no existe, la fila no coincide.
- **Filtro global (`Key = "*"`):** `IsGlobal` es `true`; el valor se busca con `Contains` (sin distinguir mayúsculas) en cualquier propiedad pública legible del elemento. Un valor `null` o vacío coincide con todas las filas.
- **Validación:** el motor rechaza listas con entradas nulas o claves duplicadas (`ArgumentException`) y claves vacías en `FilterDescriptor` (`ArgumentException`).
- **Motor y proveedores:** `GridDataEngine<TItem>` expone `FilterDescriptors`, `SetFilterAsync`, `ClearFilterAsync` y `ToggleFilterAsync(key, operator, value, resetPage: true)`; reemplazar filtros vuelve a la página 0 salvo `resetPage: false`. `CollectionDataProvider<TItem>` y `EditableCollectionDataProvider<TItem>` aplican los filtros en memoria; los proveedores remotos reciben `GridDataRequest.FilterDescriptors`.
- **Blazor:** parámetro `FilterDescriptors` en `DataGrid<TItem>`; al cambiar los descriptores se descarta la edición activa, se limpia la selección y se vuelve a la página 0. En Razor SSR los filtros viajan en la URL GET (ver más abajo) y se pasan al proveedor mediante `GridDataRequest.FilterDescriptors`.
- **WPF y MAUI:** propiedad `FilterDescriptors` (en MAUI es `BindableProperty`), métodos `SetFilter`/`ClearFilter` y evento `FilterDescriptorsChanged`. WPF filtra la vista mediante `ICollectionView.Filter`; MAUI filtra las filas antes de paginar en `Refresh()` y, al cambiar filtros, descarta la edición/selección, vuelve a la página 0 y reenvía los descriptores al `GridDataEngine<TItem>` en modo `DataProvider`.
- **WinForms:** `FilterDescriptors` es de solo lectura; se actualiza con `SetFilter`/`ClearFilter`, que reasignan el `DataSource` a una lista filtrada y emiten `FilterDescriptorsChanged`. Al quitar los filtros se restaura el `DataSource` original (las instancias de fila se conservan, por lo que la edición sigue operando sobre los mismos objetos).

```csharp
private static readonly IReadOnlyList<FilterDescriptor> ActiveFilters =
[
    new FilterDescriptor("customer", FilterOperator.Contains, "ana"),
    new FilterDescriptor("amount", FilterOperator.GreaterThan, 100),
    new FilterDescriptor("*", FilterOperator.Contains, "urgente"),
];

// Blazor / Razor SSR
var request = new GridDataRequest
{
    PageIndex = 0,
    PageSize = 10,
    FilterDescriptors = ActiveFilters,
};

// WPF / MAUI
grid.SetFilter(ActiveFilters);
grid.ClearFilter();

// WinForms
grid.SetFilter(ActiveFilters);
grid.ClearFilter();
```

Para URLs GET, `GridQueryString.Create(pagination, sortDescriptors, filterDescriptors)` genera parámetros adyacentes `filter`, `fop` y `fval`:

```text
?page=1&pageSize=10&filter=customer&fop=co&fval=ana&filter=amount&fop=gt&fval=100&filter=*&fop=co&fval=urgente
```

`GridQueryString.TryParse` reconstruye `request.FilterDescriptors` (el operador omitido equivale a `eq` y el valor omitido a vacío); los filtros se conservan al crear enlaces de paginación u ordenación con la sobrecarga de tres argumentos de `GridQueryString.Create`.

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

Con edición activa, `Enter` confirma (salvo en `Multiline`, que usa `Ctrl+Enter`) y `Escape` cancela; el foco vuelve a la celda tras confirmar, cancelar o fallar la validación. La celda enfocada inicia edición con `Enter` o `F2` sobre columnas editables.

### Virtualización

Con `Virtualize="true"` y un viewport medido (el módulo JS llama a `OnViewportMetrics(scrollTop, viewportHeight)`), solo se renderizan las filas de la ventana visible más `Overscan`, con filas espaciadoras superior e inferior (`HeightIndex`/`VirtualWindow`). `RowHeightSelector` habilita alturas variables por fila. La virtualización solo aplica en hosts interactivos; en Razor SSR se pagina con enlaces GET. El componente libera el módulo y el `DotNetObjectReference` en `DisposeAsync` (idempotente).

## Razor SSR con `GridQueryString`

En Razor Pages estáticas el grid se pagina y ordena con enlaces GET (`?page=2&pageSize=10&sort=amount&dir=desc`), y los filtros se serializan con `filter`/`fop`/`fval` (`?filter=name&fop=co&fval=ana`); `GridQueryString.TryParse` valida los parámetros (página 1, tamaño por defecto, orden con `dir`/`nulls`, filtros con clave no vacía; `null`/valor inválido devuelve `false`) y `GridQueryString.Create` reconstruye la URL con página base 1. La galería Razor muestra el flujo completo con `DataGridModel` y enlaces para paginación, tamaño y orden, más una instancia independiente de `BasaltoPagination`.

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
          EditMode="GridEditMode.Cell"
          AutoCommitOnFocusLost="true"
          AriaLabel="Pedidos"
          SelectionChanged="HandleSelection"
          Sorted="HandleSorted"
          PageChanged="HandlePage"
          OnCopy="HandleCopy"
          CellEditEnded="HandleEditEnded" />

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
            Editable = true,
            EditorKind = GridEditorKind.Number,
            EditValueType = typeof(int),
            EditValueSelector = order => order.Amount,
            EditValueSetter = (order, value) => order.Amount = Convert.ToInt32(value),
        },
    ];

    private void HandleEditEnded(DataGridCellEditEndedEventArgs<OrderRow, object?> args)
    {
        if (args.Committed)
        {
            // Persistir args.Context.CurrentItem / ProposedValue en el repositorio.
        }
    }
}
```

## Accesibilidad

- Tabla semántica con `role="grid"`, `<th scope="col" role="columnheader">` y `aria-sort`; celdas `role="gridcell"` con tabindex móvil.
- `aria-label`, `aria-colcount`, `aria-rowcount` (total + 1 cuando se conoce el total), `aria-multiselectable` en modo múltiple y `aria-busy` al cargar.
- Mensajes de estado y error en regiones vivas (`aria-live="polite"` / `role="alert"`); botón de reintento enfocable.
- Paginación en `<nav aria-label="Paginación">`, página actual como `span` con `aria-current="page"`, botones deshabilitados con `disabled` nativo y resumen con `aria-live="polite"`.
- Iconos decorativos con `aria-hidden="true"`, foco visible con tokens y bloques `forced-colors` para Alto Contraste; movimiento reducido respetado por las transiciones.
- En edición, cada editor lleva `aria-label` con el encabezado de la columna; una celda con error expone `aria-invalid="true"`, `title` con los mensajes y `aria-describedby` hacia la región `role="alert"` de validación. Tras confirmar, cancelar o fallar la validación, el foco se restaura a la celda editada.

## CSS y tokens

Clases: `.bsl-datagrid`, `.bsl-datagrid__viewport`, `.bsl-datagrid__viewport--virtual`, `.bsl-datagrid__table`, `.bsl-datagrid__table--variable`, `.bsl-datagrid__header` (`--center`, `--end`), `.bsl-datagrid__sort`, `.bsl-datagrid__sort-label`, `.bsl-datagrid__sort-icon`, `.bsl-datagrid__row` (`--selected`), `.bsl-datagrid__cell` (`--center`, `--end`, `--selected`, `--editing`, `--error`), `.bsl-datagrid__editor` (`--multiline`, `--checkbox`), `.bsl-datagrid__validation`, `.bsl-datagrid__message`, `.bsl-datagrid__spacer`, `.bsl-datagrid__status`, `.bsl-datagrid__error`, `.bsl-datagrid__error-text`, `.bsl-datagrid__retry`, `.bsl-pagination`, `.bsl-pagination__summary`, `.bsl-pagination__controls`, `.bsl-pagination__size`, `.bsl-pagination__size-label`, `.bsl-pagination__select`, `.bsl-pagination__pages`, `.bsl-pagination__item`, `.bsl-pagination__page` (`--current`), `.bsl-pagination__nav`, `.bsl-pagination__nav-icon` (`--double`), `.bsl-pagination__ellipsis`.

Tokens en `themes/components.json`: `grid.*` (`rowHeight`, `headerHeight`, `cellPaddingInline`, `radius`, `surface`, `headerSurface`, `headerText`, `text`, `mutedText`, `border`, `rowHover`, `rowSelected`, `rowSelectedText`, `focusRing`, `focusRingWidth`, `errorText`, `errorSurface`, `edit.*` (`surface`, `border`, `errorSurface`, `errorBorder`, `errorText`), `viewportMaxHeight`) y `pagination.*` (`gap`, `paddingBlock`, `paddingInline`, `radius`, `buttonRadius`, `buttonSize`, `surface`, `text`, `mutedText`, `border`, `buttonHoverSurface`, `currentSurface`, `currentText`, `disabledText`, `focusRing`, `focusRingWidth`, `selectRadius`). La edición y validación usan además los tokens semánticos auditados `color.gridCellEditingBorder`, `color.gridCellEditingBackground`, `color.gridCellErrorBorder` y `color.gridCellErrorText` (48 pares de `ContrastAudit` por tema). La altura de fila se pasa a CSS con la variable local `--_bsl-datagrid-row-height`.
