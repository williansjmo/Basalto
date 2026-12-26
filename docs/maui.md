# Basalto para .NET MAUI

`Basalto.Maui` lleva los 17 controles de Basalto a **.NET MAUI** sobre `Basalto.Core`, con propiedades enlazables (`BindableProperty`), temas semánticos y gráficos dibujados con `Microsoft.Maui.Graphics` (`GraphicsView` + `ICanvas`).

- **Estado:** Preview (M4). Los 17 controles compilan para `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst` y `net10.0-windows10.0.19041.0`.
- **Versiones mínimas de plataforma:** Android 24, iOS 15, Mac Catalyst 15 y Windows 10 17763 (`10.0.17763.0`).
- **Paquete:** `Basalto.Maui` (depende de `Basalto.Core` y `Microsoft.Maui.Controls`).
- **Galería:** [`samples/Basalto.Gallery.Maui`](../samples/Basalto.Gallery.Maui).

> **Alcance honesto:** M4 entrega los 17 controles y su integración con temas, pero **no** sustituye la auditoría en dispositivos reales (TalkBack/VoiceOver/Narrator) ni la paridad completa del DataGrid web. Las limitaciones se detallan en [Limitaciones y accesibilidad](#limitaciones-y-accesibilidad).

## Requisitos y compilación

```bash
# Cargas de trabajo necesarias (Windows/macOS)
dotnet workload install maui

# Biblioteca (los cuatro TFMs)
dotnet build src/Basalto.Maui/Basalto.Maui.csproj -c Release -warnaserror

# Galería en Windows
dotnet build samples/Basalto.Gallery.Maui -t:Run -f net10.0-windows10.0.19041.0
```

Los diccionarios XAML de MAUI se generan desde `themes/*.json` con `Basalto.ThemeCompiler`:

```
src/Basalto.Maui/Resources/Styles/Generated/Light.xaml
src/Basalto.Maui/Resources/Styles/Generated/Dark.xaml
src/Basalto.Maui/Resources/Styles/Generated/HighContrast.xaml
```

`dotnet run --project tools/Basalto.ThemeCompiler -- --verify` comprueba que esos archivos coinciden con los tokens. Las clases de code-behind generadas son `partial` con `InitializeComponent()` y se registran como diccionarios de recursos estándar de MAUI.

## Inicio rápido

Referencia el proyecto o paquete `Basalto.Maui` y usa las propiedades en C# (la galería construye toda la UI en C# para evitar XAML de aplicación):

```csharp
using Basalto.Core.Controls;
using Basalto.Maui;
using Basalto.Maui.Controls;

var page = new ContentPage
{
    Content = new VerticalStackLayout
    {
        Padding = 24,
        Spacing = 12,
        Children =
        {
            new Button { Text = "Guardar", Variant = ButtonVariant.Primary },
            new TextBox { Label = "Correo", Placeholder = "tu@ejemplo.com", Required = true },
            new ToggleSwitch { Label = "Notificaciones", IsChecked = true },
            new InfoBar
            {
                Severity = InfoBarSeverity.Success,
                Title = "Guardado",
                Message = "Los cambios se aplicaron.",
            },
        },
    },
};

// Tema activo (por defecto ThemeCatalog.Light)
BasaltoTheme.Current = ThemeCatalog.Dark;
```

`ThemeHelper` (interno) engancha cada control a `BasaltoTheme.ThemeChanged` mientras está cargado en el árbol visual: al cambiar `BasaltoTheme.Current` se reaplican colores y se invalidan los gráficos. Los controles también leen `ThemeColors.*` (`MauiColor`) y `BasaltoTheme.ResolveToken("color.accent.default")`.

Los diccionarios XAML generados exponen claves como `BasaltoColorSurfaceBase`, `BasaltoColorAccentDefault`, `BasaltoRadiusMd` o `BasaltoGridRowHeight` por si prefieres consumir tokens desde XAML:

```csharp
Resources.MergedDictionaries.Add(new Basalto.Maui.Resources.Styles.Generated.Dark());
```

`Basalto.Maui.MotionPreferences` expone la preferencia de movimiento reducido del host (`Current` devuelve `MotionPreference.Reduced` o `Full`) para que los controles y las apps la respeten.

## Controles

| Control | Notas en MAUI |
|---|---|
| `Button`, `IconButton`, `ToggleButton` | Variantes Primary/Secondary/Outline/Ghost/Danger, tamaños, icono `ImageSource`, `IsLoading`/`IsEnabled`, `ToggleButton` con `IsChecked`. Estados visuales de pulsación y foco (`AccentPressed`, `AccentHover`, `FocusRing`) y indicador de carga con respeto a la preferencia de movimiento reducido. |
| `TextBox` | `Label`, `Placeholder`, `HelperText`, `ErrorText`, `HasError`, `Required`, `IsReadOnly`, `MaxLength`, `Size`. Contador de caracteres cuando `MaxLength` está configurado, estado disabled visual claro, sincronización de `IsEnabled` con el `Entry` nativo y focus ring con `FocusRing`. |
| `CheckBox`, `RadioButton`, `ToggleSwitch` | Basados en controles nativos de MAUI con estados marcado/indeterminado, grupo y on/off; `ToggleSwitch` con pista/pulgar propios, tamaños Small/Medium/Large y colores deshabilitados. |
| `ComboBox` | Envuelve `Picker` nativo con etiqueta, placeholder, ayuda, error, `Required`, `IsReadOnly`, tamaños y `SelectedIndex`/`SelectedItem` enlazables. Estados disabled/read-only visuales claros y sincronización de `IsEnabled` con el `Picker` nativo. |
| `DatePicker`, `TimePicker` | Envuelven los selectores nativos con etiqueta, placeholder superpuesto, ayuda, error, `Required`, `IsReadOnly`, tamaños y estados deshabilitados; `ValueChanged`/`TimeChanged` se emiten una sola vez por cambio. |
| `ColorPicker` | Selector de matiz, paleta de muestras, vista previa y entrada hexadecimal editable; `Required`, `IsReadOnly`, estados deshabilitado/error y un único `ColorChanged` por cambio. |
| `FileInput` | Zona de carga con icono vectorial, etiqueta, ayuda, error, `Required`, `IsReadOnly` y estados deshabilitados; envuelve `FilePicker` nativo. |
| `Slider` | Pista y pulgar propios con interacción táctil/ratón, orientación horizontal/vertical (`Vertical`), valor visible, etiqueta/ayuda/error y estados deshabilitados. |
| `Rating` | Estrellas vectoriales con medio relleno, tamaños Small/Medium/Large, `IsReadOnly`, hover y estados deshabilitados; `ValueChanged` se emite una vez por cambio. |
| `TreeView` | Nodos recursivos con chevron vectorial, expansión/colapso, selección única, hover y estados deshabilitados; `SelectedKeyChanged` se emite una vez por cambio. |
| `Card`, `Badge` | Contenedor con título/cuerpo/pie/elevación; badge con 6 tonos semánticos y 3 tamaños. Estados disabled con opacidad reducida y colores del tema; sombra de elevación con color semántico en lugar de negro hardcodeado. |
| `ProgressBar`, `ProgressRing` | Determinado/indeterminado; `ProgressRing` dibuja el arco con `ICanvas` y anima con `IDispatcherTimer`. |
| `InfoBar` | 4 severidades, título, mensaje, cierre con `IsOpen` y botón descartable. |
| `Chart`, `DonutChart`, `Sparkline` | `GraphicsView` + `IDrawable`; delegan en los modelos, layouts, escenas y resúmenes de accesibilidad de `Basalto.Core` a través de `MauiSceneRenderer`. |
| `DataGrid` | Tabla de datos construida con vistas nativas; paginación cliente o remota, ordenación, selección de fila o celda, copia TSV, virtualización fija opcional (filas de 36 DIP por defecto), edición en celda (preview), filtrado por columna/global y estados de carga/vacío/error con anuncios al lector de pantalla. Ver abajo. |
| `BasaltoPagination` | Paginador reutilizable con primera/anterior/siguiente/última, páginas visibles con elipsis, selector de tamaño de página, resumen y etiquetas semánticas; es el pie de `DataGrid` y puede usarse suelto. |

### Temas personalizados

`BasaltoTheme.Current` acepta cualquier `ThemeCatalog` de `Basalto.Core`. Los tres temas integrados (Claro, Oscuro, Alto contraste) se empaquetan como diccionarios XAML generados en `Resources/Styles/Generated/{Light,Dark,HighContrast}.xaml`.

Para crear un tema personalizado:

1. Construye un `ThemeCatalog` con tus propias paletas y tokens numéricos en `Basalto.Core`.
2. Asígnalo a `BasaltoTheme.Current` y llama a `ApplyTheme()` en el grid o en los controles que lo soporten.
3. Los diccionarios generados se validan con `ThemeCompiler --verify`; cualquier tema nuevo debe pasar esa verificación antes de incluirse en el paquete.

Los temas personalizados no dependen de reflexión y funcionan correctamente con trimming agresivo.

## DataGrid en MAUI

`DataGrid` ofrece dos modos mutuamente excluyentes:

### 1. En memoria (`ItemsSource`)

```csharp
var grid = new DataGrid
{
    ItemsSource = orders,          // IEnumerable; columnas inferidas de las propiedades públicas
    PageSize = 10,
    SelectionMode = Basalto.Core.Selection.SelectionMode.Multiple,
    AriaLabel = "Pedidos",
};
grid.Sorted += (_, e) => { /* e.ColumnHeader, e.Direction */ };
grid.SelectionChanged += (_, e) => { /* e.SelectedIndices, e.SelectedItems, e.SelectedCells */ };
```

- Paginación cliente con `PageSize`, `CurrentPage` (two-way) y `TotalCount` opcional para paginar una página ya recortada por el servidor. El pie usa `BasaltoPagination` (`MaxVisiblePages`, `PageSizeOptions`; las páginas visibles incluyen elipsis y `Mostrando X–Y de Z`).
- Observación de cambios en vivo: si `ItemsSource` implementa `INotifyCollectionChanged` (por ejemplo `ObservableCollection<T>`), el grid se suscribe y reconstruye la página al añadir, quitar, mover o restablecer elementos, sin necesidad de reasignar la propiedad. Los demás `IEnumerable` se toman como instantánea. Cada cambio limpia la selección y reinicia el desplazamiento virtualizado porque la selección es relativa a la página; si el número de columnas cambia, también se reinicia la ordenación. La suscripción se desuscribe al destruirse el `Handler` y se resincroniza al volver a crearse.
- Columnas explícitas con `Columns` (`IReadOnlyList<DataGridColumn>`): cada `DataGridColumn` define `Key` (única, no vacía; clave del `SortDescriptor` en modo proveedor), `Header` (no vacío), `TextSelector` obligatorio, `SortKeySelector` opcional (si falta, ordena por el texto) y `Sortable` (por defecto `true`; las columnas no ordenables no muestran gesto ni indicador). Si `Columns` es `null` o está vacío, se infieren por reflexión las propiedades públicas legibles del primer elemento o del tipo `TItem`; usar columnas explícitas evita esa dependencia de reflexión bajo trimming. Cambiar `Columns` reinicia la ordenación y limpia la selección.
- Un toque en el encabezado cicla ascendente → descendente → sin ordenar (`SortCycle`) y vuelve a la página 0; `Sorted` expone la columna y la dirección activas.
- Selección de fila (`SelectionUnit = GridSelectionUnit.Row`, por defecto) o de celda (`GridSelectionUnit.Cell`): `SelectionMode` (`None`/`Single`/`Multiple`), `SelectionChanged` (`SelectedIndices`/`SelectedItems` o `SelectedCells`), `ClearSelection()`. Pasar de página, ordenar, recargar o cambiar de unidad o modo limpia la selección. En táctil no existe selección de rango con `Mayús+clic`.
- Copia TSV: `BuildTsv()` genera el texto de la selección actual con `ClipboardFormatter` (filas completas en modo fila; solo las celdas seleccionadas agrupadas por fila en modo celda) y `CopySelectionAsync()` lo envía al portapapeles del sistema. El pie muestra un botón `CopyText` (`Copiar`) cuando hay selección y anuncia `CopiedText` al lector de pantalla.
- Virtualización opcional con `Virtualize = true`, `RowHeight` (por defecto 40), `MaxVisibleRows` (por defecto 10, viewport máximo) y `Overscan` (por defecto 2): solo se materializan las filas de la página en la ventana visible más el sobremuestreo, dentro de un `ScrollView` acotado. Cambiar de página, ordenar o recargar datos/columnas vuelve al inicio; una selección reconstruye la ventana conservando el desplazamiento. Si la página ya está dentro de otro `ScrollView`, el gesto de desplazamiento anidado depende de la plataforma y debe probarse en dispositivo.
- Alturas de fila variables con `RowHeightSelector` (`Func<object?, double>?`): cada fila de la página recibe su altura, se construye un `HeightIndex` y la ventana se calcula con `VirtualWindow.ForVariableRowHeight` de `Basalto.Core`. El viewport es la suma de las `MaxVisibleRows` primeras filas. Un valor no finito o no positivo (o un selector que lanza excepción) cae a `RowHeight` en vez de romper el renderizado. Sin selector se usa `VirtualWindow.ForFixedRowHeight`. En ambos casos no hay reciclaje de celdas: las vistas de la ventana se recrean.
- Los cambios entre estados de carga, vacío y error se anuncian con `SemanticScreenReader.Announce` cuando el grid está cargado.
- Ordenación estable por valor tipado cuando ambos valores comparten tipo `IComparable`; si no, por texto sin distinguir mayúsculas.
- Edición en celda (preview): `EditMode = GridEditMode.Cell` y metadatos por columna con `RegisterColumnEditMetadata(columnIndex, new GridColumnEditMetadata { Editable = true, EditorKind = …, EditValueSelector = …, EditValueSetter = …, EditValueFormatter = …, EditValueParser = …, EditValidator = … })`. Tocar una celda editable inicia la edición; los editores nativos son `Entry` (Text/Number/Date), `Editor` (Multiline) y `Switch` (CheckBox). `BeginEdit(rowIndex, columnIndex)`, `CommitEdit()` y `CancelEdit()` controlan el estado; los eventos son `CellEditRequested`, `CellEditCommitting` (con `Cancel` para mantener la edición) y `CellEditEnded`. Al perder el foco se confirma o cancela según `AutoCommitOnFocusLost`, y un error de validación deja la celda resaltada sin aplicar el valor.
- Filtrado: `FilterDescriptors` (propiedad enlazable), `SetFilter`/`ClearFilter` y `FilterDescriptorsChanged`. Los descriptores `FilterDescriptor` (clave de columna u operador global `*`) se aplican antes de paginar en modo `ItemsSource`; al cambiarlos se descarta la edición/selección y se vuelve a la página 0. En modo `SetDataProvider<TItem>` los filtros se reenvían a `GridDataRequest.FilterDescriptors`. Operadores: `Equals`, `NotEquals`, `GreaterThan`, `LessThan`, `Contains`, `StartsWith`.

### 2. Proveedor paginado (`SetDataProvider<TItem>`)

```csharp
public sealed class OrdersProvider : IGridDataProvider<OrderRow>
{
    public ValueTask<GridDataResult<OrderRow>> GetPageAsync(GridDataRequest request, CancellationToken ct = default)
    {
        // request.PageIndex, request.PageSize, request.SortDescriptors (clave = nombre de propiedad)
        // ...
    }
}

var grid = new DataGrid { AriaLabel = "Pedidos" };
grid.SetDataProvider(new OrdersProvider(), pageSize: 25);
```

- `GridDataEngine<TItem>` orquesta las peticiones: cancela las sustituidas, descarta respuestas obsoletas y expone estados `Idle`/`Loading`/`Ready`/`Empty`/`Error`.
- Los encabezados ordenan enviando `SortDescriptors` al proveedor (una columna; los descriptores usan el nombre de la propiedad como clave) y el filtrado activo se envía en `FilterDescriptors`.
- `PageSize` y `CurrentPage` reflejan el estado del motor; cambiarlos dispara `SetPageSizeAsync`/`SetPageAsync`. El pie sincroniza `BasaltoPagination` con la paginación del motor; con `TotalCount` desconocido se habilita siguiente mientras la página venga llena.
- Mientras carga con filas visibles se mantienen las filas anteriores y se muestra `LoadingText`; un error conserva las filas previas, muestra `ErrorText` y un botón `RetryText` que llama a `RetryAsync()`. Sin filas se muestra `LoadingText`, `EmptyText` o `ErrorText` según el estado.
- `RefreshAsync()` y `RetryAsync()` son públicos. `ClearDataProvider()` vuelve al modo `ItemsSource`.

### `BasaltoPagination` independiente

```csharp
var pagination = new BasaltoPagination
{
    PageIndex = 0,
    PageSize = 25,
    TotalCount = 240,
    MaxVisiblePages = 7,
    PageSizeOptions = [10, 25, 50, 100],
    NavigationLabel = "Paginación de pedidos",
};

pagination.PageChanged += (_, e) => Load(e.PageIndex);
pagination.PageSizeChanged += (_, e) => Reload(e.PageSize, pageIndex: e.PageIndex);
```

- `PageIndex`, `PageSize` y `TotalCount` son propiedades enlazables (two-way el índice y el tamaño).
- `HasNextPage` permite indicar explícitamente si existe página siguiente cuando `TotalCount` es desconocido.
- `ShowPageSizeSelector` y `ShowSummary` controlan las partes visibles; `NavigationLabel`/`PageSizeLabel` personalizan las etiquetas semánticas y visibles.
- Los valores fuera de rango lanzan `ArgumentOutOfRangeException` (índice negativo, tamaño no positivo, total negativo, `MaxVisiblePages` menor que 5, opciones de tamaño no positivas).

### Diferencias respecto al DataGrid web

Estas funciones del contrato v1 **no** están implementadas aún en MAUI y están planificadas para el endurecimiento de M4/M5:

- Navegación por teclado tipo rejilla (`GridKeyboardNavigator`) y foco móvil: en táctil la interacción es por toque.
- Reciclaje de celdas y medidas de altura automáticas: `Virtualize`/`RowHeightSelector` usan alturas declaradas, no mediciones del layout, y recrean las vistas de la ventana en cada desplazamiento.
- Selección multicolumna de rango o alterna (`Mayús+clic`/`Ctrl+clic`) en escritorio; en táctil no aplica.
- Sin `Columns` explícitas, la inferencia usa reflexión sobre las propiedades públicas del primer elemento (o del tipo `TItem` en modo proveedor). En publicaciones con trimming agresivo (`PublishTrimmed=true`) la reflexión puede eliminar propiedades y dejar columnas incompletas; en ese caso define `Columns` con `DataGridColumn`.

## Limitaciones y accesibilidad

- **Superficie semántica:** los controles usan `SemanticProperties` (`Description`/`Hint`) en botones, campos, filas y gráficos. Cada gráfico expone un resumen textual construido con `ChartAccessibilitySummary`/`DonutChartAccessibilitySummary`/`SparklineAccessibilitySummary` (título, descripción y filas de la tabla de datos) como descripción del `GraphicsView`.
- **Canvas:** `GraphicsView` no expone nodos accesibles por punto, sector o celda. Un lector de pantalla no puede recorrer series ni puntos individuales; el resumen textual es la alternativa, y el consumidor debe ofrecer una tabla de datos alternativa si el gráfico es contenido esencial. Lo mismo aplica al `ProgressRing`.
- **DataGrid:** las filas y celdas son vistas nativas con pistas semánticas, y los estados de carga/vacío/error y la copia TSV se anuncian con `SemanticScreenReader`; sigue sin existir navegación por teclado de rejilla. Los encabezados ordenables son etiquetas con gesto táctil, no botones nativos, por lo que su accesibilidad por lector de pantalla es limitada. Los editores de celda son controles nativos (`Entry`, `Editor`, `Switch`) con pista semántica, pero la validación con error no se anuncia automáticamente al lector de pantalla. Con `Virtualize` solo existen en el árbol nativo las filas de la ventana más el sobremuestreo, por lo que un lector de pantalla no puede recorrer las filas fuera de la ventana. Los controles de `BasaltoPagination` sí son botones nativos con descripciones (incluida la página actual); el selector de tamaño usa un `Picker` nativo.
- **Alto contraste:** `ThemeCatalog.HighContrast` está disponible vía `BasaltoTheme` y los diccionarios generados; no se ha auditado todavía en dispositivos con TalkBack/VoiceOver/Narrator ni con `forced-colors` del sistema.
- **Motion:** `MotionPreferences.IsReducedMotionEnabled` y `Current` consultan la preferencia del host: escala de animación en Android, `UIAccessibility.IsReduceMotionEnabled` en iOS/Mac Catalyst y `UISettings.AnimationsEnabled` (invertido) en Windows. Con movimiento reducido, los `ProgressBar` y `ProgressRing` indeterminados dibujan un indicador estático y no inician `IDispatcherTimer`; si la preferencia cambia a reducido durante la animación, el timer se detiene en el siguiente tick. La reanudación automática al volver a movimiento completo mientras el control sigue cargado no está implementada: hay que recargarlo o cambiar `IsIndeterminate`.
- **Pruebas:** `Basalto.Maui` compila y se empaqueta en CI con `-warnaserror` (el job de Windows verifica que el `.nupkg` incluya `lib/` para los cuatro frameworks), y los diccionarios XAML generados tienen pruebas en `tests/Basalto.Core.Tests/Theming/MauiAssetsTests.cs`. No hay todavía pruebas de host MAUI ni de dispositivos; la galería es la verificación manual de referencia.
- **Derecha a izquierda (RTL):** no implementado. Las publicaciones en idiomas RTL (árabe, hebreo) deben envolver el grid en un contenedor con `FlowDirection = FlowDirection.RightToLeft` si el host lo soporta; el grid mismo no ajusta automáticamente el orden de columnas ni la alineación de texto. Planificado para M5.

## Galería

`samples/Basalto.Gallery.Maui` es una app MAUI con navegación lateral por los 17 controles, selector de tema (`Claro`/`Oscuro`/`Alto contraste`) y demos construidos en C#. En Windows:

```bash
dotnet build samples/Basalto.Gallery.Maui -t:Run -f net10.0-windows10.0.19041.0
```

Los iconos y el splash de la galería son SVG originales (formas geométricas propias) incluidos en `Resources/`; no se usan assets de plantillas de terceros.
