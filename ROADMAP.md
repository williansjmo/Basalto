# Roadmap de Basalto

Basalto cubre siete tecnologías con cinco implementaciones de UI reales sobre un único núcleo headless. La hoja de ruta es deliberadamente incremental para no comprometer calidad ni sostenibilidad. Las estimaciones son orientativas (persona-semanas) y no constituyen compromisos de fecha.

## Fases

| Fase | Versión | Tecnologías | Contenido principal | Esfuerzo indicativo |
|---|---|---|---|---|
| **M0 — Fundaciones** (en curso) | `0.1.0-preview` | Núcleo + assets web + WPF base | `Basalto.Core` (theming/tokens/contraste, datos/paginación/ordenación y virtualización, estados, validación, selección/teclado, gráficos con layout/escena/hit-test/accesibilidad, render SVG, texto e iconos ya disponibles), `ThemeCompiler` (C#/XAML/CSS + auditoría + `--verify`), `Basalto.Blazor.Hybrid`, `Basalto.Templates`, galerías esqueleto, repo, CI, gobernanza, ADR. | 8–10 |
| **M1 — Ola web** | `0.2`–`0.4` | Blazor Server, Blazor WebAssembly, Blazor Hybrid, Razor | `Basalto.Blazor`, `Basalto.Razor`, `Basalto.Blazor.Hybrid`: 17 controles, fallbacks estáticos, módulo JS, bUnit + Playwright + axe, galerías web y plantillas. | 24–32 |
| **M2 — WPF** | `1.0.0` | + WPF | `Basalto.Wpf`: 17 controles, peers propios, auditoría Narrator/NVDA, alto contraste y DPI, galería WPF. | 14–18 |
| **M3 — Windows Forms** | `1.1.0` | + Windows Forms | `Basalto.WinForms`: 17 controles, `AccessibleObject`, DPI PerMonitorV2, paletas, galería. | 12–16 |
| **M4 — .NET MAUI** | `1.2.0` | + .NET MAUI (siete cubiertas) | `Basalto.Maui`: 17 controles, auditoría Android/iOS, puente Hybrid. | 16–22 |
| **M5 — Continuo** | `1.3+` / `2.0` | Todas | Nuevos controles, servicios de negocio (DataGrid editable, filtrado, exportación), gobernanza y comunidad. | continuo |

Total estimado hasta cubrir las siete tecnologías: **≈ 74–98 persona-semanas**.

## Alcance v1 (17 controles)

1. Button · 2. IconButton · 3. ToggleButton · 4. TextBox · 5. CheckBox · 6. RadioButton · 7. ToggleSwitch · 8. ComboBox* · 9. Card · 10. Badge · 11. ProgressBar · 12. ProgressRing · 13. InfoBar · 14. DataGrid (solo lectura, con binding, paginación y ordenación, más `BasaltoPagination` pública) · 15. Chart cartesiano · 16. DonutChart · 17. Sparkline.

\* ComboBox es candidato a deslizarse a 1.1 si el coste de accesibilidad/virtualización lo exige.

Fuera de v1 (previsto para 1.3+/2.0): edición en celda, filtrado, agrupación, agregados, exportación, detalle maestro, columnas congeladas/reordenables/ocultables, selección persistente, scroll infinito remoto, etc. Ver `docs/PROPUESTA-TECNICA.md` §7.3 y §7.4. `DatePicker`, `Tabs`, `TreeView` y `TimePicker` se entregan como preview en las siete tecnologías sobre `Basalto.Core`. `ColorPicker` se añade como preview en las siete tecnologías sobre `Basalto.Core`.

## Próximos hitos técnicos inmediatos (M0)

- [x] Compilador de temas con auditoría de contraste y `--verify`.
- [x] Tokens y paletas semánticas Light/Dark/HighContrast en C#, CSS y XAML.
- [x] `Basalto.Blazor` con CSS, manifiesto y `ThemeProvider`; `Basalto.Wpf` con diccionarios generados.
- [x] `Basalto.Core` datos y virtualización: `GridDataEngine`, `PaginationState`, `SortDescriptor`/`SortCycle`/`SortComparer`, `GridQueryString`, `CollectionDataProvider`, `HeightIndex`/`VirtualWindow`.
- [x] `Basalto.Core` interacción y validación: `ControlStateMachine`/`FocusOrigin`/`FocusOriginExtensions`, capas de estado y `ValidationEngine`/`ValidationRule<T>`/`ValidationRules`/`ValidationError`.
- [x] `Basalto.Core` selección y navegación: `SelectionModel`/`SelectionIntent`, `GridKeyboardNavigator`, `ClipboardFormatter`.
- [x] `Basalto.Core` comandos y animación: `AsyncCommandState`, `MotionPreference`, `Easing`, `AnimationSpec`, `SpringSpec`, `Transition`.
- [x] `Basalto.Core` gráficos I: `ChartPoint`, `ChartSeries`, `ChartKind`/`ChartModel`, `Scale`/`ScaleKind` (lineal, tiempo, categoría/banda, log) y `TickGenerator` (1/2/5 y tiempos).
- [x] `Basalto.Core` gráficos II: `LttbDownsampler` y `StackAccumulator`/`StackedPoint`.
- [x] `Basalto.Core` gráficos III: `ChartLayout`/opciones, primitivas `RenderScene`/nodos, `ChartSceneBuilder`, `ChartHitTester`, `ChartAccessibilitySummary` y `ChartKeyboardNavigator`.
- [x] `Basalto.Core` gráficos IV: `DonutSlice`/`DonutChartModel`/`DonutChartLayout`/`DonutChartSceneBuilder`/`DonutChartHitTester`/`DonutChartAccessibilitySummary` y `SparklineModel`/`SparklineLayout`/`SparklineSceneBuilder`/`SparklineAccessibilitySummary`.
- [x] `Basalto.Core` render, texto e iconos: `CssTokenVariables`, `IBasaltoCanvas`/`SceneRenderer`/`RecordingCanvas`, `SvgSceneRenderer`, `ITextMeasurer`/`TextLayout`, `IconData`/`IconCatalog`.
- [x] `Basalto.Blazor.Hybrid` y pruebas bUnit/xUnit en `tests/Basalto.Blazor.Tests`.
- [x] `Basalto.Templates`, galerías esqueleto y snapshots HTML.
- [ ] Publicación de la política DCO y verificación de marca/dominio antes de aceptar PR externos.
- [x] `Basalto.WinForms` (M3) y `Basalto.Maui` (M4) entregados en Preview sobre el núcleo estable.

## Rediseño visual «Obsidiana + Cobalto» (preview, no publicado)

Aplicado en las siete tecnologías sobre los tokens regenerados por `ThemeCompiler` (sin editar salidas generadas a mano):

- **Tokens y jerarquía:** `surface.overlay`, `border.hairline` (decorativo/contenedor), `border.control` (interactivo), `accent.container`/`accent.onContainer`, `focus.halo`, `selection.container`/`selection.onContainer`/`selection.indicator`, `gridCellEditing*` y `gridCellError*`; auditoría de contraste ampliada a 55 pares (ADR 0006).
- **Escalas:** radios sm 6 / md 10 / lg 14 / xl 16 / full 999; tipografía display 32 / title 24 / subtitle 18 / body 14 / label 12 / caption 11; movimiento fast 120 / normal 180 / slow 260 / emphasized 360 ms.
- **Componentes y DataGrid:** contenedores con borde `hairline` y superficie `raised`; campos y botones secundarios/outline con borde `control`; deshabilitados en borde `hairline`; foco con halo; DataGrid con fila 42 / cabecera 44, radio `lg`, borde `hairline` y selección como tinte `selection.container` + texto `selection.onContainer` + indicador de 3 px `selection.indicator`; paginación y tarjetas actualizadas.
- **Hosts:** Blazor Server/WASM/Hybrid, Razor SSR, WPF (`Controls.xaml`), WinForms (pintura owner-drawn) y .NET MAUI consumen los tokens nuevos; galerías actualizadas a superficies oscuras primero con selector de tema y demos de selección/edición de DataGrid.

## Progreso M1 — Ola web (Slices 1–6 completados)

- [x] **Button** — `Basalto.Core.Controls` enums + `Basalto.Blazor.Components.Button` (variantes, tamaños, icono, loading, disabled, type, click, merge class) + CSS + tests bUnit (12) + galerías Blazor/Razor + snapshot actualizado.
- [x] **IconButton** — `Basalto.Blazor.Components.IconButton` (icono obligatorio, `Label`/`aria-label` obligatorio, variantes, tamaños, loading, disabled) + CSS + tests bUnit (6) + galerías Blazor/Razor.
- [x] **ToggleButton** — `Basalto.Blazor.Components.ToggleButton` (`Value`/`ValueChanged` two-way, `aria-pressed`, variantes, tamaños, icono, loading, disabled) + CSS + tests bUnit (5) + galerías Blazor/Razor.
- [x] **TextBox** — `Basalto.Blazor.Components.TextBox` (7 tipos, etiqueta/ayuda/error, `aria-describedby`/`aria-invalid`, tamaños, requisitos nativos) + CSS + tests bUnit (18) + galerías Blazor/Razor + `docs/controls/textbox.md`.
- [x] **CheckBox** — `Basalto.Blazor.Components.CheckBox` (marcado, indeterminado `mixed`, tamaños, disabled) + CSS + tests bUnit (9) + galerías Blazor/Razor + `docs/controls/checkbox.md`.
- [x] **RadioButton** — `Basalto.Blazor.Components.RadioButton` (`Name` obligatorio, selección, tamaños, disabled) + CSS + tests bUnit (9) + galerías Blazor/Razor + `docs/controls/radiobutton.md`.
- [x] **ToggleSwitch** — `Basalto.Blazor.Components.ToggleSwitch` (`role="switch"`, `aria-checked`, tamaños, disabled) + CSS + tests bUnit (8) + galerías Blazor/Razor + `docs/controls/toggleswitch.md`.
- [x] **Card** — `Basalto.Blazor.Components.Card` (título, cuerpo, pie, elevación plana, atributos extra) + CSS + tests bUnit (5) + galerías Blazor/Razor + `docs/controls/card.md`.
- [x] **Badge** — `Basalto.Blazor.Components.Badge` (6 tonos semánticos, 3 tamaños, atributos extra) + CSS + tests bUnit (12) + galerías Blazor/Razor + `docs/controls/badge.md`.
- [x] **ProgressBar** — `Basalto.Blazor.Components.ProgressBar` (determinado/indeterminado, rango, `aria-valuetext`, tamaños, validación) + CSS + tests bUnit (13) + galerías Blazor/Razor + `docs/controls/progressbar.md`.
- [x] **ProgressRing** — `Basalto.Blazor.Components.ProgressRing` (SVG en línea, determinado/indeterminado, rango, `aria-valuetext`, tamaños, validación) + CSS + tests bUnit (12) + galerías Blazor/Razor + `docs/controls/progressring.md`.
- [x] **InfoBar** — `Basalto.Blazor.Components.InfoBar` (4 severidades, título, acción, cierre, región viva) + CSS + tests bUnit (11) + galerías Blazor/Razor + `docs/controls/infobar.md`.
- [x] **ComboBox** — `Basalto.Blazor.Components.ComboBox` (sobre `<select>` nativo; opciones validadas, placeholder, etiqueta/ayuda/error, tamaños, `Required`/`Disabled`, binding bidireccional) + CSS + tests bUnit (20) + galerías Blazor/Razor + `docs/controls/combobox.md`; popup ARIA personalizado y lista virtualizada pospuestos a 1.1/1.3+.
- [x] **DataGrid y BasaltoPagination** — `DataGrid<TItem>` de solo lectura con binding en memoria y remoto (`GridDataEngine`), paginación cliente/remota, ordenación simple/multicolumna con `resetPage` configurable, selección de fila/celda, teclado, copia TSV, virtualización fija/variable y estados Loading/Empty/Error/retry, más `BasaltoPagination` pública + CSS/tokens + tests bUnit/core + galerías Blazor/Razor (SSR con `GridQueryString`) + `docs/controls/datagrid.md`.
- [x] **Chart, DonutChart, Sparkline** - Gráficos cartesianos (líneas, áreas, columnas, barras), anillo y mini-gráfico con modelos inmutables, layout automático, ejes lineales/log/temporales/categóricos, apilado, leyenda, accesibilidad (title/desc/tabla), CSS/tokens + tests core + galerías Blazor/Razor (SVG estático) + `docs/controls/{chart,donut-chart,sparkline}.md`.

## Progreso M5 - Servicios de negocio

- [x] **DataGrid editable** - Preview Core + Blazor + WPF + WinForms + MAUI: contratos `CellEditState`/`DataGridCellEditContext`/eventos y `GridEditMode`; `GridColumn<TItem>` con `Editable`, `EditorKind` (`Text`/`Number`/`Date`/`CheckBox`/`Multiline`), selector/setter/parser/formatter/validador; `DataGrid<TItem>` con `EditMode`, `AutoCommitOnFocusLost`, `CellEditRequested`/`CellEditEnding`/`CellEditEnded` (Blazor) y `CellEditRequested`/`CellEditCommitting`/`CellEditEnded` (WPF, WinForms, MAUI), `EditingCells`, `BeginEditAsync`/`CommitEditAsync`/`CancelEditAsync` en Blazor y WPF, `BeginEdit`/`CommitEdit`/`CancelEdit` en WinForms y MAUI, validación inline (`aria-invalid`, `role="alert"`) y descarte al paginar/ordenar/refrescar; render visual del editor en los cuatro hosts; tokens semánticos auditados (48 pares) y CSS `grid.edit.*`; 13 tests bUnit de edición; galería editable y `docs/controls/datagrid.md`. Razor SSR no aplica (estático).
- [x] **DataGrid filtrado** - Core: `FilterOperator`, `FilterDescriptor`, `IGridDataFilter<TItem>`, filtrado en memoria en `CollectionDataProvider`/`EditableCollectionDataProvider`, `GridDataEngine.SetFilterAsync`/`ClearFilterAsync`/`ToggleFilterAsync`, serialización `filter`/`fop`/`fval` en `GridQueryString` para Razor SSR; hosts: `FilterDescriptors` y render visual en Blazor, WPF, WinForms y MAUI con `SetFilter`/`ClearFilter`/`FilterDescriptorsChanged`; 15 tests Core + 4 tests bUnit de filtrado; documentado en `docs/controls/datagrid.md`.

## Progreso M2 - WPF (17 controles + galería completados)

- [x] **Button, IconButton, ToggleButton** - `Basalto.Wpf.Controls` con variantes, tamaños, icono (`Geometry`), loading, disabled + `ControlTemplate` con tokens Basalto + galería WPF.
- [x] **TextBox** - etiqueta, placeholder, ayuda, error, tamaños, requerido, solo lectura + galería WPF.
- [x] **CheckBox, RadioButton, ToggleSwitch** - estados (marcado/indeterminado, grupo exclusivo, on/off), tamaños, disabled + galería WPF.
- [x] **ComboBox** - sobre `System.Windows.Controls.ComboBox`, etiqueta/ayuda/error/placeholder, tamaños, requerido + galería WPF.
- [x] **Card, Badge** - contenedor con título/cuerpo/pie/elevación; badge con 6 tonos semánticos y 3 tamaños + galería WPF.
- [x] **ProgressBar, ProgressRing** - determinado/indeterminado, tamaños + galería WPF.
- [x] **InfoBar** - 4 severidades, título/mensaje, descartable, evento `Dismissed` + galería WPF.
- [x] **DataGrid** - solo lectura, paginación (`PageSize`/`CurrentPage`/`TotalCount`), ordenación, selección, edición en celda (preview) y filtrado por columna/global con `ICollectionView` + galería WPF con datos de ejemplo.
- [x] **Chart, DonutChart, Sparkline** - gráficos cartesianos, anillo y mini-gráfico con `ControlTemplate` + galería WPF con datos de ejemplo.
- [x] **Galería WPF** - `Basalto.Gallery.Wpf` con demos interactivos para los 17 controles, selector de tema (Claro/Oscuro/Alto contraste) y catálogo compartido.

## Progreso M3 - Windows Forms (17 controles + galería completados)

- [x] **`Basalto.WinForms`** - proyecto con `UseWindowsForms`, referencia a `Basalto.Core` y `BasaltoTheme` estático (temas Light/Dark/HighContrast con conversión `BasaltoColor` → `System.Drawing.Color`).
- [x] **Button, IconButton, ToggleButton** - variantes (Primary/Secondary/Outline/Ghost/Danger), tamaños (Sm/Md/Lg), painting personalizado con `GraphicsPath` redondeado, estados hover/pressed/disabled/loading.
- [x] **TextBox** - etiqueta, ayuda, error, tamaños, painting personalizado con borde redondeado.
- [x] **CheckBox, RadioButton, ToggleSwitch** - estados (marcado/indeterminado, grupo, on/off), tamaños, painting personalizado.
- [x] **ComboBox** - sobre `System.Windows.Forms.ComboBox` con `OwnerDrawFixed`, etiqueta/ayuda/error, tamaños, chevron personalizado.
- [x] **Card, Badge** - contenedor con título/elevación; badge con 6 tonos semánticos y 3 tamaños.
- [x] **ProgressBar, ProgressRing** - determinado/indeterminado con animación por `Timer`, tamaños.
- [x] **InfoBar** - 4 severidades, título/mensaje, descartable, evento `Dismissed`.
- [x] **DataGrid** - sobre `DataGridView` de solo lectura, paginación (`PageSize`/`CurrentPage`/`TotalCount`), estilos Basalto, edición en celda (preview) y filtrado por columna/global con `SetFilter`/`ClearFilter`.
- [x] **Chart, DonutChart, Sparkline** - gráficos cartesianos (línea/área/columna/barra con ejes y grid), anillo con leyenda, mini-gráfico; painting GDI+ con tokens Basalto.
- [x] **Galería WinForms** - `Basalto.Gallery.WinForms` con demos interactivos para los 17 controles, selector de tema y catálogo compartido.

## Progreso M4 - .NET MAUI (Preview: 17 controles + galería)

- [x] **`Basalto.Maui`** - proyecto empaquetable multi-TFM (`net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0`) con `BasaltoTheme`, `ThemeColors`, `ThemeHelper` y `Basalto.Core` como única dependencia administrada.
- [x] **Temas generados para MAUI** - `MauiXamlGenerator` en `Basalto.ThemeCompiler` emite `Resources/Styles/Generated/{Light,Dark,HighContrast}.xaml` con paletas `BasaltoColor*` y tokens numéricos compartidos (`BasaltoRadius*`, `BasaltoButtonHeight*`, `BasaltoGridRowHeight`, `BasaltoChartStrokeWidth`, etc.) y code-behind `partial` con `InitializeComponent()`; cubierto por `--verify` y `MauiAssetsTests`.
- [x] **Render de gráficos** - `MauiSceneRenderer` sobre `Microsoft.Maui.Graphics` (`ICanvas`) dibuja las escenas de `Basalto.Core` con los tokens activos.
- [x] **Button, IconButton, ToggleButton, TextBox, CheckBox, RadioButton, ToggleSwitch, ComboBox** - controles de formulario con `BindableProperty`, variantes, tamaños, iconos (`ImageSource`), estados de error/ayuda/requerido/solo lectura, loading y selección two-way.
- [x] **Card, Badge, ProgressBar, ProgressRing, InfoBar** - presentación y retroalimentación con tokens; anillo dibujado en canvas y animación indeterminada por `IDispatcherTimer`.
- [x] **DataGrid** - modo `ItemsSource` y modo `SetDataProvider<TItem>(IGridDataProvider<TItem>)` respaldado por `GridDataEngine<TItem>` (cancelación, respuestas obsoletas descartadas, estados Loading/Empty/Error con reintento y `RefreshAsync`/`RetryAsync`), paginación cliente/remota con `BasaltoPagination` en el pie, columnas explícitas (`DataGridColumn`/`Columns`) o inferidas por reflexión, observación de `INotifyCollectionChanged` en `ItemsSource`, ordenación por clic de encabezado (asc → desc → sin orden), selección de fila o celda (`SelectionMode`, `SelectionUnit`, `SelectionChanged`, `SelectedIndices`/`SelectedItems`/`SelectedCells`), copia TSV (`BuildTsv`, `CopySelectionAsync`, botón `CopyText`), virtualización opcional (`Virtualize`, `RowHeight`, `RowHeightSelector`, `MaxVisibleRows`, `Overscan` con `VirtualWindow`/`HeightIndex`), edición en celda (preview) con editores nativos en la celda, filtrado por columna/global (`FilterDescriptors`/`SetFilter`/`ClearFilter` antes de paginar) y textos localizables (`LoadingText`/`EmptyText`/`ErrorText`/`RetryText`/`CopiedText`). Limitaciones documentadas: sin teclado de rejilla, sin reciclaje de celdas y sin medidas de altura automáticas.
- [x] **BasaltoPagination** - componente público independiente con primera/anterior/siguiente/última, páginas visibles con elipsis, selector de tamaño de página (`PageSizeOptions`), resumen \"Mostrando X–Y de Z\", `HasNextPage` para total desconocido y eventos `PageChanged`/`PageSizeChanged`.
- [x] **Chart, DonutChart, Sparkline** - `GraphicsView` + `IDrawable` con `ChartLayout`/`DonutChartLayout`/`SparklineLayout`, leyendas, título y resumen de accesibilidad de `Basalto.Core` como descripción semántica.
- [x] **Galería MAUI** - `samples/Basalto.Gallery.Maui` con navegación por los 17 controles, demos en C#, selector de tema y catálogo compartido; andamiaje de plataformas Android/iOS/MacCatalyst/Windows e iconos/splash SVG originales.
- [x] **CI y documentación** - carga de trabajo `maui` en el job de Windows, `docs/maui.md` con uso y limitaciones honestas de accesibilidad/rendimiento, `docs/controls/parity.md`, `docs/gallery.md`, `CHANGELOG.md` y `ROADMAP.md` actualizados.
- [ ] **Pendiente de endurecimiento M4** - pruebas de host/dispositivo y lector de pantalla (TalkBack/VoiceOver/Narrator), auditoría de alto contraste y movimiento reducido en dispositivo, y las brechas restantes del DataGrid MAUI: navegación por teclado de rejilla, reciclaje de celdas y medidas de altura automáticas (la virtualización de altura fija y variable ya está implementada).

## Criterios de salida de 1.0.0

Los criterios completos están en `docs/PROPUESTA-TECNICA.md` §12.4: licencia y gobernanza resueltas, API pública estable con ApiCompat, cobertura de núcleo ≥ 90 %, 0 warnings, 17 controles "terminados" en la ola web + WPF, accesibilidad auditada (axe-core + checklist manual), presupuestos de rendimiento medidos y archivados, paquetes validados y documentación completa.
