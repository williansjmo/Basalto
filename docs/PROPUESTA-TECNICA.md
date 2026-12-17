# Basalto — Propuesta técnica de la suite de controles para .NET MAUI, WPF, Windows Forms, Blazor (Server, WebAssembly, Hybrid) y Razor

> Estado: borrador v2 para revisión (sustituye a la versión de 3 plataformas) · Fecha: 17 de diciembre de 2026
> Nombre confirmado por el promotor: **Basalto** · Modelo: **gratuito y abierto** (sin coste, sin claves, sin ediciones de pago) · Licencia: **0BSD confirmada** (permisiva, sin obligaciones prácticas; ver sección 14) · Gobernanza: comunidad abierta con contribuciones externas

---

## 1. Resumen ejecutivo

**Basalto** es una suite de controles visuales de código abierto para siete tecnologías .NET —**WPF, Windows Forms, .NET MAUI, Blazor Server, Blazor WebAssembly, Blazor Hybrid y Razor (Pages/MVC/SSR estático)**— construida sobre un **núcleo compartido sin dependencias de UI** (`Basalto.Core`, `net10.0`). El núcleo concentra estado e interacción, validación, comandos, animación, temas y tokens, motores de datos (binding, paginación y ordenación), layout/virtualización y matemáticas de gráficos. Cada tecnología aporta un adaptador de render, entrada y accesibilidad.

Las siete tecnologías se agrupan en **cinco implementaciones de UI reales**, no siete:

| Tecnología | Paquete | Implementación de UI |
|---|---|---|
| WPF | `Basalto.Wpf` | XAML + plantillas + `AutomationPeer` + canvas sobre `DrawingContext` |
| Windows Forms | `Basalto.WinForms` | Controles propios owner-draw (GDI+) + `AccessibleObject` |
| .NET MAUI | `Basalto.Maui` | `ContentView`/`GraphicsView` + semántica de plataforma |
| Blazor Server | `Basalto.Blazor` (Razor Class Library) | **Una sola** biblioteca de componentes Razor + CSS + módulo JS mínimo, válida para los tres modelos de hospedaje Blazor |
| Blazor WebAssembly | `Basalto.Blazor` | ídem (presupuesto de tamaño y trimming propios) |
| Blazor Hybrid | `Basalto.Blazor` + `Basalto.Blazor.Hybrid` (puente opcional) | ídem + sincronización con el host nativo (tema, área segura, botón atrás) |
| Razor (Pages/MVC/SSR) | `Basalto.Razor` | Tag Helpers/HtmlHelper + mismo CSS; renderizado en servidor, sin circuito y sin JS obligatorio |

**Estrategia de primera versión.** Publicar `1.0.0` con la **ola web completa** (Blazor Server, WebAssembly, Hybrid y Razor) **más WPF** sobre un conjunto cerrado de **17 controles**, entre ellos el estandarte **`DataGrid`** (con binding, paginación y ordenación como servicios de datos de primera clase, solo lectura) y **`Chart`/`DonutChart`/`Sparkline`**. **WinForms entra en `1.1`** y **.NET MAUI en `1.2`**, con el mismo conjunto de controles y el mismo núcleo. Se elige este orden porque una sola biblioteca de componentes web cubre cuatro de las siete tecnologías y es la más fácil de probar y de contribuir; MAUI, la más costosa y frágil, llega cuando el núcleo y los patrones ya están maduros.

**Lo que Basalto no promete:** igualar en amplitud o profundidad funcional a Syncfusion, DevExpress, Telerik o Xceed, ni a suites web consolidadas como Radzen, MudBlazor o Fluent UI for Blazor. Compite en ser **abierto, consistente entre tecnologías, ligero, accesible, bien documentado y fácil de contribuir**.

---

## 2. Nombre: Basalto (confirmado)

- **Claridad y memorabilidad:** 7 letras, sin tildes ni caracteres especiales, idéntica en español, portugués, italiano e inglés. Evoca roca volcánica oscura: solidez, base firme, identidad visual inmediata (tema oscuro "basalto" con acentos cálidos).
- **Neutralidad:** no contiene "MAUI", "WPF", "XAML", "Blazor" ni "Control"; sirve si el conjunto de tecnologías crece o cambia.
- **Disponibilidad verificada (17-dic-2026, APIs de NuGet, GitHub y npm):**

| Comprobación | Resultado |
|---|---|
| NuGet IDs exactos `basalto`, `basalto.core`, `basalto.blazor`, `basalto.blazor.hybrid`, `basalto.razor`, `basalto.wpf`, `basalto.winforms`, `basalto.maui`, `basalto.templates` | **Todos libres** (HTTP 404 en el *flat container*) |
| NuGet búsqueda "basalto" | 0 paquetes |
| GitHub usuario/org `basalto` | Usuario personal ocupado |
| GitHub `basalto-ui` como usuario y como organización | **Libre** (→ `github.com/basalto-ui/basalto`); la última comprobación devolvió HTTP 403 por límite de tasa de la API, debe repetirse |
| GitHub repos "basalto ui" / "basalto" en nombres | 0 resultados relevantes / 67 repos menores ajenos al sector |
| npm `basalto` | Libre (relevante para el prefijo CSS/JS `basalto` y `@basalto/*` si algún día se publican assets) |
| Conflictos de marca evidentes | Ninguno en software de interfaz en lo comprobado |

> **La disponibilidad debe re-verificarse** inmediatamente antes de crear la organización, el dominio y la organización de NuGet, y completarse con una **búsqueda formal de marcas** (clases de Niza 9 y 42) y de dominios, que no pudo hacerse en este entorno (búsqueda web bloqueada con HTTP 403).
> **Alternativas reserva:** `Caliza`, `Estela` y `Tesselo` (las tres con `*-ui` libre; `Tesselo` tiene una organización homónima ya existente y se reserva solo como último recurso).

**Convenciones:** paquetes `Basalto.*`; namespaces `Basalto.Core`, `Basalto.Wpf`, `Basalto.WinForms`, `Basalto.Maui`, `Basalto.Blazor`, `Basalto.Blazor.Hybrid`, `Basalto.Razor`; prefijo CSS `bsl-` y variables `--bsl-*`; diagnóstico de analizadores `BSL`; etiqueta de tema HTML `data-bsl-theme`.

---

## 3. Objetivos, no-objetivos y principios

**Objetivos**
1. Suite visual publicable y fiable en las siete tecnologías, con API estable, SemVer y compatibilidad verificada.
2. Un solo lenguaje de diseño y una sola fuente de tokens para todas las tecnologías, incluido CSS.
3. `DataGrid` con **servicios de datos básicos**: binding (cliente y remoto), paginación y ordenación. Sin edición, filtrado ni exportación en v1.
4. Accesibilidad y rendimiento como criterios de aceptación medibles, con las particularidades de cada modelo de render (incluida la latencia de Blazor Server y el tamaño de WebAssembly).
5. Repositorio, CI/CD, documentación y gobernanza que permitan **contribuciones externas de calidad** sin que la revisión recaiga en una sola persona.

**No-objetivos de v1**
- Edición en celda/grid, filtrado, agrupación, agregados, exportación (CSV/XLSX/PDF), detalle maestro, árbol, columnas congeladas/reordenables → **v2+**.
- Controles empresariales (Ribbon, Docking, Spreadsheet, Scheduler/Gantt, editor enriquecido, diagramas, mapas, códigos de barras) → fuera del horizonte cercano, no prometidos.
- Paridad funcional 1:1 con suites comerciales o web consolidadas; certificaciones formales de accesibilidad; soporte con SLA.
- .NET Framework y .NET 8/9 (fuera de soporte a la fecha objetivo). Línea base: **.NET 10 LTS** (hasta noviembre de 2028).

**Principios**
1. **El núcleo no conoce ninguna UI**: `Basalto.Core` solo referencia el BCL.
2. **Lógica primero, pintura después**: toda decisión (qué filas son visibles, qué página sigue, qué tick corresponde, qué estado sigue a un clic) se calcula y se prueba en el núcleo sin UI.
3. **HTML semántico primero en web**: la referencia de comportamiento y accesibilidad es la implementación web; las nativas replican su semántica.
4. **Cero dependencias de terceros en runtime** más allá de la plataforma (sin SkiaSharp obligatorio, sin frameworks JS, sin npm en runtime, sin CommunityToolkit.Mvvm dentro de las librerías).
5. **AOT y trimming desde el diseño**: sin reflexión en rutas críticas; bindings compilados en ejemplos; selectores explícitos para ordenación; anotaciones de trimming/AOT en librerías web y MAUI.
6. **Lo que no se prueba en CI no existe**: cada control tiene pruebas de núcleo, de render, de plataforma, de accesibilidad, documentación y página de galería.

---

## 4. Las siete tecnologías y sus modelos de render

### 4.1 Mapa tecnología → paquete → modelo

| Tecnología | Modelo de render | Paquete(s) | Notas que condicionan el diseño |
|---|---|---|---|
| **WPF** | Retenido, XAML, DirectX; `ControlTemplate`, VSM, `DynamicResource` | `Basalto.Wpf` | La implementación XAML de referencia; `AutomationPeer` propios; `net10.0-windows` |
| **Windows Forms** | GDI+ inmediato; sin theming nativo | `Basalto.WinForms` | Todo el cromo es pintado propio; `AccessibleObject`; DPI PerMonitorV2 manual; `Application.SetColorMode` (parcial) para nativos |
| **.NET MAUI** | Handlers sobre vistas nativas; `GraphicsView` sobre `Microsoft.Maui.Graphics` | `Basalto.Maui` | Mayor riesgo (fragmentación, accesibilidad de canvas, teclado parcial); llega en 1.2 |
| **Blazor Server** | Árbol de componentes en servidor → diff DOM por SignalR; cada evento es un viaje de ida y vuelta | `Basalto.Blazor` | Latencia por evento; prohibido el roundtrip por píxel o por tecla en rutas calientes; prerenderizado sin JS |
| **Blazor WebAssembly** | .NET en el navegador (Mono/WASM) + DOM; interop JS en proceso | `Basalto.Blazor` | Presupuesto de descarga inicial, trimming/AOT, evitar reflexión; interactividad sin red |
| **Blazor Hybrid** | Componentes Blazor en un WebView (WebView2/WKWebView/Android WebView) dentro de MAUI, WPF o WinForms; .NET nativo en proceso | `Basalto.Blazor` + `Basalto.Blazor.Hybrid` | Sin latencia de red ni de WASM; acceso directo a datos nativos; sincronizar tema/área segura/botón atrás con el host; motores de WebView distintos |
| **Razor (Pages/MVC/SSR)** | HTML renderizado en servidor; sin circuito; navegación mejorada y formularios GET/POST | `Basalto.Razor` | **Sin JavaScript obligatorio**: estados hover/focus/pressed/disabled en CSS; paginación y ordenación por enlaces GET; el fallback de controles interactivos es HTML nativo |

