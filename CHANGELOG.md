# Changelog

Todos los cambios relevantes de Basalto se documentan en este archivo.

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto usa versionado SemVer adaptado al ciclo de previews descrito en `docs/PROPUESTA-TECNICA.md`.

## [Unreleased]

### Added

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
  - Render, texto e iconos: `CssTokenVariables` (rutas de token a propiedades CSS `--bsl-*`), `IBasaltoCanvas`/`SceneRenderer`/`RecordingCanvas` (contrato de pintado nativo, despacho ordenado de nodos y grabadora para pruebas), `SvgSceneRenderer` (SVG determinista con referencias `var(--bsl-*)`, `title`/`desc`, ARIA por prefijo e identificadores, títulos por nodo escapados y formato invariante), `ITextMeasurer`/`TextLayout` (medición, truncado con elipsis y ajuste de línea con rotura de palabras y protección de pares surrogados) e `IconData`/`IconCatalog` (iconos vectoriales propios 24×24 con render SVG decorativo o etiquetado y `currentColor`).
- `tools/Basalto.ThemeCompiler`: compila `themes/*.json` a C#, CSS y XAML de WPF, con auditoría de contraste bloqueante y modo `--verify`.
- Temas: `themes/primitives.json`, `themes/semantic.{light,dark,highcontrast}.json`, `themes/components.json`, `themes/audit.json`.
- Assets generados:
  - `src/Basalto.Core/Theming/Generated/BasaltoThemes.g.cs` y `DesignTokens.g.cs`.
  - `src/Basalto.Blazor/wwwroot/basalto.css` y `basalto.manifest.json` (copia idéntica en `Basalto.Razor`).
  - `src/Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml`.
- `Basalto.Blazor` (RCL): `basalto.css`, manifiesto, módulo `basalto.js` mínimo y componente `ThemeProvider`.
- `Basalto.Razor` (RCL): assets web compartidos.
- `Basalto.Wpf`: diccionarios de recursos generados, `Themes/Generic.xaml` y `ThemeInfo`.
- `tests/Basalto.Core.Tests`: 799 pruebas xUnit (color, contraste, catálogo de temas, tokens y capas de estado, paginación/ordenación/query string, motor de datos con concurrencia y cancelación, índice de alturas y ventana virtual, máquina de estados de interacción/foco, validación, selección/navegación por teclado y formato TSV, comando asíncrono con cancelación/reentrancia, easing, animación temporizada, resortes, transiciones, modelo de gráfico, escalas lineal/tiempo/log/categoría, generador de ticks numéricos y de tiempo, LTTB, apilado de series, layout de gráficos, primitivas de escena, constructor de escena, hit-testing, resumen de accesibilidad, navegación por teclado de gráficos, variables CSS de tokens, render SVG de escenas, despacho a canvas y grabadora, medición/truncado/ajuste de texto e iconos).
- Gobernanza: `CONTRIBUTING.md` (DCO 1.1), `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1), `SECURITY.md`, `GOVERNANCE.md`, `ROADMAP.md`, ADR 0001–0004, plantilla RFC y archivos de `.github/`.
- CI: workflow `ci.yml` (build con warnings como errores, tests, verificación de temas generados).

## [0.1.0-preview.1] - No publicado

Primera preview planificada de fundaciones (M0). Se publicará cuando se cumplan los criterios de la sección 12.4 de la propuesta técnica.
