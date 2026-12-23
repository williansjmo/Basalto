# Changelog

Todos los cambios relevantes de Basalto se documentan en este archivo.

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto usa versionado SemVer adaptado al ciclo de previews descrito en `docs/PROPUESTA-TECNICA.md`.

## [Unreleased]

### Added

- **DataGrid editable en celda (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Data`: `CellEditState`, `DataGridCellEditContext<TItem, TValue>`, `DataGridCellEditRequestedEventArgs<TItem>`, `DataGridCellEditEndingEventArgs<TItem, TValue>`, `DataGridCellEditEndedEventArgs<TItem, TValue>` y `GridEditMode`.
  - `Basalto.Blazor.Components`: `GridEditorKind` y metadatos de edición en `GridColumn<TItem>` (`Editable`, `EditorKind`, `EditValueSelector`, `EditValueSetter`, `EditValueType`, `EditValueFormatter`, `EditValueParser`, `EditValidator`); `DataGrid<TItem>` añade `EditMode`, `AutoCommitOnFocusLost`, `CellEditRequested`, `CellEditEnding`, `CellEditEnded`, `EditingCells` y `BeginEditAsync`/`CommitEditAsync`/`CancelEditAsync`. Edición de una celda con `Enter`/`F2`/doble clic, confirmación con `Enter` (o `Ctrl+Enter` en multilínea), cancelación con `Escape`, auto-commit al perder el foco, editores Text/Number/Date/CheckBox/Multiline, validación con `aria-invalid`/`aria-describedby`/`role="alert"` y descarte al paginar, ordenar, refrescar o sustituir datos.
  - Hosts nativos: WPF, WinForms y MAUI implementan contratos, estado, validación y render visual del editor; WPF y MAUI usan `CellEditCommitting` (para no chocar con eventos nativos), WinForms expone `new EditMode`/`new CancelEdit`, y los métodos públicos son `BeginEditAsync`/`CommitEditAsync`/`CancelEditAsync` en WPF y `BeginEdit`/`CommitEdit`/`CancelEdit` en WinForms y MAUI. En WPF y WinForms, `EditMode = Cell` habilita la edición nativa (`IsReadOnly`/`ReadOnly`), los editores nativos reciben el valor formateado y su contenido se captura al confirmar (`Enter`/pérdida de foco) o descartar (`Escape`), `CellEditCommitting.Cancel` mantiene el editor abierto y los errores de validación resaltan la celda sin aplicar el valor; los eventos `CellEditEnded` conservan la fila/columna/clave reales. En MAUI los editores usan el texto formateado vigente, enfocan al cargarse, conservan la celda correcta en los eventos y en la marca de validación, y el editor CheckBox usa `Switch` nativo para evitar el conflicto con el control `Basalto.Maui.Controls.CheckBox`. Los tres hosts escriben la propiedad pública coincidente (o la celda sin enlace en WinForms) si se omite `EditValueSetter`, y cambiar `EditMode` a `None` cierra el editor y descarta la edición.
  - Temas: tokens semánticos `gridCellEditingBorder`, `gridCellEditingBackground`, `gridCellErrorBorder` y `gridCellErrorText` en Light/Dark/HighContrast; tokens de componente `grid.edit.*`; 7 pares nuevos en `themes/audit.json` y `ContrastAudit` (48 pares por tema); CSS `.bsl-datagrid__cell--editing`/`--error`, `.bsl-datagrid__editor*` y `.bsl-datagrid__validation` con `forced-colors`; regenerados los 15 archivos de tema.
  - Tests: `DataGridTests` ampliado con 13 pruebas bUnit de edición (inicio, commit, cancelación, `CellEditEnding.Cancel`, validación, editores numérico/fecha/checkbox/multilínea, formateador/parser personalizados, auto-commit, descarte por paginación/orden y destinos inválidos) más casos de parámetros inválidos; `ContrastAuditTests` actualizado a 48 pares.
  - Galería y documentación: `DataGridDemo.razor` con grid editable y estado de edición; `docs/controls/datagrid.md`, `docs/roadmap-v2.md` y `ROADMAP.md` actualizados. Alcance: preview en Blazor, WPF, WinForms y MAUI; Razor SSR no aplica (estático).

- **DataGrid filtrado por columna y global (Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Data`: `FilterOperator` (`Equals`, `NotEquals`, `GreaterThan`, `LessThan`, `Contains`, `StartsWith`), `FilterDescriptor` (`Key`, `Operator`, `Value`, `IsGlobal` con clave `*`), `IGridDataFilter<TItem>`, `GridDataRequest.FilterDescriptors`; filtrado en memoria combinado con Y lógico antes de ordenar/paginar en `CollectionDataProvider<TItem>` y `EditableCollectionDataProvider<TItem>`; `GridDataEngine<TItem>` añade `FilterDescriptors`, `SetFilterAsync`, `ClearFilterAsync` y `ToggleFilterAsync`; `GridQueryString` serializa/parsea filtros con parámetros `filter`/`fop`/`fval` (`eq`/`ne`/`gt`/`lt`/`co`/`sw`) para Razor SSR.
  - Blazor: parámetro `FilterDescriptors` en `DataGrid<TItem>` (validación de nulos/duplicados, descarte de edición/selección y vuelta a página 0 al cambiarlos); `ItemsSourceProvider` delega en `CollectionDataProvider<TItem>` para aplicar los filtros.
  - WPF: `FilterDescriptors`, `SetFilter`/`ClearFilter` y `FilterDescriptorsChanged`, con filtrado visual mediante `ICollectionView.Filter`; MAUI: `FilterDescriptors` (`BindableProperty`), `SetFilter`/`ClearFilter`, `FilterDescriptorsChanged`, filtrado visual antes de paginar y reenvío al `GridDataEngine<TItem>` en modo `DataProvider`; WinForms: `FilterDescriptors` de solo lectura, `SetFilter`/`ClearFilter`, `FilterDescriptorsChanged` y reasignación del `DataSource` a una lista filtrada preservando el origen para restaurarlo al limpiar filtros.
  - Tests: 15 pruebas Core (proveedores en memoria y `GridQueryString`) y 4 pruebas bUnit de filtrado en `DataGridTests` (columnas múltiples, filtro global, validación y reenvío/actualización en proveedor remoto).
  - Documentación: `docs/controls/datagrid.md` con tabla de operadores, semántica de filtros por columna/global, ejemplos por host y URL GET; `docs/roadmap-v2.md` y `ROADMAP.md` actualizados.

- **DatePicker (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Controls`: enum `DatePickerSize` (Small/Medium/Large) con XML docs.
  - `Basalto.Blazor.Components.DatePicker`: componente nativo SSR-ready con enlace bidireccional (`Value`/`ValueChanged`), calendario mensual en línea, navegación de meses, resaltado de hoy y selección, etiqueta, ayuda, error (`aria-invalid`), placeholder, required, disabled, read-only, tamaños y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-datepicker*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/DatePicker.cs` + plantilla en `Themes/Controls.xaml` con popup de calendario), Windows Forms (control owner-draw GDI+ con popup `MonthCalendar`) y .NET MAUI (envuelve el `DatePicker` nativo con `Border` y `ThemeColors`), todos consumiendo tokens `datepicker.*`.
  - Galería y documentación: demos en Blazor (`/controls/date-picker`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/date-picker.md` (pendiente), `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-datepicker*`.

- **Tabs (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Blazor.Components.Tabs`: barra de pestañas con enlace bidireccional (`Value`/`ValueChanged`), contenido por pestaña (`RenderFragment<string>`), orientación horizontal/vertical, estados activo/desactivado y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-tabs*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/Tabs.cs` + plantilla en `Themes/Controls.xaml` con ItemsControl de botones), Windows Forms (control owner-draw GDI+) y .NET MAUI (botones apilados + `ThemeColors`), todos consumiendo tokens `tabs.*`.
  - Galería y documentación: demos en Blazor (`/controls/tabs`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/tabs.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-tabs*`.

- **TreeView (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Controls`: clase `TreeNode<TKey>` (`Key`, `Label`, `IsExpanded`, `IsSelected`, `Children`, `CanSelect`, `CanExpand`, `Data`, `AddChild`, `Find`) con XML docs.
  - `Basalto.Blazor.Components.TreeView`: componente SSR-ready con enlace bidireccional (`SelectedKey`/`SelectedKeyChanged`), nodos recursivos, expansión/colapso, selección única, estados activo/desactivado y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-treeview*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (estilo sobre `TreeView` nativo en `Themes/Controls.xaml`), Windows Forms (wrapper sobre `TreeView` nativo con colores Basalto) y .NET MAUI (nodos apilados recursivos + `ThemeColors`), todos consumiendo tokens `treeview.*`.
  - Galería y documentación: demos en Blazor (`/controls/tree-view`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/tree-view.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-treeview*`.

- **TimePicker (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Controls`: enum `TimePickerSize` (Small/Medium/Large) con XML docs.
  - `Basalto.Blazor.Components.TimePicker`: componente SSR-ready con enlace bidireccional (`Time`/`TimeChanged`), controles de incremento/decremento de hora y minuto, etiqueta, ayuda, error (`aria-invalid`), placeholder, required, disabled, read-only, tamaños y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-timepicker*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/TimePicker.cs` + plantilla en `Themes/Controls.xaml` con botones de incremento), Windows Forms (control owner-draw GDI+ con spinners) y .NET MAUI (envuelve el `TimePicker` nativo con `ThemeColors`), todos consumiendo tokens `timepicker.*`.
  - Galería y documentación: demos en Blazor (`/controls/time-picker`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/time-picker.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-timepicker*`.

- **ColorPicker (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Blazor.Components.ColorPicker`: componente SSR-ready con enlace bidireccional (`Color`/`ColorChanged`), selector de matiz, paleta de muestras, previsualización y entrada hexadecimal (`#RRGGBB`), etiqueta, ayuda, error (`aria-invalid`), placeholder, disabled, read-only y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-colorpicker*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/ColorPicker.cs` + plantilla en `Themes/Controls.xaml` con deslizador de matiz), Windows Forms (control owner-draw GDI+ con spinners y muestras) y .NET MAUI (controles nativos + `ThemeColors`), todos consumiendo tokens `colorpicker.*`.
  - Galería y documentación: demos en Blazor (`/controls/color-picker`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/color-picker.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-colorpicker*`.

- **Slider (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Blazor.Components.Slider`: componente SSR-ready con enlace bidireccional (`Value`/`ValueChanged`), mínimo/máximo/paso, orientación horizontal/vertical y `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-slider*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (estilo sobre `Slider` nativo en `Themes/Controls.xaml`), Windows Forms (wrapper sobre `TrackBar` nativo) y .NET MAUI (envuelve el `Slider` nativo + `ThemeColors`), todos consumiendo tokens `slider.*`.
  - Galería y documentación: demos en Blazor (`/controls/slider`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/slider.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-slider*`.

- **Rating (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Core.Controls`: enum `RatingSize` (Small/Medium/Large) con XML docs.
  - `Basalto.Blazor.Components.Rating`: componente SSR-ready con enlace bidireccional (`Value`/`ValueChanged`), estrellas con relleno completo/mitad/vacío, interacción por clic y teclado, `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-rating*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/Rating.cs` + plantilla en `Themes/Controls.xaml` con ItemsControl de estrellas), Windows Forms (control owner-draw GDI+ con estrellas vectoriales) y .NET MAUI (etiquetas con `TapGestureRecognizer` + `ThemeColors`), todos consumiendo tokens `rating.*`.
  - Galería y documentación: demos en Blazor (`/controls/rating`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/rating.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-rating*`.

- **Dialog (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Blazor.Components.Dialog`: componente SSR-ready con enlace bidireccional (`IsOpen`/`IsOpenChanged`), título, contenido, botones de confirmar/cancelar y cierre por clic fuera o Escape, `forced-colors`/`prefers-reduced-motion`; CSS `.bsl-dialog*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/Dialog.cs` + estilo en `Themes/Controls.xaml` con ventana modal), Windows Forms (control owner-draw GDI+) y .NET MAUI (contenedores nativos + `ThemeColors`), todos consumiendo tokens `dialog.*`.
  - Galería y documentación: demos en Blazor (`/controls/dialog`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/dialog.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-dialog*`.

- **FileInput (preview Core + Blazor + WPF + WinForms + MAUI):**
  - `Basalto.Blazor.Components.FileInput`: componente SSR-ready con enlace bidireccional (`Value`/`ValueChanged`), zona de drop, botón de examinar y entrada `<input type="file">` oculto; CSS `.bsl-fileinput*` generado desde `themes/components.json`.
  - Hosts nativos: WPF (`Controls/FileInput.cs` + plantilla en `Themes/Controls.xaml` con botón "Examinar..."), Windows Forms (control owner-draw GDI+ con botón de examinar) y .NET MAUI (envuelve `FilePicker` nativo + `ThemeColors`), todos consumiendo tokens `fileinput.*`.
  - Galería y documentación: demos en Blazor (`/controls/file-input`), Razor SSR, WPF, WinForms y .NET MAUI; `docs/controls/file-input.md`, `ROADMAP.md` y `gallery.md` actualizados. Alcance: las siete tecnologías; Razor SSR renderiza el marcado estático con las clases `bsl-fileinput*`.

- **M1 Slice 1 - Primeros controles web (Button, IconButton, ToggleButton):**
  - `Basalto.Core.Controls`: enums compartidos `ButtonVariant` (Primary/Secondary/Outline/Ghost/Danger), `ButtonSize` (Small/Medium/Large), `ButtonIconPlacement` (Start/End) con XML docs.
  - `Basalto.Blazor.Components`: componentes nativos `<button>` SSR-ready con variantes, tamaños, icono (inline SVG via `IconData`), `Loading` (spinner + `aria-busy`), `Disabled`, `Type` (button/submit/reset), `IconPlacement`, `ChildContent`, `OnClick`, atributos adicionales y merge de `class`.
    - `Button`: botón de acción con label/contenido.
    - `IconButton`: botón solo icono con `Label` obligatorio (`aria-label`) y validación en `OnParametersSet`.
    - `ToggleButton`: botón con estado alternable (`Value`/`ValueChanged` two-way binding, `aria-pressed`).
  - CSS generado en `tools/Basalto.ThemeCompiler/CssGenerator.cs` → `basalto.css`: `.bsl-button`, variantes, tamaños, `.bsl-icon-button`, `.bsl-toggle-button[aria-pressed="true"]`, spinner, capas de estado (hover/pressed/focus-visible con opacidad via CSS vars), estados disabled/loading, forced-colors (High Contrast), `@keyframes bsl-spin`, `prefers-reduced-motion`.
  - Tests bUnit: `ButtonTests` (12), `IconButtonTests` (6), `ToggleButtonTests` (5) cubren render, variantes, tamaños, iconos, estados, clicks, validación y atributos extra.
  - Galerías actualizadas: `ButtonDemo.razor`, `IconButtonDemo.razor`, `ToggleButtonDemo.razor` en Blazor; páginas `Button.cshtml`, `IconButton.cshtml`, `ToggleButton.cshtml` en Razor Pages con demos HTML/CSS idénticas; `ControlPage.razor` renderiza demos reales según slug.
  - Snapshot actualizado: `gallery-control-button.html` refleja la nueva ficha interactiva.

- **M1 Slice 2 - Controles de formulario (TextBox, CheckBox, RadioButton, ToggleSwitch):**
  - `Basalto.Core.Controls`: enums compartidos `TextBoxSize`, `CheckBoxSize`, `RadioButtonSize`, `ToggleSwitchSize` con XML docs.
  - `Basalto.Blazor.Components`: componentes nativos SSR-ready con binding bidireccional y estados accesibles:
    - `TextBox`: tipos `text`/`password`/`email`/`search`/`tel`/`url`/`number`, etiqueta, placeholder, ayuda, error (`aria-invalid` + `role="alert"`), disabled/readonly/required, tamaños, `maxlength`/`minlength`/`pattern`/`inputmode`/`autocomplete`, id automático y `aria-describedby`.
    - `CheckBox`: marcado, indeterminado (`aria-checked="mixed"`), etiqueta opcional, tamaños, disabled.
    - `RadioButton`: `Name` obligatorio (`[EditorRequired]`), selección, etiqueta opcional, tamaños, disabled.
    - `ToggleSwitch`: `role="switch"`, `aria-checked`, etiqueta opcional, tamaños, disabled.
  - CSS en `tools/Basalto.ThemeCompiler/CssGenerator.cs` → `basalto.css`: `.bsl-textbox*`, `.bsl-checkbox*`, `.bsl-radio*`, `.bsl-toggle*` con capas de estado, tamaños, `forced-colors` y `prefers-reduced-motion`.
  - Tokens en `themes/components.json`: `textbox.*`, `checkbox.*`, `radiobutton.*`, `toggleswitch.*`; regenerados `basalto.css` (Blazor y Razor), manifiesto y XAML de WPF.
  - Tests bUnit nuevos: `TextBoxTests` (18), `CheckBoxTests` (9), `RadioButtonTests` (9), `ToggleSwitchTests` (8) = 44 (total Blazor 129, total solución 991).
  - Galerías y documentación: demos Blazor (`TextBoxDemo`, `CheckBoxDemo`, `RadioButtonDemo`, `ToggleSwitchDemo`) conectadas en `ControlPage.razor`; páginas Razor Pages estáticas (`TextBox`, `CheckBox`, `RadioButton`, `ToggleSwitch`); guías `docs/controls/{textbox,checkbox,radiobutton,toggleswitch}.md`; `docs/controls/parity.md`, `ROADMAP.md` y `docs/gallery.md` actualizados.

- **M1 Slice 3 - Presentación y retroalimentación (Card, Badge, ProgressBar, ProgressRing, InfoBar):**
  - `Basalto.Core.Controls`: enums compartidos `BadgeTone` (Neutral/Accent/Success/Warning/Danger/Info), `BadgeSize`, `ProgressBarSize`, `ProgressRingSize` e `InfoBarSeverity` con XML docs.
  - `Basalto.Blazor.Components`: `ClassMerge` (fusión de `class` adicional) y componentes SSR-ready:
    - `Card`: contenedor con `Title`, cuerpo, `Footer`, `Elevated` y atributos adicionales.
    - `Badge`: etiqueta `<span>` con tonos semánticos, tamaños y atributos adicionales.
    - `ProgressBar`: `role="progressbar"`, modo determinado (`Value`/`Min`/`Max`/`ValueText`/`Label`/`LabelId`) e indeterminado, tamaños y validación de rango.
    - `ProgressRing`: indicador circular SVG con `role="progressbar"`, determinado/indeterminado, tamaños, `Label` (`aria-label`) y validación de rango.
    - `InfoBar`: 4 severidades con `role="status"`/`"alert"` y `aria-live`, título, mensaje, `ActionText`/`OnAction`, `Dismissible`/`OnDismiss`/`DismissLabel`.
  - CSS en `CssGenerator.cs`: `.bsl-card*`, `.bsl-badge*`, `.bsl-progressbar*` (animación indeterminada), `.bsl-progressring*` (spin SVG), `.bsl-infobar*`, con `forced-colors` y `prefers-reduced-motion`/`data-bsl-motion="reduced"`.
  - Tokens en `themes/components.json`: `card.*`, `badge.*`, `progressbar.*`, `progressring.*`, `infobar.*`; regenerados CSS (Blazor y Razor), manifiesto y XAML de WPF.
  - Tests bUnit nuevos: `CardTests` (5), `BadgeTests` (12), `ProgressBarTests` (13), `ProgressRingTests` (12), `InfoBarTests` (11) = 53 (más 5 casos de snapshot de galería; total Blazor 191, total solución 1053).
  - Galerías y documentación: demos Blazor (`CardDemo`, `BadgeDemo`, `ProgressBarDemo`, `ProgressRingDemo`, `InfoBarDemo`) conectadas en `ControlPage.razor`; páginas Razor Pages estáticas (`Card`, `Badge`, `ProgressBar`, `ProgressRing`, `InfoBar`); snapshots de galería para los 5 controles; guías `docs/controls/{card,badge,progressbar,progressring,infobar}.md`; `docs/controls/parity.md`, `ROADMAP.md` y `docs/gallery.md` actualizados.

- **M1 Slice 4 - ComboBox sobre `<select>` nativo:**
  - `Basalto.Core.Controls`: enum `ComboBoxSize` (Small/Medium/Large) y registro `ComboBoxOption` (`Value`, `Label`, `Disabled`) con XML docs.
  - `Basalto.Blazor.Components.ComboBox`: `<select>` nativo estilizado con `Options` validadas (sin nulos, valores únicos no vacíos y etiquetas no vacías), `Placeholder` deshabilitado, `Label`/`HelperText`/`ErrorText`, `Size`, `Disabled`, `Required`, `Name`/`InputId` (id único si se omite), binding `Value`/`ValueChanged`, y cambios ignorados hacia valores desconocidos/deshabilitados.
  - Corrección ARIA: `TextBox` y `ComboBox` emiten `aria-required="true"` como cadena en lugar de atributo booleano minimizado; snapshot de TextBox actualizado.
  - Tokens en `themes/components.json`: `combobox.*`; CSS `.bsl-combobox*` con foco, error, deshabilitado, icono de flecha decorativo, `forced-colors` y movimiento reducido; regenerados los 9 archivos de tema.
  - Tests bUnit: `ComboBoxTests` (20) y aserción ARIA actualizada en `TextBoxTests`; total Blazor 212, total solución 1074.
  - Galerías y documentación: `ComboBoxDemo.razor` conectado en `ControlPage.razor`, página estática `ComboBox.cshtml`, snapshot `gallery-control-combo-box.html`, guía `docs/controls/combobox.md`; `parity.md`, `ROADMAP.md` y `docs/gallery.md` actualizados. El popup ARIA personalizado con lista virtualizada queda pospuesto (candidato a 1.1/1.3+).

- **M1 Slice 5 - DataGrid y BasaltoPagination:**
  - `Basalto.Core.Data`: `GridDataEngine<TItem>` admite `maxVisiblePages` configurable en el constructor (validado) y `SetSortAsync`/`ToggleSortAsync` aceptan `resetPage` (predeterminado `true`) para conservar la página y ajustarla si el total se reduce.
  - `Basalto.Blazor.Components`: `DataGrid<TItem>` de solo lectura con `ItemsSource` en memoria (`CollectionDataProvider`, incluye `ObservableCollection` en vivo) o `DataProvider` remoto (`GridDataEngine`: cancelación, respuestas obsoletas descartadas, estados Loading/Empty/Error y reintento, `RefreshAsync`); paginación cliente/remota; ordenación simple/multicolumna con `Sorting`/`Sorted`, `SortComparer` y `ResetPageOnSort`; selección de fila o celda (`SelectionMode`/`GridSelectionUnit`), `SelectionChanged`; navegación completa por teclado (`GridKeyboardNavigator`); copia TSV con `ClipboardFormatter` (`OnCopy`); virtualización fija y variable (`Virtualize`, `RowHeight`, `RowHeightSelector`, `Overscan`, `OnViewportMetrics`); textos Loading/Empty/Error/Retry localizables.
  - `BasaltoPagination`: componente público reutilizable (primera/anterior/siguiente/última, números con elipsis, selector de tamaño de página, resumen "Mostrando X-Y de Z"), usado como pie del grid y documentado para uso independiente.
  - `basalto.js`: helpers `attachViewport`, `detachViewport`, `scrollViewportTo` y `focusCell` para medir el viewport virtual y enfocar celdas fuera de ventana.
  - Tokens en `themes/components.json`: `grid.*` y `pagination.*`; CSS `.bsl-datagrid*` y `.bsl-pagination*` con `forced-colors` y movimiento reducido; regenerados CSS de Blazor/Razor, manifiesto, C# y XAML de WPF.
  - Tests: `DataGridTests` (38) y `PaginationTests` (9) en bUnit; 4 casos nuevos en `GridDataEngineTests` (constructor y `resetPage`); total Blazor 260, total solución 1126.
  - Galerías y documentación: `DataGridDemo.razor` conectado en `ControlPage.razor`, página Razor SSR `DataGrid.cshtml` con `GridQueryString` y `BasaltoPagination` independiente, snapshot `gallery-control-data-grid.html`, guía `docs/controls/datagrid.md`; `docs/controls/parity.md`, `ROADMAP.md` y `docs/gallery.md` actualizados.

- **M1 Slice 6 - Chart, DonutChart, Sparkline:**
  - `Basalto.Core.Charts`: modelos inmutables `ChartModel`/`DonutChartModel`/`SparklineModel` con validación; layout automático `ChartLayout`/`DonutChartLayout`/`SparklineLayout` (ejes lineales/log/temporales/categóricos, apilado, leyenda, ticks); builders de escena `ChartSceneBuilder`/`DonutChartSceneBuilder`/`SparklineSceneBuilder`; resúmenes de accesibilidad `ChartAccessibilitySummary`/`DonutChartAccessibilitySummary`/`SparklineAccessibilitySummary` (title/desc + tabla de datos).
  - `Basalto.Blazor.Components`: `Chart` (líneas, áreas, columnas, barras; `ChartKind`, `ChartLayoutOptions`, ejes categóricos/lineales/log/time, apilado), `DonutChart` (anillo con `InnerRadiusRatio`, `GapDegrees`, `StartAngleDegrees`, leyenda), `Sparkline` (línea, área, columnas; `SparklineKind`, `SparklineLayoutOptions`); todos renderizan SVG determinista via `SvgSceneRenderer` con `MarkupString`, colores por token `var(--bsl-chart.series.N)`, `title`/`desc` ARIA, `prefers-reduced-motion` y `forced-colors`.
  - Tokens en `themes/components.json`: `chart.*`, `donutChart.*`, `sparkline.*`; CSS `.bsl-chart*`, `.bsl-donutchart*`, `.bsl-sparkline*`; regenerados CSS Blazor/Razor, manifiesto, C# y XAML WPF.
  - Tests: core chart layout/accessibility/hit-testing/keyboard (existentes); galerías Blazor interactiva + Razor SSR estática; docs `docs/controls/{chart,donut-chart,sparkline}.md`; `parity.md`, `ROADMAP.md`, `docs/gallery.md` actualizados.

- **M2 - Ola WPF (17 controles + galería):**
  - `Basalto.Wpf.Controls`: 17 controles WPF con `DependencyProperty`, `ControlTemplate` y tokens Basalto:
    - `Button`, `IconButton`, `ToggleButton`: variantes (Primary/Secondary/Outline/Ghost/Danger), tamaños (Sm/Md/Lg), icono `Geometry`, loading, disabled.
    - `TextBox`: etiqueta, placeholder, ayuda, error, tamaños, requerido, solo lectura.
    - `CheckBox`, `RadioButton`, `ToggleSwitch`: estados (marcado/indeterminado, grupo exclusivo, on/off), tamaños, disabled.
    - `ComboBox`: sobre `System.Windows.Controls.ComboBox`, etiqueta/ayuda/error/placeholder, tamaños, requerido.
    - `Card`, `Badge`: contenedor con título/cuerpo/pie/elevación; badge con 6 tonos semánticos y 3 tamaños.
    - `ProgressBar`, `ProgressRing`: determinado/indeterminado, tamaños.
    - `InfoBar`: 4 severidades, título/mensaje, descartable, evento `Dismissed`.
    - `DataGrid`: solo lectura, paginación (`PageSize`/`CurrentPage`/`TotalCount`), ordenación, selección.
    - `Chart`, `DonutChart`, `Sparkline`: gráficos cartesianos, anillo y mini-gráfico con `ControlTemplate`.
  - `Basalto.Gallery.Wpf`: galería con demos interactivos para los 17 controles, selector de tema (Claro/Oscuro/Alto contraste) y catálogo compartido.
  - Documentación: `ROADMAP.md` (progreso M2), `docs/gallery.md` (galería WPF) actualizados.

- **M3 - Ola Windows Forms (17 controles + galería):**
  - `Basalto.WinForms`: nuevo proyecto con `UseWindowsForms` y referencia a `Basalto.Core`; `BasaltoTheme` estático con temas Light/Dark/HighContrast y conversión `BasaltoColor` → `System.Drawing.Color`.
  - `Basalto.WinForms.Controls`: 17 controles con painting personalizado (GDI+ `GraphicsPath` redondeado) y tokens Basalto:
    - `Button`, `IconButton`, `ToggleButton`: variantes (Primary/Secondary/Outline/Ghost/Danger), tamaños (Sm/Md/Lg), estados hover/pressed/disabled/loading.
    - `TextBox`: etiqueta, ayuda, error, tamaños.
    - `CheckBox`, `RadioButton`, `ToggleSwitch`: estados (marcado/indeterminado, grupo, on/off), tamaños.
    - `ComboBox`: sobre `System.Windows.Forms.ComboBox` con `OwnerDrawFixed`, etiqueta/ayuda/error, tamaños, chevron.
    - `Card`, `Badge`: contenedor con título/elevación; badge con 6 tonos semánticos y 3 tamaños.
    - `ProgressBar`, `ProgressRing`: determinado/indeterminado con animación por `Timer`, tamaños.
    - `InfoBar`: 4 severidades, título/mensaje, descartable, evento `Dismissed`.
    - `DataGrid`: sobre `DataGridView` de solo lectura, paginación, estilos Basalto.
    - `Chart`, `DonutChart`, `Sparkline`: gráficos cartesianos, anillo con leyenda, mini-gráfico con painting GDI+.
  - `Basalto.Gallery.WinForms`: galería con demos interactivos para los 17 controles, selector de tema (Claro/Oscuro/Alto contraste) y catálogo compartido.
  - Documentación: `ROADMAP.md` (progreso M3), `docs/gallery.md` (galería WinForms) actualizados.

- **M4 - Ola .NET MAUI (Preview: 17 controles + galería):**
  - `Basalto.Maui`: biblioteca empaquetable `net10.0-android;net10.0-ios;net10.0-maccatalyst;net10.0-windows10.0.19041.0` (Android 24, iOS/Mac Catalyst 15, Windows 10 17763) con `BasaltoTheme` (`Current`, `ThemeChanged`, `UseLight`/`UseDark`/`UseHighContrast`, `ResolveColor`/`ResolveToken`), `ThemeColors` y `ThemeHelper` (suscripción por `Loaded`/`Unloaded` al cambio de tema).
  - `Basalto.Maui.Rendering`: `MauiSceneRenderer` dibuja escenas de `Basalto.Core` sobre `Microsoft.Maui.Graphics` (`ICanvas`).
  - `Basalto.Maui.Controls`: 17 controles con `BindableProperty` y tokens: `Button`, `IconButton`, `ToggleButton`, `TextBox`, `CheckBox`, `RadioButton`, `ToggleSwitch`, `ComboBox` (sobre `Picker` nativo), `Card`, `Badge`, `ProgressBar`, `ProgressRing`, `InfoBar`, `DataGrid`, `Chart`, `DonutChart` y `Sparkline`. Los gráficos usan `GraphicsView` + `IDrawable` y los layouts/escenas/resúmenes de accesibilidad de `Basalto.Core`.
  - `DataGrid` MAUI: modo `ItemsSource` (paginación cliente con `BasaltoPagination`, columnas explícitas `DataGridColumn`/`Columns` o inferidas, ordenación por clic asc → desc → sin orden, `Sorted`, selección de fila o celda con `SelectionMode`/`SelectionUnit`/`SelectionChanged`/`SelectedCells`, copia TSV con `BuildTsv`/`CopySelectionAsync` y botón `CopyText`, anuncios con `SemanticScreenReader`) y modo `SetDataProvider<TItem>(IGridDataProvider<TItem>)` respaldado por `GridDataEngine<TItem>` (cancelación y descarte de respuestas obsoletas, estados Loading/Empty/Error con reintento, `RefreshAsync`/`RetryAsync`, paginación y ordenación remotas, `LoadingText`/`EmptyText`/`ErrorText`/`RetryText`/`CopiedText`). Limitaciones documentadas: sin teclado de rejilla ni virtualización.
  - `BasaltoPagination` MAUI: componente público independiente y pie de `DataGrid` con primera/anterior/siguiente/última, páginas visibles con elipsis, selector de tamaño de página (`PageSizeOptions`), resumen, `HasNextPage` cuando el total es desconocido, etiquetas semánticas y eventos `PageChanged`/`PageSizeChanged`.
  - Temas MAUI generados: `MauiXamlGenerator` en `tools/Basalto.ThemeCompiler` emite `src/Basalto.Maui/Resources/Styles/Generated/{Light,Dark,HighContrast}.xaml` (paletas `BasaltoColor*` y tokens numéricos) y code-behind `partial` con `InitializeComponent()`; `ThemeCompiler --verify` los valida.
  - `samples/Basalto.Gallery.Maui`: galería MAUI con navegación por los 17 controles, demos en C#, selector de tema (Claro/Oscuro/Alto contraste), andamiaje de plataformas Android/iOS/Mac Catalyst/Windows e iconos/splash SVG originales.
  - `tests/Basalto.Core.Tests/Theming/MauiAssetsTests.cs`: 3 pruebas de los diccionarios XAML generados (clase, paleta, tokens numéricos y code-behind).
  - `Basalto.Maui.MotionPreferences`: preferencia de movimiento reducido del host (`Current`/`IsReducedMotionEnabled`) conectada a `ProgressBar` y `ProgressRing` indeterminados (indicador estático y sin `IDispatcherTimer` cuando está activa).
  - Endurecimiento MAUI: los gráficos recalculan su resumen semántico y se invalidan al cambiar de tamaño; `CheckBox` escala y colorea la marca indeterminada con el tamaño y tema activos; `InfoBar` centra el botón de cierre y elimina el espaciado extra cuando no es descartable; `DataGrid` incorpora columnas explícitas (`DataGridColumn`/`Columns`) para evitar la dependencia de reflexión bajo trimming, virtualización opcional (`Virtualize`, `RowHeight`, `RowHeightSelector`, `MaxVisibleRows`, `Overscan` con `VirtualWindow`/`HeightIndex`), observación de `INotifyCollectionChanged` en `ItemsSource` (con resincronización al reconstruirse el `Handler`), además de anuncios de estado y copia TSV.
  - Documentación y CI: `docs/maui.md` (uso, controles, DataGrid y limitaciones de accesibilidad), `docs/gallery.md`, `docs/controls/parity.md`, `ROADMAP.md`, `CHANGELOG.md` y `README.md` actualizados; job de Windows instala la carga de trabajo `maui` antes de compilar la solución.

- Fundaciones del repositorio: `global.json`, `Directory.Build.props`, `Directory.Build.targets`, `Directory.Packages.props`, `.editorconfig`, `.gitattributes`, `nuget.config` y `Basalto.slnx`.
- Licencia `0BSD` (`LICENSE`) y documentos legales/operativos (`NOTICE`, `THIRD-PARTY-NOTICES.md`, `AUTHORS.md`, `MAINTAINERS.md`).
- `Basalto.Core` (net10.0, cero dependencias):
  - `BasaltoColor` (RGBA de 8 bits, parseo/formatos hex, luminancia relativa, contraste WCAG, composición source-over).
  - `Contrast`, `ThemeVariant`, `Theme`, `SemanticPalette`, `ThemeCatalog` y `DesignTokens` (primitivas generadas y capas de estado).
  - `ContrastAudit` con 41 pares semánticos auditados por tema.
  - Datos de grid: `PaginationState`, `SortDescriptor`/`SortDirection`/`NullOrder`/`SortCycle`, `GridDataRequest`/`GridDataResult`/`IGridDataProvider<T>`, `SortComparer<T>` (orden estable multiclumna con control de nulos), `CollectionDataProvider<T>`, `GridDataEngine<T>` (cancelación, versionado de respuestas obsoletas, estados Idle/Loading/Ready/Empty/Error y reintento) y `GridQueryString` (URLs de paginación/ordenación para SSR).
  - Virtualización: `HeightIndex` (árbol Fenwick de alturas variables con actualización y búsqueda O(log n)) y `VirtualWindow` (ventana visible con overscan para altura fija o variable).
  - Interacción: `FocusOrigin`/`ShowsFocusRing`, `ControlStateMachine` (hover, pressed, focus visible, dragging, disabled, `StateLayerKind` con prioridad y composición de capa de estado, activación con Enter/Space/pointer).
  - Validación: `ValidationRule<T>`, `ValidationRules` (required, min/max/length, pattern, email), `ValidationError`, `ValidationEngine` (campos tipados, reglas en orden, agregación, reset y evento `ValidationChanged`).
  - Selección y navegación: `SelectionModel`/`SelectionMode`/`SelectionIntent` (modos none/single/multiple, ancla de rango, índice activo, clamped al cambiar el número de elementos y evento `SelectionChanged`), `GridKeyboardNavigator`/`GridCell`/`GridKey`/`GridNavigationModifiers`/`GridNavigationResult` (flechas, Home/End con Control, PageUp/PageDown, Tab/Shift+Tab y extensión con Shift) y `ClipboardFormatter` (TSV con escape de tabuladores, saltos de línea y comillas).
  - Comandos: `AsyncCommandState` (predicado `CanExecute` en vivo, ejecución única con protección de reentrada, cancelación cooperativa, `LastError`/`WasCanceled`, `RefreshCanExecute`, `Reset` y eventos `StateChanged`/`CanExecuteChanged`).
  - Animación: `MotionPreference`, `Easing` (lineal y Bézier cúbica compatible con CSS con presets de tokens), `AnimationSpec` (retardo/duración/easing, presets de duración, progreso normalizado y evaluación, `For(MotionPreference)`), `SpringSpec` (resortes subamortiguados, críticos y sobreamortiguados) y `Transition` (transición temporizada o de resorte con movimiento reducido).
  - Gráficos (modelo y ejes): `ChartPoint`, `ChartSeries`, `ChartKind`/`ChartModel` (series únicas con snapshot inmutable, título y categorías opcionales, apilado validado), `Scale`/`ScaleKind` (lineal, tiempo en milisegundos Unix, logarítmica y categoría/banda con padding, rangos invertidos e inversa continua) y `TickGenerator` (pasos 1/2/5, ticks numéricos y ticks de tiempo con alineación UTC fija o por meses/años calendario).
  - Gráficos (reducción y apilado): `LttbDownsampler` (LTTB O(n) que conserva primero/último, extremos y empates al primer candidato, con objetivos 1/2 y copias en solo lectura) y `StackAccumulator`/`StackedPoint` (apilado por X exacta en orden de series, positivos y negativos separados desde cero, `Base <= Top`, detección de X duplicada por serie y desbordamiento).
  - Gráficos (layout, escena, interacción y accesibilidad): `ChartLayout`/`ChartLayoutOptions`/`ChartAxisKind`/`ChartMargins`/`ChartTick`/`ChartLegendItem`/`ChartSeriesLayout`/`ChartPointLayout` (márgenes, título, leyenda, bandas de categoría, ejes automáticos/lineales/tiempo/log/categoría, dominios con inclusión de cero o expansión de valor único, ticks con formato invariante y geometría agrupada o apilada para línea, área, columna y barra); primitivas de escena en `Basalto.Core.Rendering` (`ScenePoint`, `SceneSize`, `SceneRect`, `SceneStroke`, nodos `SceneRectangle`/`SceneLine`/`ScenePolyline`/`SceneCircle`/`SceneText` y `RenderScene`); `ChartSceneBuilder` (cuadrícula, ejes, series, etiquetas, título y leyenda con tokens `chart.series.*`); `ChartHitTester`/`ChartHitResult` (barras por rectángulo y puntos por tolerancia con desempate estable); `ChartAccessibilitySummary`/`ChartTableRow` (título, descripción y tabla de datos por categoría/X/tiempo) y `ChartKeyboardNavigator`/`ChartKey`/`ChartPointReference`/`ChartNavigationResult` (navegación por series y puntos con clamping y omisión de series vacías).
  - Gráficos (Donut y Sparkline): `DonutSlice`/`DonutChartModel`/`DonutChartLayoutOptions`/`DonutSliceLayout`/`DonutChartLayout` (total con detección de desbordamiento, leyenda, anillo con ratio interno, ángulos de inicio/hueco, porciones cero o suprimidas por hueco y tokens `chart.series.*` cíclicos); `DonutChartSceneBuilder` (polígonos anulares por porción visible, título y leyenda con tokens), `DonutChartHitTester`/`DonutChartHitResult` (anillo, hueco, huecos angulares y desempate a la porción posterior) y `DonutChartAccessibilitySummary` (título, descripción y tabla porción/valor/porcentaje invariante); `SparklineKind`/`SparklineModel`/`SparklineLayoutOptions`/`SparklinePointLayout`/`SparklineLayout` (línea, área y columnas con línea base cero, dominio expandido para valores planos, margen de trazo y barras por ranura), `SparklineSceneBuilder` (polilínea, área rellena con borde, marcador único y columnas con omisión de barras nulas) y `SparklineAccessibilitySummary` (título, descripción con primero/último/mínimo/máximo y tabla índice/valor).
  - Render, texto e iconos: `CssTokenVariables` (rutas de token a propiedades CSS `--bsl-*`), `IBasaltoCanvas`/`SceneRenderer`/`RecordingCanvas` (contrato de pintado nativo, despacho ordenado de nodos y grabadora para pruebas), `SvgSceneRenderer` (SVG determinista con referencias `var(--bsl-*)`, `title`/`desc`, ARIA por prefijo e identificadores, títulos por nodo escapados y formato invariante), `ITextMeasurer`/`TextLayout` (medición, truncado con elipsis y ajuste de línea con rotura de palabras y protección de pares surrogados) e `IconData`/`IconCatalog` (iconos vectoriales propios 24×24 con render SVG decorativo o etiquetado y `currentColor`).
- `tools/Basalto.ThemeCompiler`: compila `themes/*.json` a C#, CSS y XAML de WPF, con auditoría de contraste bloqueante y modo `--verify`.
- Temas: `themes/primitives.json`, `themes/semantic.{light,dark,highcontrast}.json`, `themes/components.json`, `themes/audit.json`.
- Assets generados:
  - `src/Basalto.Core/Theming/Generated/BasaltoThemes.g.cs` y `DesignTokens.g.cs`.
  - `src/Basalto.Blazor/wwwroot/basalto.css` y `basalto.manifest.json` (copia idéntica en `Basalto.Razor`).
  - `src/Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml`.
- `Basalto.Blazor` (RCL): `basalto.css`, manifiesto, módulo `basalto.js` mínimo y componente `ThemeProvider` (con liberación del módulo al desmontarse).
- `Basalto.Blazor.Hybrid` (RCL): puente opcional de host con `HybridSafeArea`, `HybridHostState`, `HybridHostStateChangedEventArgs`, `IHybridHost`, `JsInteropHybridHost` (adaptador `window.basaltoHost` con `getState`/`subscribe`/`requestBack`), `HybridHostServiceCollectionExtensions`, componente `HybridProvider` y módulo `basalto.hybrid.js` (variables `--bsl-safe-area-*`, `data-bsl-motion`, `data-bsl-can-go-back` y reducción de duración de movimiento); documentación en `docs/hybrid.md`.
- `Basalto.Razor` (RCL): assets web compartidos.
- `Basalto.Wpf`: diccionarios de recursos generados, `Themes/Generic.xaml` y `ThemeInfo`.
- `tests/Basalto.Core.Tests`: 858 pruebas xUnit (color, contraste, catálogo de temas, tokens y capas de estado, paginación/ordenación/query string, motor de datos con concurrencia y cancelación, índice de alturas y ventana virtual, máquina de estados de interacción/foco, validación, selección/navegación por teclado y formato TSV, comando asíncrono con cancelación/reentrancia, easing, animación temporizada, resortes, transiciones, modelo de gráfico, escalas lineal/tiempo/log/categoría, generador de ticks numéricos y de tiempo, LTTB, apilado de series, layout de gráficos, primitivas de escena, constructor de escena, hit-testing, resumen de accesibilidad, navegación por teclado de gráficos, gráficos donut y sparkline, variables CSS de tokens, render SVG de escenas, despacho a canvas y grabadora, medición/truncado/ajuste de texto e iconos).
- `tests/Basalto.Blazor.Tests`: 46 pruebas bUnit/xUnit de `ThemeProvider` (mapeo de temas, actualización y alta/baja), de `Basalto.Blazor.Hybrid` (área segura, instantáneas de estado, saneo y ciclo de vida de `JsInteropHybridHost`, render/actualización/disposición de `HybridProvider`, cascada de estado y registro DI) y snapshots HTML de la galería Blazor (inicio, ficha de control y control no encontrado).
- `Basalto.Templates`: paquete de plantillas `dotnet new` con `basalto-blazor` (Blazor Web App Interactive Server con `ThemeProvider`), `basalto-razor` (Razor Pages estáticas) y `basalto-wpf` (aplicación WPF con diccionario `Light`); catálogo `TemplateCatalog` y documentación en `docs/templates.md`.
- `tests/Basalto.Templates.Tests`: 4 pruebas xUnit de metadatos del paquete, manifiestos `template.json`, salidas primarias, parámetro `basaltoVersion` y referencias de paquete de cada plantilla.
- `samples/`: galerías esqueleto M0 con catálogo compartido de los 17 controles (`Basalto.Gallery.Shared`) y anfitriones Blazor Web App Interactive Server, Razor Pages y WPF; documentadas en `docs/gallery.md`.
- Gobernanza: `CONTRIBUTING.md` (DCO 1.1), `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1), `SECURITY.md`, `GOVERNANCE.md`, `ROADMAP.md`, ADR 0001–0004 y archivos de `.github/`.
- CI: workflow `ci.yml` (build con warnings como errores, tests, verificación de temas generados). Los ocho proyectos empaquetables se empaquetan en CI (`Basalto.Core`, `Basalto.Blazor`, `Basalto.Blazor.Hybrid`, `Basalto.Razor`, `Basalto.Wpf`, `Basalto.WinForms`, `Basalto.Maui` y `Basalto.Templates`) y se comprueba que cada paquete incluya una carpeta `lib/` por framework objetivo.

### Changed

- **Rediseño visual «Obsidiana + Cobalto» en las siete tecnologías:**
  - Tokens renovados: `surface.overlay`, `border.hairline`, `border.control`, `accent.container`/`accent.onContainer`, `focus.halo`, `selection.container`/`selection.onContainer`/`selection.indicator`, `gridCellEditing*` y `gridCellError*`; jerarquía de bordes (decorativo `hairline`, contenedor `subtle`, interactivo `control`, énfasis `strong`).
  - Escalas renovadas: radios sm 6 / md 10 / lg 14 / xl 16 / full 999; tipografía display 32 / title 24 / subtitle 18 / body 14 / label 12 / caption 11; movimiento fast 120 / normal 180 / slow 260 / emphasized 360 ms; elevación re-entonada en azul profundo (`rgba(8, 15, 30, …)`).
  - DataGrid: fila 42 / cabecera 44, radio `lg`, borde `hairline`, cabecera sobre `surface.sunken` con texto secundario, y selección con tinte `selection.container` + texto `selection.onContainer` + indicador lateral de 3 px `selection.indicator` (sustituye al relleno sólido de acento); edición y error de celda con sus propios pares de tokens auditados.
  - Componentes: contenedores con borde `hairline` y superficie `raised`; campos y botones secundarios/outline con borde `control`; estados deshabilitados en borde `hairline`; foco con halo en inputs y botones; tarjetas, gráficos y paginación con borde `hairline` y radio `lg`; paginación actual a `accent.container`/`accent.onContainer`.
  - Aplicado en Blazor Server/WASM/Hybrid, Razor SSR, WPF, Windows Forms y .NET MAUI a través de `ThemeCompiler` (15 archivos regenerados a partir de `themes/*.json`, sin edición manual de salidas); auditoría de contraste ampliada a 55 pares; galerías y demos actualizadas a superficies oscuras primero; `docs/adr/0006-sistema-visual-obsidiana-cobalto.md` registra la decisión.

### Fixed

- **Temas WPF: la galería `Basalto.Gallery.Wpf` arranca de nuevo.**
  - `Themes/Controls.xaml` usa `{DynamicResource}` para los tokens `Basalto*`: WPF no resuelve `StaticResource` desde diccionarios combinados hermanos (`Generated/Light.xaml` y `Controls.xaml` en `Generic.xaml`), lo que lanzaba `XamlParseException` ("No se puede encontrar el recurso con el nombre 'BasaltoButtonPaddingInlineMd'").
  - `tools/Basalto.ThemeCompiler/XamlGenerator.cs` emite ahora en cada tema WPF los brushes de tokens de componente (p. ej. `BasaltoBrushToggleswitchTrackOff`, `BasaltoBrushToggleswitchThumb`), tamaños de fuente (`BasaltoFontSize*`), recursos `Thickness` para `paddingInline` (`BasaltoButtonPaddingMd`, etc.) y `CornerRadius` para radios (`BasaltoCornerRadiusMd`, etc.); regenerados `src/Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml`.
  - Corregidos en `Controls.xaml` el `BasedOn` inválido de `ToggleButton` (ahora sobre `System.Windows.Controls.Primitives.ToggleButton`) y los `Trigger` sin `Value` de `Label`, `HelperText`, `ErrorText`, `Title` y `Footer` (visibilidad por defecto `Visible` y colapso con nulo/vacío).
  - `samples/Basalto.Gallery.Wpf/App.xaml` vuelve a combinar `Generated/Light.xaml` (según `docs/templates.md`); el selector de tema sigue funcionando con recursos dinámicos.
  - Nuevas pruebas `tests/Basalto.Core.Tests/Theming/WpfAssetsTests.cs`: tokens generados por tema, referencias de `Controls.xaml` resolubles en los tres temas, ausencia de `StaticResource Basalto*` y de `Trigger` sin `Value`.

## [0.1.0-preview.1] - No publicado

Primera preview planificada de fundaciones (M0). Se publicará cuando se cumplan los criterios de la sección 12.4 de la propuesta técnica.