> **Por qué Blazor Server, WebAssembly y Hybrid comparten paquete:** son modos de hospedaje del mismo modelo de componentes; separarlos duplicaría código y assets sin beneficio. Las diferencias de hospedaje se resuelven con opciones (`BasaltoBlazorOptions.HostingModel`), guías de rendimiento y el puente opcional `Basalto.Blazor.Hybrid`.
> **Por qué Razor va en paquete aparte:** los Tag Helpers necesitan el framework de servidor de ASP.NET Core, que no debe arrastrarse a una app WebAssembly cliente. Ambos paquetes comparten el CSS generado, el módulo JS opcional y las convenciones de marcado; las pruebas comparan el HTML de componentes Blazor y de Tag Helpers para garantizar paridad.

### 4.2 Cómo se traslada la separación de lógica a cada modelo de render

```
                       ┌─────────────────────────────────────────────┐
                       │              Basalto.Core                   │
                       │  estado · validación · comandos · temas     │
                       │  datos (binding/paginación/orden) · grid    │
                       │  gráficos (modelo → escena) · animación     │
                       └──────┬───────────┬───────────┬──────────────┘
              ┌───────────────┤           │           ├────────────────────┐
              ▼               ▼           ▼           ▼                    ▼
      XAML / plantillas   GDI+ owner-draw  GraphicsView        Componentes Razor + CSS
      (WPF)               (WinForms)       (MAUI)               (Blazor Server/WASM/Hybrid)
              │               │           │         ┌──────────────────────────────────┐
              ▼               ▼           ▼         ▼                                  ▼
      WpfCanvas          GdiPlusCanvas  MauiCanvas  DOM + CSS + JS mínimo       HTML estático + CSS
      (DrawingContext)   (Graphics)     (ICanvas)   (Blazor, interactivo)       (Tag Helpers Razor, sin JS)
                                                                  │
                                                       Escena → SVG (Chart/Sparkline/Donut)
                                                       sirve a TODAS las variantes web
```

- **XAML (WPF):** propiedades enlazables (`DependencyProperty`) → estado del núcleo; plantillas y VSM pintan; `AutomationPeer` expone accesibilidad; gráficos y grid pintan la escena con `WpfCanvas`.
- **WinForms:** controles propios que alimentan el mismo estado y pintan con `GdiPlusCanvas`; `BasaltoThemeManager` notifica cambios de tema; `AccessibleObject` expone accesibilidad.
- **MAUI:** componentes de vistas y handlers mínimos; `GraphicsView`/`MauiCanvas` para gráficos y grid; `SemanticProperties` para accesibilidad.
- **Blazor (Server/WASM/Hybrid):** componentes Razor traducen el estado del núcleo a atributos HTML/ARIA y clases CSS; los eventos DOM se convierten en intenciones del núcleo (`EventCallback`, `@bind-Value`, `@bind-PageIndex`, etc.). El único JavaScript es un **módulo ES propio y pequeño** (sin frameworks) que cubre lo que el DOM no puede hacer solo: observación de tamaño y visibilidad, métricas de scroll, posicionamiento de popups como mejora progresiva, gestión de foco y portapapeles. Los gráficos no usan canvas en v1: la escena compartida se serializa a **SVG** (`SvgSceneRenderer`), coloreado con variables CSS, accesible (`<title>`, `<desc>`, tabla de datos alternativa) y funcional también sin JavaScript.
- **Razor (Pages/MVC/SSR estático):** Tag Helpers (`<basalto-button>`, `<basalto-grid>`, `<basalto-pagination>`, etc.) y `@Html.Basalto()` emiten el mismo marcado y clases que los componentes Blazor, renderizados en servidor. Sin circuito: hover/focus/pressed/disabled son pseudo-clases CSS; CheckBox/Radio/ToggleSwitch son `<input>` nativos estilizados; ComboBox degrada a `<select>` nativo estilizado; DataGrid pagina y ordena con enlaces GET (`?page=2&pageSize=25&sort=name&dir=asc`) generados por el helper `GridQueryString` del núcleo; InfoBar puede cerrarse con enlace/POST; Charts son SVG estático con `<title>` por punto (sin tooltip flotante). La mejora progresiva con JS es opcional.
- **Blazor Hybrid:** además de lo anterior, el componente accede a servicios .NET nativos del host; `Basalto.Blazor.Hybrid` expone contratos de puente (`IHybridHost`: tema del host, área segura, botón atrás, preferencia de movimiento reducido) con implementación por defecto basada en interop JS y fragmentos de integración documentados para MAUI, WPF y WinForms.

---

## 5. Arquitectura general

### 5.1 Capas y proyectos

```
┌──────────────────────────────────────────────────────────────────────────────────────┐
│            Aplicaciones y galerías (MVVM; CommunityToolkit.Mvvm en ejemplos)          │
└───────┬──────────────────────┬────────────────────┬────────────────────┬─────────────┘
        │                      │                    │                    │
 ┌──────▼──────┐        ┌──────▼──────┐      ┌──────▼──────┐      ┌──────▼───────────────┐
 │ Basalto.Wpf │        │Basalto.     │      │ Basalto.Maui│      │ Basalto.Blazor       │
 │             │        │WinForms     │      │             │      │ (RCL: Components+CSS │
 │             │        │             │      │             │      │  +módulo JS mínimo)  │
 └──────┬──────┘        └──────┬──────┘      └──────┬──────┘      └──────┬───────────────┘
        │                      │                    │                    │  ┌───────────────────┐
        │                      │                    │                    ├──┤ Basalto.Blazor.   │
        │                      │                    │                    │  │ Hybrid (opcional) │
        │                      │                    │                    │  └───────────────────┘
        │                      │                    │                    │  ┌───────────────────┐
        │                      │                    │                    └──┤ Basalto.Razor     │
        │                      │                    │                       │ (Tag Helpers, SSR)│
        │                      │                    │                       └───────────────────┘
        └──────────────────────┴─────────┬──────────┴────────────────────────┘
                                         ▼
┌──────────────────────────────────────────────────────────────────────────────────────┐
│                        Basalto.Core  (net10.0 · CERO dependencias)                     │
│                                                                                        │
│ Theming · Interaction · Validation · Commands · Motion · Icons (path data)             │
│ Data: GridDataEngine, IGridDataProvider, PaginationState, SortDescriptor,              │
│       SortComparer, GridQueryString                                                   │
│ Layout & Virtualization: ColumnLayoutEngine, HeightIndex (Fenwick), VirtualWindow      │
│ Selection & Navigation: SelectionModel, GridKeyboardNavigator, ClipboardFormatter      │
│ Charts: escalas, ticks, LTTB, stacking, ChartLayout, ChartSceneBuilder, hit-testing,   │
│         ChartAccessibilitySummary                                                      │
│ Rendering: RenderScene, IBasaltoCanvas (contrato), TextLayout, SvgSceneRenderer       │
└──────────────────────────────────────────────────────────────────────────────────────┘
                                         ▲
        ┌────────────────────────────────┴──────────────────────────────────┐
        │  themes/*.json → Basalto.ThemeCompiler → C# · XAML · CSS · JSON   │
        └───────────────────────────────────────────────────────────────────┘
```

### 5.2 Compartido y no compartido

| Capacidad | Núcleo (`Basalto.Core`) | Web (`Basalto.Blazor` / `Basalto.Razor`) | WPF / WinForms / MAUI |
|---|---|---|---|
| Tokens, temas, variantes, contraste | Sí (datos + matemática de color + `ContrastAudit`) | CSS custom properties + `data-bsl-theme`; temas solo con CSS | Recursos XAML / paletas generadas / `ThemeService` + `IThemeHost` |
| Estados e interacción | `ControlStateMachine`, `FocusOrigin → FocusVisible`, capa de estado | Pseudo-clases CSS + estado del componente | Eventos de puntero/teclado → estado → pintura/plantilla |
| Validación | `ValidationEngine`, reglas, agregación | Componentes + atributos ARIA + `aria-live` | `INotifyDataErrorInfo` (WPF), `ErrorProvider` (WinForms), semántica (MAUI) |
| Datos (binding, paginación, ordenación) | `GridDataEngine`, `IGridDataProvider`, `PaginationState`, `SortDescriptor` | `@bind-*`/callbacks; en SSR, `GridQueryString` y enlaces GET | Propiedades enlazables + `DataProvider`; comandos |
| Virtualización | `VirtualWindow`, `HeightIndex` | Filas virtualizadas con ventana reportada por JS (solo hosts interactivos); en SSR, paginación | Realización/reciclaje de contenedores |
| Gráficos | Modelo, escalas, ticks, layout, escena, accesibilidad | `SvgSceneRenderer` → SVG + CSS vars | `WpfCanvas` / `GdiPlusCanvas` / `MauiCanvas` |
| Animación | `AnimationSpec`, `Easing`, `Spring`, `MotionPreference` | Transiciones/keyframes CSS generados; reduced motion | Reloj por plataforma que consulta el valor en `t` |
| Edición de texto, IME, portapapeles, foco de ventana, lector de pantalla | **No** | `<input>`/`<textarea>`/`<select>` nativos + ARIA | Primitivas nativas de cada plataforma |

### 5.3 Contratos clave del núcleo

- `BasaltoColor` (struct RGBA), `Contrast` (WCAG), `DesignTokens`, `Theme`, `ThemeVariant` (`Light`, `Dark`, `HighContrast`, `System`).
- `IClock`, `IDispatcher`, `ITextMeasurer`, `IThemeHost`, `IAnimationDriver`: abstracciones que las plataformas implementan y las pruebas simulan.
- `ColumnModel`, `ColumnLayoutEngine`, `HeightIndex` (árbol de Fenwick para alturas variables: prefijo y búsqueda offset→fila en O(log n)), `VirtualWindow`, `SelectionModel`, `SelectionIntent`, `SortModel`, `GridKeyboardNavigator`, `ClipboardFormatter`.
- **Datos:** `GridDataRequest` (`PageIndex`, `PageSize`, `SortDescriptors`), `GridDataResult<T>` (`Items`, `TotalCount` opcional), `IGridDataProvider<T>` (`GetPageAsync(request, ct)`), `CollectionDataProvider<T>`, `GridDataEngine<T>` (orquesta estado, cancelación y versionado de peticiones), `PaginationState` (índice, tamaño, total, páginas, páginas visibles con elipsis, rangos "Mostrando X–Y de Z"), `SortDescriptor`, `SortComparer`, `GridQueryString`.
- **Gráficos:** `ChartModel`, `Scale` (Lineal, Tiempo, Categoría/Banda, Log), `TickGenerator` (1/2/5 y tiempos), `LttbDownsampler`, `StackAccumulator`, `ChartLayout`, `ChartSceneBuilder`, `ChartHitTester`, `ChartAccessibilitySummary`.
- **Render:** `RenderScene` (primitivas vectoriales en DIP), `IBasaltoCanvas` (contrato para renderizadores nativos), `SvgSceneRenderer` (renderizador web), `IconData` (path data neutral), `TextLayout`.
- `ValidationEngine`, `ValidationRule<T>`, `AsyncCommandState`, `AnimationSpec`, `Transition`, `SpringSpec`, `MotionPreference`.

