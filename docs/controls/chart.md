# Chart

Gráfico cartesiano de **líneas, áreas, columnas y barras** con ejes lineales, logarítmicos, temporales o categóricos, leyenda, apilado opcional y accesibilidad completa.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/chart` (interactiva)
- **Galería Razor:** `/controls/chart` (SVG estático)
- **Componente:** `Basalto.Blazor.Components.Chart`
- **Modelo:** `Basalto.Core.Charts.ChartModel`
- **Opciones:** `Basalto.Core.Charts.ChartLayoutOptions`
- **Núcleo:** `ChartLayout`, `ChartSceneBuilder`, `ChartLayoutOptions`, `ChartAxisKind`, `Scale`, `TickGenerator`

> **Alcance v1:** sin interactividad (tooltips, zoom, pan, selección de series), sin anotaciones ni streaming. El eje X categórico usa las categorías del modelo; el eje temporal requiere puntos con `X` en milisegundos Unix.

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Model` | `ChartModel?` | `null` | Modelo del gráfico (series, tipo, apilado, título, categorías). |
| `Options` | `ChartLayoutOptions?` | `null` | Opciones de layout (ejes, márgenes, ticks, leyenda). |
| `Width` | `double` | `600` | Ancho en píxeles del SVG. |
| `Height` | `double` | `300` | Alto en píxeles del SVG. |
| `AriaLabel` | `string?` | `null` | Nombre accesible (`aria-label`). |
| `Id` | `string?` | `null` | Identificador para `id` del SVG y prefix ARIA. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-chart` (la clase se fusiona con `ClassMerge`).

## ChartModel

`ChartModel` describe el gráfico de forma inmutable:

- `Kind`: `Line`, `Area`, `Column`, `Bar`.
- `IsStacked`: `true` para apilar series (no compatible con `Line`).
- `Title`: título opcional.
- `Categories`: etiquetas categóricas opcionales para el eje X.
- `Series`: lista de `ChartSeries` (nombre + puntos `ChartPoint` con `X`, `Y`).

```csharp
var model = new ChartModel(
    series: new[]
    {
        new ChartSeries("Ventas", new ChartPoint[] { new(1, 100), new(2, 150), new(3, 120) }),
        new ChartSeries("Gastos", new ChartPoint[] { new(1, 80), new(2, 90), new(3, 110) }),
    },
    kind: ChartKind.Line,
    stacked: false,
    title: "Ventas vs Gastos",
    categories: new[] { "Ene", "Feb", "Mar" });
```

## ChartLayoutOptions

Controla el layout del gráfico:

- `XAxisKind` / `YAxisKind`: `Auto`, `Linear`, `Log`, `Time`, `Category`.
- `Margins`: márgenes exteriores (`ChartMargins`).
- `TargetXTickCount` / `TargetYTickCount`: nº de ticks objetivo (1-20).
- `CategoryPadding`: padding interno para ejes categóricos [0, 1).
- `ShowLegend`: muestra leyenda si hay series.

## Ejemplo Blazor

```razor
<Chart Model="_salesModel"
       Options="_layoutOptions"
       Width="700"
       Height="400"
       AriaLabel="Ventas mensuales"
       Id="chart-sales" />

@code {
    private static readonly ChartModel _salesModel = new(
        series: new[]
        {
            new ChartSeries("2023", new ChartPoint[] { new(1, 65), new(2, 59), new(3, 80), new(4, 81) }),
            new ChartSeries("2024", new ChartPoint[] { new(1, 28), new(2, 48), new(3, 40), new(4, 19) }),
        },
        kind: ChartKind.Line,
        title: "Ventas mensuales",
        categories: new[] { "Ene", "Feb", "Mar", "Abr" });

    private static readonly ChartLayoutOptions _layoutOptions = new(
        xAxisKind: ChartAxisKind.Category,
        yAxisKind: ChartAxisKind.Linear,
        targetXTickCount: 6,
        targetYTickCount: 5);
}
```

## Accesibilidad

- SVG con `role="img"`, `<title>` y `<desc>` generados automáticamente por `ChartAccessibilitySummary` (título, descripción y tabla de datos por categoría).
- Colores referenciados como `var(--bsl-chart.series.N)` para herencia de tema.
- Foco visible y `forced-colors` (Alto Contraste) mediante tokens.
- Movimiento reducido respetado (`prefers-reduced-motion: reduce`).

## CSS y tokens

Clases: `.bsl-chart`, `.bsl-chart__svg`.

Tokens en `themes/components.json`: `chart.*` (`series.1-8`, `grid`, `axis`, `tickLabel`, `text`, `areaFillOpacity`, `strokeWidth`, `pointRadius`, `legendSwatchSize`, `legendSwatchRadius`, `titleFontSize`, `labelFontSize`).
