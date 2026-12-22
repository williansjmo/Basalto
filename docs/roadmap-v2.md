# Roadmap v2 — Controles avanzados y servicios de negocio

Este documento planifica **Basalto 1.3+ / 2.0** (fuera del alcance de v1, según `docs/PROPUESTA-TECNICA.md` §7.3 y §7.4). Todos los cambios de API pública requieren RFC aprobado y periodo mínimo de 7 días de comentarios antes de implementar (ver `CONTRIBUTING.md`).

## Objetivo

Llevar Basalto de un kit de controles de **solo lectura y presentación** (v1) a un kit de **captura y mantenimiento de datos** (v2), manteniendo las siete tecnologías (Blazor Server/WASM/Hybrid, Razor SSR, WPF, WinForms, .NET MAUI) sobre `Basalto.Core`.

## Controles avanzados planificados (v2)

| # | Control | Descripción | Tecnologías | Estado | RFC |
|---|---------|-------------|-------------|--------|-----|
| 1 | **DataGrid editable** | Edición in-place de celdas, commit/cancel, validación por celda, `GridEditMode.Cell` | Blazor (preview); Razor SSR, WPF, WinForms y MAUI pendientes | En progreso (borrador RFC 0001) | RFC 0001 (borrador) |
| 2 | **DataGrid filtrado** | Filtro por columna, operadores (`=`, `!=`, `>`, `<`, `contains`, `startsWith`), barra de filtro global | Web, WPF, WinForms, MAUI | Planificado | RFC 0002 (borrador) |
| 3 | **DataGrid agrupación** | Agrupación por columna, filas de grupo colapsables, agregados por grupo | Web, WPF, WinForms | Planificado | RFC 0003 (borrador) |
| 4 | **DataGrid agregados/pies** | Sumas, promedios, conteos en pies de columna y de grid | Todas | Planificado | Pendiente |
| 5 | **DataGrid exportación** | CSV, TSV, XLSX, PDF de la vista actual y de todos los datos | Web, WPF, WinForms, MAUI | Planificado | RFC 0004 (borrador) |
| 6 | **DataGrid detalle maestro** | Filas expandibles con detalle relacionado por clave foránea | Web, WPF, WinForms, MAUI | Planificado | Pendiente |
| 7 | **DataGrid columnas avanzadas** | Congeladas, reordenables, ocultables, ancho ajustable por el usuario | Web, WPF, WinForms, MAUI | Planificado | Pendiente |
| 8 | **DataGrid árbol** | Datos jerárquicos con nodos expandibles/colapsables | Web, WPF, WinForms | Planificado | Pendiente |
| 9 | **Tabs** | Pestañas con contenido switchable, teclado, accesibilidad | Todas | Planificado | RFC 0005 (borrador) |
| 10 | **TreeView** | Árbol de navegación con selección, expansión, carga bajo demanda | Todas | Planificado | RFC 0006 (borrador) |
| 11 | **DatePicker** | Selector de fecha con calendario, rango, teclado | Todas | Planificado | RFC 0007 (borrador) |
| 12 | **TimePicker** | Selector de hora con intervalos | Todas | Planificado | Pendiente |
| 13 | **ColorPicker** | Selector de color con paleta y valor hex/RGB | Todas | Planificado | Pendiente |
| 14 | **Slider** | Control de rango con teclado y accesibilidad | Todas | Planificado | Pendiente |
| 15 | **Rating** | Estrellas con valor numérico y media | Todas | Planificado | Pendiente |
| 16 | **FileInput / Upload** | Selección y subida de archivos con progreso | Web, WPF, WinForms, MAUI | Planificado | Pendiente |
| 17 | **Dialog** | Modal con encabezado, cuerpo, pie, acciones | Todas | Planificado | Pendiente |
| 18 | **Notification / Toast** | Notificaciones temporales con severidad | Web, WPF, WinForms, MAUI | Planificado | Pendiente |
| 19 | **Tooltip** | Tooltip contextual con contenido HTML/texto | Web, WPF, WinForms, MAUI | Planificado | Pendiente |
| 20 | **Skeleton** | Placeholder de carga para listas y dashboards | Web | Planificado | Pendiente |
| 21 | **Charts avanzados** | Apilados, 100% apilados, combinados, radar, caja, OHLC, waterfall | Todas | Planificado | Pendiente |
| 22 | **Heatmap / Treemap** | Visualización de densidad y jerarquía | Web, WPF, WinForms | Planificado | Pendiente |
| 23 | **QRCode / Barcode** | Generación de códigos de barras y QR | Todas | Planificado | Pendiente |
| 24 | **SignaturePad** | Captura de firma con toque/ratón | MAUI, WPF, WinForms | Planificado | Pendiente |
| 25 | **HtmlEditor** | Editor de contenido enriquecido (básico) | Web | Planificado | Pendiente |

## Servicios de datos avanzados (Basalto.Core)

| Servicio | Descripción | RFC |
|----------|-------------|-----|
| `IGridDataFilter<T>` | Filtrado de columnas y global con operadores | RFC 0002 (borrador) |
| `IGridDataGroup<T>` | Agrupación por clave con agregados | RFC 0003 (borrador) |
| `IGridDataAggregate<T>` | Sum, avg, count, min, max por columna y grupo | Pendiente |
| `IGridDataExport` | Exportación a CSV, TSV, XLSX, PDF | RFC 0004 (borrador) |
| Contexto y reglas de edición | Edición de celda con commit/cancel, validación y estado (`DataGridCellEditContext<TItem, TValue>`, `CellEditState`, `ValidationEngine`/`ValidationRule<T>`, `ValidationRules`) | RFC 0001 (borrador; preview Core + Blazor) |
| `IGridDataTree<T>` | Datos jerárquicos con expansión/lazy-load | RFC 0006 (borrador) |

## Hitos estimados

| Hito | Contenido | Esfuerzo indicativo |
|------|-----------|---------------------|
| v2.0-alpha | DataGrid editable (celda), filtrado básico, agregados | 14-20 persona-semanas |
| v2.0-beta | Agrupación, exportación CSV/TSV, columnas congeladas/ocultables | 10-14 persona-semanas |
| v2.0-rc | Detalle maestro, árbol, Tabs, TreeView, DatePicker | 12-18 persona-semanas |
| v2.0 | Charts avanzados, Heatmap, Treemap, Dialog, Notification, Tooltip | 10-16 persona-semanas |
| v2.1+ | FileInput, ColorPicker, Slider, Rating, SignaturePad, HtmlEditor | continuo |

## Criterios de calidad (mismos que v1)

- XML docs en todas las APIs públicas (`CS1591` como error)
- `dotnet format whitespace/style --verify-no-changes` exit 0
- `ThemeCompiler --verify` para todos los temas generados
- Cobertura de `Basalto.Core` ≥ 90% línea/rama
- Pruebas de accesibilidad (axe-core + lector de pantalla) en web
- Pruebas de dispositivo (TalkBack/VoiceOver/Narrator) en MAUI
- Contrast audit en CI

## Decisión

Pendiente de RFC aprobado para cada grupo de controles. RFC 0001 (DataGrid editable) está en borrador y requiere 7 días de comentarios antes de poder considerarse aprobado; Core y Blazor cuentan con una implementación preview en el branch del RFC (edición en celda con validación, temas y tests), sin extenderla aún al resto de hosts.