### 5.4 Enfoque por familia de control

| Familia | WPF / WinForms / MAUI | Blazor | Razor estático |
|---|---|---|---|
| Botones, toggles, checks, radios, switch | Plantilla/owner-draw + VSM + peers | `<button>`/`<input>` + ARIA + CSS | HTML nativo + CSS |
| TextBox, ComboBox | Envoltorio de la primitiva de edición nativa + cromo propio | `<input>`/`<textarea>` + popup con ARIA combobox; `<select>` nativo como base | `<input>`/`<select>` + CSS; validación en servidor |
| Card, Badge, Progress*, InfoBar | Composición + tokens | Markup + CSS vars | Markup + CSS; cierre por enlace/POST |
| DataGrid | Motor compartido + superficie virtualizada | `<table>` semántica + ventana de filas; SSR: tabla paginada | Tabla HTML paginada/ordenada por GET |
| Chart, Donut, Sparkline | Motor compartido + canvas | Escena → SVG + CSS vars; interacción con JS mínimo en hosts interactivos | Escena → SVG estático con `<title>` y tabla de datos |

---

## 6. Temas y tokens

### 6.1 Tres niveles de tokens

1. **Primitivos:** rampas de color (neutral 0–1000, acento, éxito, aviso, peligro, información), escala tipográfica, espaciado, radios, duraciones.
2. **Semánticos:** `color.surface.base|raised|sunken`, `color.onSurface.primary|secondary|disabled`, `color.border.subtle`, `color.accent.default|hover|pressed`, `color.onAccent`, `color.focus.ring`, `color.danger.container|onContainer`, `color.overlay.scrim`, `color.data.series.1..8`.
3. **De componente:** `button.primary.container`, `button.height.md`, `grid.row.height`, `grid.header.height`, `chart.series.*`, etc., que referencian semánticos y permiten sobrescribir por control.

### 6.2 Categorías y valores

| Categoría | Definición |
|---|---|
| Color | Semánticos por variante (Light, Dark, HighContrast) + paleta de series con ≥ 3:1 sobre superficie y distinción no cromática (patrón de trazo/marcador) |
| Tipografía | Fuentes **del sistema** (no se empaquetan); `display` 28, `title` 20, `subtitle` 16, `body` 14, `label` 12, `caption` 11 DIP; en web en `rem` para respetar el zoom y el tamaño de fuente del usuario |
| Espaciado | Base 4: 0, 2, 4, 8, 12, 16, 24, 32, 48, 64 |
| Radios | 0, 4, 8, 12, 16, 999 (`md` por defecto en botones/inputs, `lg` en tarjetas) |
| Sombras | 5 niveles; WPF `DropShadowEffect`, MAUI `Shadow`, WinForms borde + sombra simulada (o sin sombra en HC), web `box-shadow` con variables; nunca es la única señal de jerarquía |
| Movimiento | `instant` 0, `fast` 100, `normal` 150, `slow` 250, `emphasized` 400 ms; curvas estándar/desaceleración/aceleración/énfasis y muelle |
| Foco | Anillo 2 DIP + offset 2 DIP, ≥ 3:1 frente a superficies adyacentes; visible solo con `FocusVisible` (en web `:focus-visible`) |
| Capas de estado | Hover 8 %, foco 10 %, pressed 12 %, arrastrando 16 %; disabled contenedor 12 % / contenido 38 % |
| Densidad | `Comfortable` v1; `Compact` v1.1 |
| Direccionalidad | LTR/RTL: propiedades lógicas CSS (`padding-inline`, `margin-block`, `inset-inline-start`), `FlowDirection` en XAML, `RightToLeft` en WinForms |
| Puntos de ruptura | Solo para la galería y ejemplos web; los controles son fluidos |

### 6.3 Estados consistentes en todas las tecnologías

Los valores de estado viven en el núcleo y se aplican por composición alfa en nativo. En CSS se generan variables equivalentes (`--bsl-state-hover-opacity: 0.08`, etc.) y se aplican con `color-mix(in oklab, …)` (con valores `rgba` precalculados como respaldo) o superposición de pseudo-elementos.

### 6.4 Compilador de temas: una fuente, cinco destinos

`themes/primitives.json`, `semantic.{light,dark,highcontrast}.json`, `components.json` → `Basalto.ThemeCompiler` (herramienta del repo, verificada en CI con `--verify`) genera:

| Destino | Salida | Consumidor |
|---|---|---|
| C# | `Basalto.Core/Theming/Generated/*.g.cs` | Núcleo, WinForms, MAUI, lógica de gráficos |
| XAML (WPF) | `Basalto.Wpf/Themes/Generated/{Light,Dark,HighContrast}.xaml` | `ResourceDictionary` + `DynamicResource` |
| XAML (MAUI) | `Basalto.Maui/Resources/Styles/Generated/*.xaml` | Sustitución de diccionarios combinados |
| C# (WinForms) | `Basalto.WinForms/Theming/Generated/*.g.cs` | `BasaltoThemeManager` |
| **CSS + JSON** | `Basalto.Blazor/wwwroot/basalto.css` (y copia en `Basalto.Razor`): `:root` + `[data-bsl-theme="dark"|"high-contrast"]`; manifiesto JSON de clases y claves ARIA | Blazor, Razor, Blazor Hybrid |

Ventajas: sin parseo JSON en runtime, errores de token detectados en compilación, `ContrastAudit` que **hace fallar los tests** si algún par texto/fondo no cumple 4.5:1 (texto normal) o 3:1 (texto grande, componentes, gráficos) y coherencia automática entre CSS, XAML y paletas.

### 6.5 Theming en web (Blazor y Razor)

- **Variables CSS:** `--bsl-color-surface-base`, `--bsl-color-accent-default`, `--bsl-space-4`, `--bsl-radius-md`, `--bsl-elevation-2`, `--bsl-motion-normal`, `--bsl-focus-ring-width`, etc. Los componentes consumen solo variables.
- **Cambio de tema sin JavaScript:** `data-bsl-theme="light|dark|high-contrast"` en `<html>` o en cualquier subárbol (permite tema claro y oscuro simultáneos en una página); ausente o `"system"` sigue `prefers-color-scheme`. `color-scheme` acompaña para scrollbars y controles nativos.
- **Alto contraste web:** tema `high-contrast` + `@media (prefers-contrast: more)` + `@media (forced-colors: active)` (modo de colores forzados de Windows: colores del sistema, `Highlight`, bordes con `transparent`/`ButtonText`, iconos con `currentColor`, `forced-color-adjust` solo cuando está justificado). Contraste auditado también en los pares del tema HC.
- **Movimiento reducido:** `@media (prefers-reduced-motion: reduce)` pone a cero las variables de duración; el núcleo recibe `MotionPreference.Reduced`.
- **Encapsulación cooperativa:** todo en `@layer basalto.reset, basalto.tokens, basalto.components`, selectores con `:where()` donde se quiera especificidad cero, prefijo `bsl-`, sin estilos globales sobre `body`/tipografía fuera de capa; la app puede sobrescribir con una simple regla o redefiniendo variables.
- **Tamaño:** un único CSS base minificado con presupuesto de CI (≤ 25 KB gzip como referencia a validar en M0), más `basalto.js` (módulo ES, ≤ 8 KB gzip) solo para interacción.
- **Blazor específico:** el cambio de tema en runtime se hace fijando el atributo en `document.documentElement` desde el componente `BasaltoThemeProvider` (JS mínimo) o desde el host; en Blazor Hybrid se sincroniza con el `ThemeService` del host nativo; en Razor cada respuesta del servidor puede emitir el atributo según preferencia guardada en cookie o sesión.
- **Personalización del usuario:** sobrescribir variables/recursos por plataforma; compilador público de marcas (JSON parcial → tema propio) en v1.1.

---

## 7. Alcance por fases y controles de la primera versión

### 7.1 Criterios de selección

Un control entra en el conjunto v1 si cumple: (1) frecuencia alta en aplicaciones de negocio; (2) necesidad real de theming/consistencia; (3) retorno de arquitectura (valida el núcleo compartido y los servicios de datos); (4) coste acotable en las cinco implementaciones de UI dentro del calendario.

### 7.2 Lista priorizada (17 controles)

| # | Control | Familia | Por qué entra en v1 | Lógica compartida principal | Nota web / Razor estático | Riesgo |
|---|---|---|---|---|---|---|
| 1 | **Button** (Primary, Secondary, Outline, Ghost, Danger; S/M/L; icono; carga) | Acciones | El más usado; valida tokens, estados, foco, teclado, comandos y accesibilidad | `ControlStateMachine`, capa de estado, `AsyncCommandState` | `<button>` nativo; CSS puro en SSR | Bajo |
| 2 | **IconButton** | Acciones | Frecuente en barras y tarjetas; pipeline de iconos vectoriales | `IconData`, escena/SVG | Icono SVG inline con `currentColor` | Bajo |
| 3 | **ToggleButton** | Acciones | Estado seleccionado/no seleccionado; patrón Toggle | Estado + accesibilidad | `aria-pressed`; en SSR, botón de envío o enlace | Bajo |
| 4 | **TextBox** (etiqueta, placeholder, iconos, limpiar, revelar contraseña, contador, ayuda/error, validación) | Formulario | Entrada de texto por excelencia; valida validación, adornos, DPI | `ValidationEngine`, estados | `<input>` nativo + ARIA; validación cliente y servidor en SSR | Medio |
| 5 | **CheckBox** (tres estados) | Formulario | Imprescindible | Estado + accesibilidad | `<input type="checkbox">` estilizado | Bajo |
| 6 | **RadioButton** (con grupo y flechas) | Formulario | Imprescindible | Gestión de grupo y foco | `<input type="radio">` estilizado | Bajo |
| 7 | **ToggleSwitch** | Formulario | Patrón moderno equivalente a CheckBox; animación y Toggle | `AnimationSpec`, estado | `role="switch"` sobre checkbox | Bajo-medio |
| 8 | **ComboBox** (único, búsqueda por tecleo, dropdown tematizado y virtualizado) | Formulario | Muy usado; donde el theming nativo más falla | `SelectionModel`, `VirtualWindow`, teclado, posicionamiento | Popup ARIA combobox; **fallback `<select>` nativo en SSR** | Medio-alto *(candidato a deslizarse a 1.1)* |
| 9 | **Card** | Superficies | Contenedor base de dashboards y formularios | Tokens de superficie/elevación/radio | Div + CSS vars | Bajo |
| 10 | **Badge** | Superficies | Estado compacto en listas, grids y tarjetas | Tokens semánticos | Span + CSS | Bajo |
| 11 | **ProgressBar** (determinada/indeterminada) | Feedback | Feedback básico; movimiento reducido | `AnimationSpec`, semántica `ProgressBar` | `<progress>`/ARIA + keyframes CSS | Bajo |
| 12 | **ProgressRing** | Feedback | Complemento circular | Escena + animación | SVG + CSS | Bajo |
| 13 | **InfoBar** (4 severidades, acción, cerrable) | Feedback | Feedback en página sin diálogos; región viva | Tokens + semántica | `role="status"`/`alert`; cierre por enlace/POST o JS opcional | Bajo |
| 14 | **DataGrid** (solo lectura; **binding, paginación y ordenación**; virtualización; selección; teclado; copiar TSV) | Datos | **Estandarte 1** y primer control con servicios de datos | `GridDataEngine`, `PaginationState`, `SortDescriptor`, `ColumnLayoutEngine`, `HeightIndex`, `VirtualWindow`, `SelectionModel`, teclado | Tabla HTML + paginación/ordenación GET en SSR; virtualización solo en hosts interactivos; paginación en todos | Alto |
| 15 | **Chart** cartesiano (línea, área, columnas/barras agrupadas y apiladas; multi-serie; ejes número/categoría/tiempo; leyenda; tooltip/crosshair; animación; LTTB; teclado) | Visualización | **Estandarte 2**; toda la matemática es portable | `ChartModel`, escalas, ticks, layout, escena, hit-test, accesibilidad | SVG + CSS vars; tooltip con JS mínimo en interactivos; `<title>` + tabla en SSR | Alto |
| 16 | **DonutChart** | Visualización | Muy usado en dashboards; reutiliza el motor | Motor de gráficos | SVG + CSS | Medio |
| 17 | **Sparkline** | Visualización | Alto valor en tablas/tarjetas, coste bajo | Motor de gráficos | SVG inline | Bajo |

> **DataGrid incluye `BasaltoPagination`** como componente público reutilizable (pie del grid y uso independiente): botones primero/anterior/siguiente/último, números con elipsis, selector de tamaño de página, texto "Mostrando X–Y de Z". En el conteo son 17 controles (16 + DataGrid con Pagination incluida).

### 7.3 Servicios de datos del DataGrid en v1 (contrato exacto)

**Entra en v1**

| Servicio | Qué incluye | Qué NO incluye |
|---|---|---|
| **Binding** | `ItemsSource` enlazable (colección en memoria `IReadOnlyList<T>`/`ObservableCollection<T>`) **y** `DataProvider` (`IGridDataProvider<T>`): el grid envía `GridDataRequest` (página, tamaño, ordenación, `CancellationToken`) y recibe `GridDataResult<T>` (items + `TotalCount` opcional). Modo cliente y modo remoto. Protección frente a respuestas fuera de orden (solo aplica la última petición), cancelación, estados `Loading`/`Empty`/`Error` con reintento, `RefreshAsync()`. | Actualización en tiempo real por push (SignalR/websockets), caché de páginas, reintentos automáticos con política, edición, transacciones |
| **Paginación** | `PageIndex`, `PageSize`, `TotalCount`, `PageCount`, páginas visibles con elipsis, navegación primero/anterior/siguiente/último y salto a página, selector de tamaño (10/25/50/100 configurable), `PageChanged`, reinicio a página 1 al cambiar ordenación (configurable), ajuste automático si el total se reduce, rango "Mostrando X–Y de Z". **Paginación remota** (vía `DataProvider`, funciona en las siete tecnologías) y **paginación cliente** (datos en memoria; no disponible en Razor estático). | Scroll infinito remoto, precarga de páginas adyacentes, contadores por página, paginación en servidor de jerarquías |
| **Ordenación** | `SortDescriptor` (clave/selector, dirección, comparador, orden de nulos), modelo multi-descriptor, ordenación estable, comparadores correctos por tipo (texto con cultura configurable, números, fechas, enums, anulables), ciclo clic asc → desc → sin ordenación, glifo de dirección y `aria-sort`, `Sorting`/`Sorted` para ordenación externa vía `DataProvider`. En UI: una columna por clic en todas las tecnologías; multi-columna con Mayús+clic en hosts interactivos (en SSR, multi-columna solo programática por query string). | Ordenación por jerarquía, comparadores naturales avanzados (p. ej. versiones), ordenación por múltiples columnas desde la UI en SSR |
| **Virtualización** | Scroll virtual de filas en hosts interactivos (nativo + Blazor Server/WASM/Hybrid) con ventana y overscan; altura de fila fija y variable | Virtualización de columnas en web (solo nativa); virtualización en Razor estático (se sustituye por paginación) |
| **Selección y teclado** | Selección de fila/celda simple y múltiple (no es servicio de datos, pero forma parte del grid desde v1), navegación completa por teclado, copiar selección como TSV | Selección con casillas, arrastrar para seleccionar, selección persistente entre páginas |

**Explícitamente fuera de v1 (v2):** edición en celda y validación al confirmar, filtrado (barra, por columna, operadores), agrupación, agregados/pies, exportación CSV/XLSX/PDF, detalle maestro, columnas congeladas/reordenables/ocultables, árbol, arrastrar columnas, estado en URL integrado (solo se ofrece el helper `GridQueryString`), persistencia de estado entre sesiones.

### 7.4 Hitos, orden de incorporación de tecnologías y versiones

**Decisión:** `1.0.0` = ola web completa (Blazor Server, WebAssembly, Hybrid, Razor) + WPF. `1.1.0` = + Windows Forms. `1.2.0` = + .NET MAUI y puente Hybrid maduro. Todas las versiones 1.x comparten los 17 controles y el núcleo.

| Fase / versión | Tecnologías incorporadas | Contenido | Esfuerzo indicativo (persona-semanas) |
|---|---|---|---|
| **M0 — Fundaciones** | Núcleo + generación de assets web | `Basalto.Core` (tokens, estados, validación, datos, virtualización, gráficos, escena, SVG), `ThemeCompiler` (C#/XAML/CSS), repo, CI, galerías esqueleto, spikes, ADR/RFC, archivo `LICENSE` (0BSD, ya creado) y política DCO | 8–10 |
| **M1 — `0.1` a `0.4` (previews)** | **Blazor Server, Blazor WebAssembly, Blazor Hybrid, Razor** | `Basalto.Blazor` + `Basalto.Razor` + `Basalto.Blazor.Hybrid`: 17 controles, fallbacks estáticos, módulo JS, bUnit + Playwright + axe, galerías web y plantillas | 24–32 |
| **M2 — `1.0.0`** | **+ WPF** | `Basalto.Wpf`: 17 controles, peers propios, auditoría Windows (Narrator/NVDA, HC, DPI), galería WPF, endurecimiento, criterios de publicación | 14–18 |
| **M3 — `1.1.0`** | **+ Windows Forms** | `Basalto.WinForms`: 17 controles, `AccessibleObject`, DPI PerMonitorV2, paletas, galería | 12–16 |
| **M4 — `1.2.0`** | **+ .NET MAUI** (siete cubiertas) | `Basalto.Maui`: 17 controles, auditoría Android/iOS, bridge Hybrid con host MAUI/WPF/WinForms | 16–22 |
| **M5 — continuo** | Todas | Gobernanza, comunidad, parches; crecimiento de controles (v1.3+) y funcionalidad de negocio (v2.0) | continuo |

**Total hasta cubrir las siete tecnologías: ≈ 74–98 persona-semanas.** Con 3–4 maintainers dedicados, 7–10 meses; en una comunidad voluntaria, más. Son estimaciones para planificar, no compromisos.

**Por qué este orden y no otro**
1. **Máxima cobertura por unidad de esfuerzo:** una implementación de componentes (Blazor) sirve a tres tecnologías (Server, WASM, Hybrid) y el mismo CSS/marcado sirve a la cuarta (Razor). Es la ola más rentable.
2. **Menor barrera de contribución y pruebas más baratas:** HTML/CSS/Razor se revisa y se prueba en CI (bUnit, Playwright, axe) sin dispositivos ni GPUs; Playwright corre en runners Linux estándar. Ideal para atraer comunidad temprana.
3. **Establece la referencia semántica y de accesibilidad:** HTML/ARIA y CSS dejan definidos los estados, el teclado y la paridad; las implementaciones nativas replican un comportamiento ya validado.
4. **Riesgo creciente:** WPF (maduro, CI Windows) → WinForms (pintado manual, pero sin dispositivos) → MAUI (handlers, fragmentación, dispositivos, accesibilidad limitada) al final, cuando el núcleo ya es estable.
5. **Alternativa si se exige que 1.0 cubra las siete:** reducir el conjunto inicial a ~8 controles esenciales (Button, TextBox, CheckBox, ToggleSwitch, Card, Badge, ProgressBar, DataGrid) y añadir el resto en 1.x. Trade-off: menos valor demostrable y más riesgo de calidad desigual; no se recomienda.

**Hoja de ruta posterior a 1.2**
- **1.3+ (controles):** Tabs, ListBox virtualizado, Slider, Chip, Expander, Tooltip/Popover, DatePicker/Calendar, TimePicker, NumericUpDown, ComboBox multiselección/autocompletado, Rating, Avatar, Skeleton, Toast/Snackbar, Dialog service, Breadcrumb, TreeView virtualizado, CommandBar; más series de gráfico (escalón, dispersión, zoom/pan, selección, tiempo real); densidad Compact.
- **v2.0 (negocio):** DataGrid editable, filtrado, agrupación, agregados, columnas congeladas/reordenables, exportación CSV/XLSX/PDF, detalle maestro; Chart con anotaciones y streaming.
- **v3 / exploratorio (sin compromiso):** Scheduler/Gantt, Ribbon, Docking, Spreadsheet, editor enriquecido, diagramas, mapas, códigos de barras, PivotGrid.

---

## 8. Accesibilidad y rendimiento

### 8.1 Accesibilidad

| Tema | WPF / WinForms / MAUI | Blazor / Razor |
|---|---|---|
| Teclado | Mapa por control; foco visible con origen; *roving tabindex*; `Esc` cierra y devuelve foco | Igual con patrones WAI-ARIA (combobox, grid, switch, tabs); en SSR, controles nativos y enlaces |
| Lector de pantalla | `AutomationPeer` (WPF), `AccessibleObject` (WinForms), `SemanticProperties` + `SemanticScreenReader.Announce` (MAUI) | HTML semántico (`<table>`, `<th scope>`, `<button>`, `<nav>`), ARIA solo donde hace falta, regiones `aria-live` para paginación, ordenación, validación e InfoBar; DataGrid virtualizado con `aria-rowcount` total y `aria-rowindex` por fila; Chart con `role="img"`, `<title>`/`<desc>` y tabla de datos alternativa navegable |
| Alto contraste | Variante `HighContrast` + seguimiento del SO | Tema `high-contrast` + `forced-colors: active` + `prefers-contrast: more` |
| Contraste | `ContrastAudit` en CI (4.5:1 / 3:1) | El mismo audit sobre los tokens que genera el CSS |
| DPI / zoom | PerMonitorV2 (WinForms), DIP nativos (WPF/MAUI), matriz 100–200 % | Sin DPI fijo: SVG y CSS; reflow a 320 CSS px, zoom 200 % y texto al 200 % sin pérdida; objetivos táctiles de 44 px con `pointer: coarse` |
| Movimiento reducido | `MotionPreference.Reduced` | `prefers-reduced-motion: reduce` |
| Pruebas | Peers unitarios, FlaUI/UIA, checklist Narrator/NVDA, TalkBack/VoiceOver | **axe-core automático por página y tema en Playwright**, recorridos de teclado automatizados, revisión manual NVDA/Narrator/VoiceOver |
| Límites honestos | Canvas de MAUI no expone nodos por celda/punto; mitigado con teclado, anuncios y resumen | El modo estático Razor no tiene tooltips flotantes ni selección de rango; el lector dispone de la tabla alternativa |

### 8.2 Rendimiento y latencia por modelo de render

**Particularidades de Blazor**

- **Blazor Server:** cada evento de UI cruza SignalR (ida y vuelta). Reglas de diseño: nada de roundtrips por píxel de scroll o por tecla; la virtualización reporta solo cambios de *ventana* (no cada píxel) y agrupa eventos con `requestAnimationFrame` en JS; scroll suave con CSS/`transform` y relleno de espacio; `@key` por fila para minimizar el diff del DOM; datos grandes **siempre** por `DataProvider` (paginación remota), no enviando millones de filas al cliente; inputs con `@bind:event="onchange"` por defecto y debounce opcional para `oninput`; estados `Loading` optimistas; ninguna llamada JS interop dentro del render de celdas. En redes lentas, las animaciones se hacen con transiciones CSS (no dependen del circuito). Se documenta el presupuesto: interacción percibida < 100 ms en LAN, degradación aceptada en WAN.
- **Blazor WebAssembly:** presupuesto de descarga inicial y trimming (medido en CI): assets de `Basalto.Blazor` + incremento de `_framework` al usar Core/controles con presupuesto de referencia (≤ 200 KB gzip para núcleo+componentes sin datos y ≤ 25 KB gzip de CSS base + ≤ 8 KB gzip de JS; se fija y valida en M0). Sin reflexión en rutas calientes (comparadores por selector `Func<T, object?>`, no por nombre de propiedad; si se usa ruta de texto, con anotaciones de trimming), `System.Text.Json` con generadores de origen donde aplique, `PublishTrimmed` y compatibilidad AOT comprobada con `IsAotCompatible`.
- **Blazor Hybrid:** sin latencia de red ni de WASM; los datos pueden venir del host (SQLite/EF, archivos). Riesgos: motores de WebView distintos (WebView2, WKWebView, Android WebView) → matriz de pruebas por motor; el arranque depende del host; la accesibilidad depende del WebView y del host (se prueba en Android/iOS/Windows).
- **Razor estático:** sin circuito ni WASM: el HTML llega listo (First Contentful Paint bajo, streaming rendering disponible); cada paginación/ordenación es una navegación GET (con navegación mejorada de .NET 10 y enlaces con `hx`-like no requerido); la paginación es la estrategia de rendimiento para tablas grandes; cacheo HTTP y compresión están a cargo de la app.

**Presupuestos nativos (se conservan de la propuesta anterior)**

| Escenario | Presupuesto |
|---|---|
| DataGrid 1 000 000 filas × 30 columnas (acceso O(1)) | Apertura < 300 ms; scroll 60 fps; ≤ 8 ms de UI/fotograma; ≈ 0 B asignados/fotograma en régimen estable; memoria O(visibles) |
| Chart 5 series × 100 000 puntos con LTTB (~2 puntos/píxel) | Redibujo < 16 ms; hit-test < 0,2 ms; animación 60 fps |
| Cambio de tema con ~100 controles | < 100 ms |
| Regla de alerta | Regresión > 15 % frente a la línea base en benchmarks de núcleo |

**Técnicas comunes:** altura variable con Fenwick, reciclaje de estructuras, invalidación por banderas (`Data/Layout/Theme/Size/Animation`), `DrawingGroup` congelado (WPF), bitmap/`GraphicsPath` en caché y doble buffer (WinForms), invalidación coalescida por fotograma (MAUI), debounce y ventana por índice (Blazor Server), buffers reutilizados y `ArrayPool<T>`, texto con caché LRU, SVG con LTTB previo y sin nodos DOM por punto fuera de la ventana visible.

---

## 9. MVVM, comandos y API pública

- **Nativo:** `DependencyProperty` (WPF), propiedades con `INotifyPropertyChanged` + `DataBindings` (WinForms), `BindableProperty` (MAUI) que delegan en el estado del núcleo. Comandos `System.Windows.Input.ICommand` estándar (compatibles con CommunityToolkit.Mvvm, DelegateCommand, etc.) con `CanExecute` → `Disabled`, protección de reentrada y `IAsyncCommandState` para estado "ejecutando".
- **Blazor:** se ofrecen propiedades enlazables idiomáticas (`Value`/`ValueChanged`, `@bind-Value`, `@bind-PageIndex`, `@bind-PageSize`, `@bind-SortDescriptors`) y `EventCallback<T>`; adicionalmente se acepta `ICommand` opcional para compartir view models entre Blazor y nativo. `DataProvider` es un servicio inyectable o parámetro del componente; el componente no hace HTTP por su cuenta.
- **Razor:** `asp-*`/atributos de Tag Helper, nombres `name` para model binding, enlaces GET generados con `GridQueryString`; el consumidor implementa un `IGridDataProvider<T>` en servidor o pasa la página ya resuelta.
- **Compatibilidad AOT/trimming:** selectores explícitos para ordenación, sin `Type.GetType`/`Activator` en rutas calientes, anotaciones de trimming en las librerías.
- **Superficie pública disciplinada:** todo lo público documentado (XML docs; `CS1591` como error), `PublicAPI.Shipped/Unshipped.txt`, ApiCompat contra la última versión publicada.

---

## 10. Estructura del repositorio

```
basalto/
├─ .github/
│  ├─ workflows/          ci.yml · web-tests.yml · native-tests.yml · maui-tests.yml · perf.yml
│  │                      release.yml · publish-nuget.yml · docs.yml · codeql.yml
│  ├─ ISSUE_TEMPLATE/     bug.yml · feature.yml · control-proposal.yml · platform-gap.yml · config.yml
│  ├─ DISCUSSION_TEMPLATE/ ideas.yml · q-a.yml · show-and-tell.yml · governance.yml
│  ├─ CODEOWNERS · dependabot.yml · FUNDING.yml · PULL_REQUEST_TEMPLATE.md
├─ docs/                  DocFX: articles/, controls/, theming/, accessibility/, adr/, rfcs/, governance/
│  ├─ controls/parity.md  matriz de paridad por control × tecnología (generada/verificada en CI)
│  └─ PROPUESTA-TECNICA.md
├─ themes/                primitives.json · semantic.{light,dark,highcontrast}.json · components.json · schema/
├─ tools/
│  ├─ Basalto.ThemeCompiler/     C# · XAML · CSS · JSON
│  ├─ Basalto.Icons.Generator/   path data → C#/SVG
│  └─ Basalto.ParityTool/        genera/verifica la matriz de paridad
├─ src/
│  ├─ Basalto.Core/              net10.0 · sin dependencias de UI
│  ├─ Basalto.Blazor/            RCL net10.0 · Components/ · wwwroot/ (basalto.css, basalto.js, iconos)
│  ├─ Basalto.Blazor.Hybrid/     net10.0 · puente de host (opcional)
│  ├─ Basalto.Razor/             net10.0 · TagHelpers/ · HtmlHelpers/ · wwwroot/ (mismos assets)
│  ├─ Basalto.Wpf/               net10.0-windows · Themes/Generic.xaml + Generated/ + Controls/
│  ├─ Basalto.WinForms/          net10.0-windows · Theming/Generated/ + Controls/
│  ├─ Basalto.Maui/              net10.0-android;ios;maccatalyst;windows
│  └─ Basalto.Templates/         dotnet new basalto-blazor|razor|wpf|winforms|maui
├─ samples/
│  ├─ Basalto.Samples.Shared/    catálogo + view models MVVM compartidos
│  ├─ Basalto.Samples.Blazor/    Blazor Web App (Server, WASM y Auto por componente) + Hybrid demo
│  ├─ Basalto.Samples.Razor/     Razor Pages y MVC con Tag Helpers/HtmlHelper
│  ├─ Basalto.Samples.Wpf/ · Samples.WinForms/ · Samples.Maui/
├─ tests/
│  ├─ Basalto.Core.Tests/ · Core.Benchmarks/
│  ├─ Basalto.Blazor.Tests/      bUnit (render, eventos, parámetros, disposición de JS)
│  ├─ Basalto.Razor.Tests/       snapshots de HTML de Tag Helpers + integración con TestServer
│  ├─ Basalto.Web.E2E/           Playwright: Server, WASM, Razor; multi-navegador; axe-core; capturas
│  ├─ Basalto.Wpf.Tests/ · WinForms.Tests/ · Maui.Tests/ · UiTests/ (FlaUI) · DeviceTests/ (Appium)
│  ├─ Basalto.Performance/ · Basalto.PackageTests/ · Basalto.MarkupParity.Tests/ · snapshots/
├─ eng/                   props de empaquetado, líneas base ApiCompat, scripts de release, devcontainer
├─ .editorconfig · .gitattributes · .gitignore
├─ Directory.Build.props · Directory.Build.targets · Directory.Packages.props
├─ global.json · Basalto.slnx · nuget.config
├─ LICENSE (0BSD) · NOTICE · THIRD-PARTY-NOTICES.md · README.md · CHANGELOG.md · ROADMAP.md
├─ CONTRIBUTING.md · CODE_OF_CONDUCT.md · SECURITY.md · GOVERNANCE.md · MAINTAINERS.md · AUTHORS.md
```

Convenciones centralizadas en `Directory.Build.props`: `Nullable`, `TreatWarningsAsErrors`, `EnforceCodeStyleInBuild`, analizadores, `Deterministic`, `ContinuousIntegrationBuild` en CI, `PublicApiAnalyzers`, `EnablePackageValidation` + ApiCompat, SourceLink, símbolos incrustados. `nuget.config` con solo fuentes necesarias; dependencias de desarrollo fijadas en `Directory.Packages.props`.

---

## 11. Plan de pruebas

| Nivel | Qué cubre | Herramientas | Dónde corre |
|---|---|---|---|
| **Núcleo** | Temas, contraste, estados, validación, comandos, `GridDataEngine` (paginación, ordenación, cancelación, respuestas fuera de orden), Fenwick, ventana virtual, selección, teclado, escalas, ticks, LTTB, `GridQueryString`; propiedades e invariantes | xUnit + FsCheck | Windows, Linux, macOS |
| **Golden tests de escena/SVG** | Primíticas exactas y SVG resultante por tema/tamaño; paridad de marcado entre componentes Blazor y Tag Helpers Razor | `RecordingCanvas`, `SvgSceneRenderer`, aprobaciones (`Verify`), `Basalto.MarkupParity.Tests` | Multi-OS sin UI |
| **Blazor (componentes)** | Render, parámetros, `@bind`, callbacks, estados de carga/error, paginación/ordenación, disposición de `IJSObjectReference`/`DotNetObjectReference`; prerenderizado sin JS | **bUnit** + xUnit | Linux/Windows |
| **Razor (Tag Helpers)** | HTML generado, atributos ARIA, enlaces GET de paginación/ordenación con `GridQueryString`, integración con model binding | Snapshots + `WebApplicationFactory`/`TestServer` | Linux |
| **E2E web** | Galerías Blazor Server, Blazor WASM y Razor Pages en Chromium/Firefox/WebKit: teclado, ordenación, paginación, scroll virtual, cambio de tema, **axe-core por página y tema**, capturas de regresión visual, presupuesto de tamaño WASM | **Playwright (.NET)**, `axe-core` (solo desarrollo) | Linux (contenedores) |
| **Blazor Hybrid** | Muestra Hybrid en WebView2 (Windows) y host MAUI en Android/iOS: tema sincronizado, puente, navegación | Playwright/Appium según host | Windows, Android, macOS nightly |
| **Plataforma nativa** | Propiedades enlazables, plantillas, VSM, teclado, `Measure/Arrange`, cambio de tema, `AutomationPeer`/`AccessibleObject` | xUnit + STA | Windows |
| **UI de integración nativa** | Galerías WPF/WinForms: recorrido solo teclado, nombres/patrones UIA, ComboBox, scroll, cambio de tema | FlaUI + UIAutomation | Windows |
| **Regresión visual nativa** | Capturas por tema × DPI (100/125/150/200) con umbral perceptual | Capturas + comparador | Windows |
| **MAUI** | Pruebas de host Windows + humo en emulador Android; iOS en runner macOS nocturno | xUnit, Appium | Windows/Linux/macOS |
| **Accesibilidad** | Peers/`AccessibleObject` unitarios; axe automático en web; checklist manual Narrator/NVDA, VoiceOver, TalkBack por release | Pruebas propias + checklist firmado | CI + manual |
| **Rendimiento** | BenchmarkDotNet (núcleo), aserciones de asignaciones, harness de frames/memoria nativo, presupuesto de payload WASM y CSS/JS, tiempos de interacción Blazor Server | BenchmarkDotNet + harness + Playwright | Windows + Linux |
| **Paquetes y consumo** | `pack` + ApiCompat + `dotnet new basalto-*` que restauran del feed local y compilan/ejecutan humo en las cinco implementaciones | `EnablePackageValidation` + scripts | CI |
| **Matriz** | Windows 10 22H2/11 (WPF/WinForms/Maui/Hybrid), navegadores Chromium/Firefox/WebKit, Android API 24+, iOS 15+, .NET 10 LTS y .NET 11 en CI nocturna | GitHub Actions | CI/nightly |

**Definición de "terminado" por control y tecnología:** comportamiento de núcleo equivalente; Light/Dark/HighContrast/System; teclado y foco visible; accesibilidad implementada y probada; contraste auditado; página de documentación con matriz de paridad y limitaciones; página en la galería y fragmento de código compilado; pruebas (núcleo, golden, componente/plataforma, a11y, rendimiento cuando aplique); fallback estático documentado si aplica.

---

## 12. Empaquetado, versionado, CI/CD y publicación

### 12.1 Paquetes NuGet

| Paquete | TFM | Dependencias | Contenido |
|---|---|---|---|
| `Basalto.Core` | `net10.0` | Ninguna | Temas, estado, validación, datos, layout, gráficos, escena, SVG, iconos, recursos |
| `Basalto.Blazor` | `net10.0` (RCL) | `Basalto.Core`; sin dependencias de servidor | Componentes, `basalto.css`, `basalto.js`, iconos, assets estáticos |
| `Basalto.Blazor.Hybrid` | `net10.0` | `Basalto.Blazor` | Puente opcional de host (tema, área segura, atrás, movimiento reducido) |
| `Basalto.Razor` | `net10.0` (RCL, framework ASP.NET Core) | `Basalto.Core` | Tag Helpers, HtmlHelper, ViewComponents, mismos assets CSS/JS |
| `Basalto.Wpf` | `net10.0-windows` | `Basalto.Core` | Controles, `Themes/Generic.xaml`, diccionarios generados, peers, canvas |
| `Basalto.WinForms` | `net10.0-windows` | `Basalto.Core` | Controles, paletas, `BasaltoThemeManager`, iconos de caja de herramientas |
| `Basalto.Maui` | `net10.0-android;ios;maccatalyst;windows10.0.19041.0` | `Basalto.Core` | Controles, estilos generados, extensión de registro si aplica |
| `Basalto.Templates` | plantillas | — | `dotnet new basalto-blazor|razor|wpf|winforms|maui` |

- **Versión bloqueada (lockstep)** en todos los paquetes; dependencia de `Basalto.Core` con rango `>= x.y.z, < 2.0.0` para 1.x (un parche compatible de Core no obliga a actualizar todo a la vez). SemVer + ApiCompat garantizan la compatibilidad.
- **Por qué no un único paquete:** TFMs y frameworks distintos (un paquete con `net10.0-android` y `net10.0-windows` obliga a descargar lo que no se usa y complica la resolución); el núcleo compartido evita duplicar lógica. Los paquetes web comparten los mismos assets generados (verificados por hash en CI).
- **Metadatos obligatorios:** `PackageId`, `Title`, `Description`, `Authors`, `PackageLicenseExpression=0BSD`, `PackageProjectUrl`, `RepositoryUrl`, `RepositoryType`, `RepositoryCommit`, `PackageReadmeFile`, `PackageIcon`, `PackageTags`, `PackageReleaseNotes`, `Copyright`; `.snupkg` con SourceLink y PDB incrustados; compilación determinista; `PackageLicenseFile` si la licencia elegida no tiene expresión SPDX estándar.
- **Firma y publicación:** certificado de firma de autor si se obtiene (p. ej. programa para proyectos OSS); publicación con **Trusted Publishing OIDC** de NuGet.org desde un entorno protegido con aprobación manual; organización NuGet con al menos dos propietarios y 2FA.

### 12.2 Versionado

- `MAJOR`: cambios incompatibles, solo tras deprecación (≥ 1 menor con avisos y guía de migración).
- `MINOR`: controles, propiedades, tipos de gráfico, tecnologías o temas nuevos; compatible.
- `PATCH`: correcciones sin cambio de API.
- Ciclo: `0.x-preview` → `1.0.0-preview` → `1.0.0` → `1.x.y`. Soporte: última menor y la anterior durante 6 meses tras una nueva menor; parches de seguridad para la última mayor.
- Ramas: `main` protegida; etiquetas `vX.Y.Z`; versionado calculado con MinVer/NBGV; Conventional Commits; changelog generado y revisado.

### 12.3 CI/CD (GitHub Actions)

| Workflow | Disparador | Contenido |
|---|---|---|
| `ci.yml` | PR/push | Build `-warnaserror`, tests de núcleo y web (bUnit, Razor, snapshots), `ThemeCompiler --verify`, cobertura, ApiCompat, tamaño WASM/CSS/JS, formato y analizadores |
| `web-tests.yml` | PR que toca web/CSS | Playwright (Server, WASM, Razor) multinavegador + axe + regresión visual |
| `native-tests.yml` | PR que toca WPF/WinForms | Pruebas STA, FlaUI, visual por DPI |
| `maui-tests.yml` | PR que toca MAUI | Builds Android/Windows, pruebas de host, emulador Android |
| `perf.yml` | nightly y etiqueta `run-benchmarks` | BenchmarkDotNet, harness de frames/memoria, comparación con línea base |
| `codeql.yml` | PR, push, semanal | Análisis de seguridad C# |
| `docs.yml` | push a `main` | DocFX + verificación de matriz de paridad + publicación en Pages |
| `release.yml` | etiqueta `v*.*.*` | Build + todos los tests + pack + validación de paquetes + SBOM + borrador de GitHub Release |
| `publish-nuget.yml` | release publicada (entorno `nuget` con aprobación) | `dotnet nuget push` vía Trusted Publishing, en orden Core → Blazor → Hybrid → Razor → WPF → WinForms → MAUI |

Endurecimiento: acciones fijadas por SHA, permisos mínimos por workflow, entornos protegidos, Dependabot, CodeQL, secret scanning + push protection, rama protegida con revisiones y checks obligatorios, etiquetas firmadas recomendadas.

### 12.4 Criterios de publicación

**`1.0.0` en NuGet (ola web + WPF)**
1. **Licencia y gobernanza resueltas** (sección 14): `LICENSE` 0BSD (permisiva y sin obligaciones), política de contribuciones (DCO 1.1), `NOTICE`, `CONTRIBUTING`, `GOVERNANCE`, `SECURITY`, `CODE_OF_CONDUCT`, dos propietarios en NuGet y dos mantenedores con escritura. Todos los paquetes son gratuitos: sin claves, sin registro, sin ediciones de pago y sin telemetría.
2. API pública revisada y estable: sin rupturas en el último preview, `PublicAPI` aprobado, ApiCompat verde, APIs experimentales encapsuladas y documentadas.
3. Calidad: CI verde en toda la matriz; cobertura de núcleo ≥ 90 % línea/rama; 0 warnings; 0 bugs de severidad alta; los 17 controles cumplen "terminado" en las tecnologías de 1.0.
4. Accesibilidad: 100 % pares AA; axe-core sin violaciones críticas/serias en las páginas de la galería; checklist de teclado y lector firmado (Narrator/NVDA, VoiceOver); HC verificado; límites documentados.
5. Rendimiento: presupuestos de 8.2 medidos y archivados (incluidos payload WASM, CSS/JS y latencia Server en LAN).
6. Paquetes: validación de paquetes y ApiCompat; plantillas `basalto-blazor`, `basalto-razor`, `basalto-wpf` compilan y pasan humo desde feed local; metadatos, licencia y SBOM completos; sin vulnerabilidades conocidas.
7. Documentación: inicio rápido por tecnología, página por control (propiedades, teclado, tokens, accesibilidad, matriz de paridad, limitaciones), guía de theming (incluido CSS), guía de contribución, galería con capturas/GIF, roadmap.
8. Legal: verificación de marca/dominio registrada en ADR; `THIRD-PARTY-NOTICES` al día; política de procedencia de contribuciones.

**`1.1.0`** añade los mismos criterios para WinForms (17 controles, accesibilidad UIA, DPI, galería).
**`1.2.0`** añade los mismos criterios para MAUI (17 controles, auditoría Android/iOS, bridge Hybrid).

**Criterios en GitHub:** repositorio público con topics (`dotnet`, `maui`, `wpf`, `winforms`, `blazor`, `razor`, `ui-controls`, `theming`, `charts`, `datagrid`), README con propuesta de valor, GIF de la galería e insignias; Discussions; plantillas; hito de versión cerrado; tag + Release con notas; roadmap público; docs en Pages; `good first issue` curado; `GOVERNANCE.md` y `MAINTAINERS.md` publicados.

---

## 13. Gobernanza para contribuciones externas

### 13.1 Roles

| Rol | Responsabilidad | Cómo se llega |
|---|---|---|
| **Contributor** | PRs, issues, docs, ejemplos, pruebas, traducciones | Firmar DCO (o CLA si se decide) y abrir PR |
| **Reviewer / Área (`@basalto-ui/<área>`)** | Revisión técnica de un área (`core`, `web`, `wpf`, `winforms`, `maui`, `themes`, `docs`, `a11y`) | Invitación tras contribuciones sostenidas y criterio del maintainer del área |
| **Maintainer** | Merge, releases, roadmap, seguridad, gobernanza | Consenso de maintainers existentes; periodo de transición; 2FA obligatorio |
| **Release captain** | Coordina una release (rotativo por versión) | Voluntario entre maintainers |
| **Device testers** | Ejecutan checklist en dispositivos/OS reales antes de releases MAUI/Hybrid | Programa abierto con reconocimiento en release notes |

`CODEOWNERS` por área y plataforma; **ningún cambio de `Basalto.Core` se aprueba sin revisión de un maintainer de Core y sin pruebas**; las PR de web las revisa el área web; las de accesibilidad, un reviewer de `a11y`.

### 13.2 Proceso de decisión

- **RFC (`docs/rfcs/`)**: obligatorio para controles nuevos, cambios de API pública y tecnologías nuevas. Plantilla: problema, alcance, API propuesta (para las implementaciones afectadas), comportamiento por tecnología incluido fallback estático, accesibilidad, rendimiento, pruebas, alternativas, esfuerzo estimado. Periodo de comentarios mínimo de 7 días; decisión por consenso de maintainers documentada en el RFC.
- **ADR (`docs/adr/`)**: decisiones de arquitectura internas (formato de tokens, estrategia de render, política de virtualización en web, etc.).
- **Cambios pequeños** (bugs, docs, mejoras sin API nueva): PR directo con revisión normal.
- **Etiquetas:** `area/*`, `platform/*`, `good first issue`, `help wanted`, `needs-rfc`, `needs-api-review`, `breaking-change`, `a11y`, `perf`, `docs`, `triage`.
- **Triaje:** rotación semanal entre maintainers; objetivo aspiracional de primera respuesta en ≤ 5 días laborables (no es un SLA).

### 13.3 Convenciones y calidad

- **Estilo:** `.editorconfig` + analizadores + `TreatWarningsAsErrors`; estilo C# estándar del repo; Razor: un componente por archivo, sin lógica de negocio en `.razor` (delegar en el núcleo); CSS: prefijo `bsl-`, variables `--bsl-*`, dentro de `@layer`, sin `!important`; nombres de tests `Metodo_Escenario_Resultado`; commits Conventional Commits; ramas `feat/…`, `fix/…`.
- **PR:** una intención por PR, plantilla con checklist (pruebas, a11y, capturas/GIF antes-después, PublicAPI, docs, changelog, procedencia del código), DCO sign-off, sin cambios no relacionados. Las PR grandes se dividen; las PR de control completo siguen la definición de "terminado".
- **Gates automáticos:** build/test multi-OS, cobertura (absoluta y delta), ApiCompat, verificación de temas, snapshots, axe/Playwright, tamaño WASM, benchmarks con etiqueta. Las líneas base de snapshots y las líneas base de ApiCompat requieren aprobación de un maintainer.
- **Calidad heterogénea:** el núcleo y las APIs públicas tienen el listón más alto (dos revisiones + pruebas + benchmarks donde aplique); las contribuciones periféricas (docs, ejemplos, iconos, traducciones, pruebas, casos límite) son bienvenidas con revisión más ligera y son la puerta de entrada natural a la comunidad.

### 13.4 Matriz de paridad y madurez

`docs/controls/parity.md` (generada/verificada por `Basalto.ParityTool` en CI a partir de metadatos de tests y del manifiesto de controles) muestra por control × tecnología: `Estable`, `Preview`, `Estático` (solo Razor SSR), `No disponible en vX`. Ningún control se considera "soportado" en una tecnología si su página de paridad no está completa y sus pruebas no existen. Esto hace visible la deuda y evita que la documentación prometa de más.

### 13.5 Cadencia, comunidad y reconocimiento

- **Cadencia:** menor cada ~8–10 semanas (parches según necesidad); calendario público en `ROADMAP.md`; release captain rotativo; checklist de release automatizada al máximo.
- **Comunicación:** GitHub Discussions (Q&A, Ideas, Show and tell, Gobernanza); issues solo para trabajo accionable; sin chats efímeros al inicio para no fragmentar el conocimiento.
- **Contribuyentes nuevos:** `CONTRIBUTING.md` claro, devcontainer/Codespaces y scripts `build`/`test` por área, issues `good first issue` curadas, etiqueta `mentored`, guía de "cómo añadir un control" (paso a paso con el primer control como plantilla) y plantillas de ejemplo.
- **Reconocimiento:** release notes con autoría, `AUTHORS.md`/all-contributors, agradecimiento a device testers; GitHub Sponsors/Open Collective opcionales, sin promesas de soporte.
- **Revisión periódica de gobernanza:** cada 6 meses o tras cada mayor; inactividad de un maintainer (> 90 días sin actividad y sin aviso) no bloquea: cualquier maintainer puede actuar como revisor de respaldo del área.

---

## 14. Modelo gratuito, licencia y aspectos legales

### 14.1 Compromiso de gratuidad (confirmado por el promotor)

- **Basalto es y será gratuito:** todos los paquetes de NuGet, el código fuente y la documentación se publican sin coste, sin ediciones de pago, sin claves de licencia, sin registro, sin límites por tamaño de empresa o ingresos y sin telemetría. No hay versión "Community" recortada ni versión "Pro" de pago; no hay licenciamiento dual ni venta de licencias.
- El uso de las librerías es gratuito para cualquier persona o empresa, **incluido uso comercial y en productos propietarios**, sin necesidad de pagar, registrarse ni solicitar permiso.
- La gratuidad es una **política del proyecto** (se documenta en `README.md` y `GOVERNANCE.md`). Con una licencia abierta, cualquier tercero puede bifurcar y redistribuir Basalto, incluso comercialmente: eso es inherente a la libertad del código abierto y es aceptable. Lo que el proyecto garantiza es que la versión oficial de Basalto sea siempre gratuita y abierta.

### 14.2 "Gratis" no es lo mismo que "sin licencia"

Un repositorio público **sin archivo `LICENSE`** tiene **copyright reservado por defecto** (todos los derechos reservados): aunque el código sea visible y gratuito en GitHub, nadie tendría permiso legal para copiarlo, modificarlo, distribuirlo ni usarlo dentro de una aplicación, y el proyecto **no sería software de código abierto**. Para que las librerías se puedan usar gratis de verdad hace falta un instrumento legal mínimo: una **licencia permisiva sin obligaciones prácticas**.

### 14.3 Licencia elegida: 0BSD (la forma legal de "sin condiciones")

| Opción | Obligaciones para quien usa Basalto | Valoración |
|---|---|---|
| **0BSD** (elegida) | **Ninguna**: permiso para usar, copiar, modificar y/o distribuir con o sin pago, sin atribución ni avisos que incluir; solo descargo de garantías | Aprobada por OSI y SPDX (`0BSD`); es lo más cercano a "sin licencia" siendo jurídicamente válido y aceptado por herramientas de cumplimiento |
| **MIT** | Incluir el aviso de copyright y la licencia en copias o partes sustanciales | Estándar de facto en .NET; máxima familiaridad; única obligación: atribución |
| **Unlicense / CC0** | Ninguna (dedicación al dominio público) | Unlicense está aprobada por OSI, pero algunos departamentos legales y escáneres corporativos la tratan con recelo; CC0 no está recomendada para software |
| **Sin archivo `LICENSE`** | Nadie tiene permiso de uso más allá de ver y bifurcar dentro de GitHub | **No cumple el objetivo**: contradice que las librerías sean gratis de usar |

**Decisión confirmada por el promotor (17-dic-2026): `0BSD`.** El archivo `LICENSE` con el texto de 0BSD está en la raíz del repositorio y los paquetes NuGet usarán `PackageLicenseExpression=0BSD`. El uso es gratuito, sin registro, sin atribución obligatoria y apto para uso comercial y productos propietarios. Se mantiene la política de contribución (DCO 1.1) para dejar constancia de que cada contribuyente autoriza la distribución bajo 0BSD. (`MIT` queda descartada como licencia del proyecto; solo aparece como referencia comparativa).

### 14.4 Aspectos legales pendientes antes de publicar

1. **Licencia confirmada: `0BSD`.** Queda por publicar la política de contribución (**DCO 1.1 recomendado**; un CLA solo sería necesario si se quisiera relicenciar o dual-licenciar en el futuro, algo que el modelo gratuito descarta). Debe estar resuelto **antes del primer PR externo**.
2. **Titularidad de derechos y cabeceras.** Copyright "Basalto contributors"; sin cabeceras por archivo (o SPDX `0BSD` en archivos nuevos); `AUTHORS`/`NOTICE`.
3. **Marca y nombre.** La licencia no concede derechos sobre el nombre o el logotipo: política de marca separada (uso del nombre en forks, "powered by"); propiedad de la organización de GitHub, la organización de NuGet, el dominio y las cuentas sociales en manos de ≥ 2 personas con plan de transferencia; completar la búsqueda de marca (clases 9 y 42) y registrar el dominio.
4. **Terceros y assets.** Inventario y licencias de iconos (autoría propia o set compatible con su atribución en `THIRD-PARTY-NOTICES.md`; p. ej. Lucide/Feather son ISC/MIT), fuentes (no se empaquetan; solo del sistema), dependencias de desarrollo y pruebas (xUnit, bUnit, Playwright, axe-core —MPL-2.0, solo desarrollo—, BenchmarkDotNet, Verify, FsCheck, FlaUI, Appium, etc.) y herramientas de CI. `THIRD-PARTY-NOTICES.md` generado y verificado en CI; escaneo de licencias de paquetes (p. ej. `nuget-license`/ScanCode); SBOM por release. Las librerías publicadas no tienen dependencias de runtime de terceros.
5. **Procedencia de las contribuciones (provenance).** Nada de copiar código, plantillas, estilos, iconos ni API literalmente de toolkits comerciales o de proyectos con licencias incompatibles; declarar en la plantilla de PR cualquier código de terceros (origen y licencia compatible); evitar reproducir el *look and feel* característico de productos comerciales. Ante duda, revisión de un maintainer.
6. **Entidad legal y fiscal.** Innecesaria al inicio: activos (org, NuGet, dominio, claves de firma) en manos de ≥ 2 maintainers con 2FA y entorno de publicación con aprobación. Si el proyecto crece: fundación paraguas (p. ej. .NET Foundation), asociación o *fiscal host* (Open Collective) para donaciones, siempre sin vender licencias ni ediciones de pago.
7. **Código de conducta y seguridad.** `CODE_OF_CONDUCT.md` (Contributor Covenant 2.1 o equivalente), canal de reporte y proceso; `SECURITY.md` con reporte privado de vulnerabilidades (GitHub Private Vulnerability Reporting) y plazos de respuesta aspiracionales.
8. **Privacidad y telemetría.** Ninguna telemetría; las galerías de demostración no recogen datos personales.
9. **Coherencia de licencia en paquetes.** `PackageLicenseExpression=0BSD`, `LICENSE` en la raíz, mención en el README y en las plantillas generadas; el publish se bloquea si falta.

Los puntos 1–5 deben estar resueltos **antes de aceptar el primer PR externo**; todos, antes de publicar `1.0.0`.

---

## 15. Diferenciación real y evaluación honesta

### 15.1 Dónde puede competir Basalto

| Dimensión | Propuesta | Por qué es creíble |
|---|---|---|
| **Gratuito y abierto** | Licencia 0BSD (permisiva, sin obligaciones ni atribución), sin claves, sin registro, sin límites por ingresos, sin ediciones de pago, sin telemetría; auditable y bifurcable | Las suites comerciales de referencia se licencian por suscripción o condiciones propias. Es una diferencia estructural, no una promesa de calidad. |
| **Consistencia entre siete tecnologías** | Un solo conjunto de tokens y un solo motor de comportamiento para web, XAML, WinForms y MAUI; el mismo control con el mismo nombre y la misma semántica de teclado y accesibilidad | Los toolkits de referencia se organizan como productos por plataforma; la paridad de tema y comportamiento entre todas no es su propuesta central. Basalto lo convierte en su tesis y debe demostrarlo con la galería compartida, la matriz de paridad y los tests. |
| **Cobertura web sin duplicar** | Una implementación de componentes sirve a Server, WebAssembly y Hybrid, y el mismo CSS/marcado sirve a Razor estático; SVG para gráficos (sin canvas JS) y modo sin JavaScript en Razor | Muchas suites web asumen interactividad JS y no ofrecen el mismo control en SSR estático. Es un nicho real (apps Razor Pages/MVC que no pueden migrar a Blazor interactivo). |
| **Dependencias mínimas** | Núcleo sin dependencias; sin SkiaSharp obligatorio; sin frameworks JS ni npm en runtime; CSS y un módulo JS propio | Menos conflictos, mejor encaje con auditoría de dependencias, AOT/trimming y presupuesto de descarga WASM. |
| **Servicios de datos claros en el grid** | `IGridDataProvider<T>` único para escritorio, móvil y web (incluido SSR) con cancelación y protección frente a respuestas fuera de orden | El mismo view model/servicio de datos alimenta las siete tecnologías; los grids comerciales suelen tener APIs distintas por plataforma. |
| **Accesibilidad de serie** | Contraste en CI, HC/`forced-colors`, foco, teclado en grid y gráficos, axe en Playwright, documentación por control | Hacerlo criterio de publicación verificable es un diferenciador realizable. |
| **Documentación y ejemplos ejecutables** | Catálogo y view models compartidos; galería por tecnología compilada en CI; documentación versionada y matriz de paridad | No superior a la de un gran proveedor, pero sí honesta y verificada; muchos proyectos abiertos fallan aquí. |
| **Gobernanza abierta** | RFC, ADRs, CODEOWNERS, DCO/CLA claro, gates automáticos, releases reproducibles | Adopción en empresas con requisitos de auditoría y atracción de contribuyentes. |

### 15.2 Lo que Basalto NO puede ofrecer (y no promete)

- **Amplitud:** Syncfusion, DevExpress, Telerik y Xceed acumulan cientos de controles en décadas; Radzen, MudBlazor o Fluent UI for Blazor tienen decenas de componentes web maduros con comunidades grandes. Basalto 1.0 tiene 17 controles en web+WPF, 1.1 añade WinForms y 1.2 MAUI; no cubre Ribbon, Docking, Spreadsheet, Scheduler, informes ni editores.
- **Madurez del grid y de los gráficos:** el DataGrid comercial ofrece edición, filtrado, agrupación, agregados, exportación y años de casos límite. El de Basalto v1 es solo lectura, con binding/paginación/ordenación; edición y filtrado son v2. Los gráficos web de referencia tienen decenas de tipos y interacciones; Basalto v1 tiene línea/área/barras/donut/sparkline.
- **Rendimiento en todos los escenarios:** no prometemos ser más rápidos que nadie; publicamos presupuestos y método. En Blazor Server la latencia de red es una restricción física que ninguna librería elimina; en MAUI la accesibilidad y el rendimiento de canvas tienen límites de plataforma.
- **Soporte y SLA, certificaciones formales, comunidad, formación, integraciones y diseñadores visuales:** no existen en v1. La comunidad se construye; no se hereda.
- **Paridad total Razor estático:** en SSR sin JS hay degradaciones deliberadas y documentadas (ComboBox → `<select>`, sin tooltip flotante, sin virtualización, sin selección múltiple de celdas).

**Conclusión honesta:** Basalto compite en el eje **abierto, consistente entre tecnologías, ligero, accesible y bien documentado** para equipos que construyen aplicaciones de negocio con formularios, tablas y dashboards en más de una tecnología .NET, incluido el mundo Razor/Blazor. En 1.0 no iguala en cantidad ni profundidad a las suites de referencia; si la tesis se demuestra, la ampliación a edición/filtrado (v2) y a más controles tiene sentido.

---

## 16. Riesgos y sostenibilidad

| Riesgo | Impacto | Mitigación |
|---|---|---|
| **Coste de mantener siete tecnologías** | Alto: la mayoría de proyectos OSS mueren por alcance | Cinco implementaciones reales (web compartida + Hybrid puente), núcleo compartido, olas por versión (1.0 web+WPF, 1.1 WinForms, 1.2 MAUI), matriz de paridad honesta, política de "mantenimiento solo" si una tecnología pierde maintainers (se documenta, no se abandona en silencio), plantillas y guías por área |
| **Sobrepromesa de alcance** | Alto | Lista cerrada de 17 controles; estandartes acotados (grid solo lectura; tres tipos de gráfico); candidato a deslizarse (ComboBox) decidido con datos en M1; ningún control nuevo en 1.x hasta cerrar 1.2 |
| **Dependencia de pocos mantenedores / agotamiento** | Alto | ≥ 2 maintainers con escritura y ≥ 2 propietarios NuGet; áreas con revisores de respaldo; ADRs y documentación de arquitectura; release automatizado y capitán rotativo; sin SLA ni promesas de respuesta; presupuesto de tiempo explícito; reconocimiento y patrocinio opcional |
| **Calidad heterogénea de contribuciones** | Medio-alto | Gates automáticos (tests, a11y, ApiCompat, snapshots, tamaño WASM, paridad), CODEOWNERS por área, doble revisión en Core/API, definición de "terminado", RFC obligatorio para controles/API, `good first issue` acotadas, mentoría |
| **Divergencia de APIs y comportamiento entre tecnologías** | Medio | Núcleo con pruebas de contrato; paridad de marcado Blazor↔Razor; matriz de paridad generada; revisión de API; guía de nombres |
| **Cambios de plataforma** (.NET anual, MAUI, Blazor y WebView, navegadores, modo oscuro WinForms) | Medio | Línea base .NET 10 LTS; CI nocturna con .NET 11; sin APIs internas; encapsular experimentales; matriz de navegadores/WebView; política de TFMs publicada |
| **MAUI más caro y frágil** | Alto | Última ola; construcción sobre APIs públicas y composición de vistas; mínimo de handlers propios; Android + Windows en CI, iOS en nightly macOS; programa de device testers |
| **Accesibilidad del canvas MAUI y del modo estático** | Medio | Límites documentados, alternativas semánticas, checklist manual por release, nunca afirmar WCAG sin evidencia |
| **Regresiones de rendimiento** | Medio | Presupuestos en CI (incluido payload WASM y latencia Server), benchmarks históricos, aserciones de asignaciones |
| **Ambigüedad legal o de licencia** | Alto si se publica sin resolverla | Sección 14 con puertas explícitas: licencia y política de contribución antes del primer PR; `NOTICE`, escaneo de licencias, procedencia |
| **Cadena de suministro y seguridad** | Medio | Trusted Publishing OIDC, entorno protegido, acciones por SHA, Dependabot, CodeQL, secret scanning, 2FA obligatorio, DCO/CLA, revisión de assets web |
| **Documentación desactualizada** | Medio | Docs-as-code, matriz de paridad verificada, ejemplos compilados, docs versionadas por menor |
| **Financiación** | Medio | Costes bajos (CI gratuita en repos públicos, sin infraestructura); patrocinio opcional; sin soporte comercial ni dual-licensing antes de demanda validada; si se decide dual-licensing, hacerlo antes de aceptar contribuciones sin CLA |

---

## 17. Próximos pasos y decisiones abiertas

**Decisiones del promotor (bloqueantes o cuasi-bloqueantes)**
1. **Licencia confirmada: `0BSD`** (gratis, sin obligaciones). Falta publicar la **política de contribuciones** (DCO 1.1) antes de aceptar PRs externas. Modelo gratuito decidido: sin coste, sin claves, sin ediciones de pago y sin licenciamiento dual.
2. Confirmar el **alcance de 1.0** (web + WPF, con 1.1 WinForms y 1.2 MAUI) o la alternativa de 8 controles en las siete tecnologías.
3. Titularidad de la organización `basalto-ui`, cuenta NuGet y dominio (≥ 2 personas) y personas maintainers iniciales.

**Trabajo técnico inmediato**
4. Re-verificar disponibilidad de `basalto-ui` en GitHub y registrar organización y organización de NuGet; búsqueda formal de marca y dominio.
5. ADRs fundacionales: 0001 línea base .NET 10; 0002 núcleo headless y contratos de render/escena/SVG; 0003 formato de tokens y compilador (C#/XAML/CSS); 0004 theming por tecnología; 0005 estrategia web (componentes, JS mínimo, SSR estático); 0006 `GridDataEngine` y `IGridDataProvider`; 0007 strategy de virtualización por modelo de render; 0008 accesibilidad web y nativa; 0009 licencia y contribución; 0010 versionado y compatibilidad.
6. Spikes de M0 (timebox de una semana): grid virtualizado en Blazor Server con latencia simulada; fallback estático del DataGrid en Razor Pages; SVG de Chart con 5 × 100 000 puntos y presupuesto de tamaño WASM; popup/ComboBox en MAUI y WinForms; presupuesto de CSS/JS y `forced-colors`.
7. Esqueleto del repositorio con CI mínimo (build, tests de núcleo, `ThemeCompiler --verify`, bUnit, Playwright vacío) y galerías vacías.
8. Primer corte vertical: `Button` + `DataGrid` mínimo con `IGridDataProvider` en Blazor Server, Blazor WASM, Razor Pages y WPF, para calibrar el coste real por control y por tecnología antes de confirmar el calendario de M1–M2.
