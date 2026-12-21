# Sparkline

Mini gráfico ultra-compacto de **líneas, áreas o columnas** sin ejes ni leyenda, ideal para dashboards, tablas y tarjetas de resumen.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/sparkline` (interactiva)
- **Galería Razor:** `/controls/sparkline` (SVG estático)
- **Componente:** `Basalto.Blazor.Components.Sparkline`
- **Modelo:** `Basalto.Core.Charts.SparklineModel`
- **Opciones:** `Basalto.Core.Charts.SparklineLayoutOptions`
- **Núcleo:** `SparklineLayout`, `SparklineSceneBuilder`, `SparklineKind`, `SparklinePointLayout`

> **Alcance v1:** sin interactividad (tooltips, marcadores), sin línea base configurable para columnas, sin rango de valores dinámico.

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Model` | `SparklineModel?` | `null` | Modelo del sparkline (valores, título). |
| `Options` | `SparklineLayoutOptions?` | `null` | Opciones de layout (tipo, grosor, gap, márgenes). |
| `Width` | `double` | `160` | Ancho en píxeles del SVG. |
| `Height` | `double` | `40` | Alto en píxeles del SVG. |
| `AriaLabel` | `string?` | `null` | Nombre accesible (`aria-label`). |
| `Id` | `string?` | `null` | Identificador para `id` del SVG y prefix ARIA. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-sparkline` (la clase se fusiona con `ClassMerge`).

## SparklineModel

`SparklineModel` describe el sparkline de forma inmutable:

- `Values`: lista de valores `double` finitos en orden de dibujo.
- `Title`: título opcional.

```csharp
var model = new SparklineModel(
    values: new double[] { 12.5, 15.2, 18.1, 22.3, 25.7, 28.9, 30.1 },
    title: "CPU % última hora");
```

## SparklineLayoutOptions

Controla la apariencia:

- `Kind`: `Line`, `Area`, `Column`.
- `StrokeWidth`: grosor de trazo para línea/área (default `2`).
- `BarGapRatio`: separación entre columnas como fracción del slot [0, 1), default `0.2`.
- `Margins`: márgenes exteriores (`ChartMargins`, default 2px).

## Ejemplo Blazor

```razor
<Sparkline Model="_cpuModel"
           Options="_lineOptions"
           Width="200"
           Height="50"
           AriaLabel="Uso de CPU"
           Id="sparkline-cpu" />

@code {
    private static readonly SparklineModel _cpuModel = new(
        values: new double[] { 12.5, 15.2, 18.1, 22.3, 25.7, 28.9, 30.1, 28.5, 24.3, 20.1 },
        title: "CPU % última hora");

    private static readonly SparklineLayoutOptions _lineOptions = new(
        kind: SparklineKind.Line,
        strokeWidth: 2);
}
```

## Accesibilidad

- SVG con `role="img"`, `<title>` y `<desc>` generados automáticamente por `SparklineAccessibilitySummary` (título, descripción con primero/último/mín/máx y tabla índice/valor).
- Color referenciado como `var(--bsl-sparkline.series)` para herencia de tema.
- Foco visible y `forced-colors` (Alto Contraste) mediante tokens.
- Movimiento reducido respetado.

## CSS y tokens

Clases: `.bsl-sparkline`, `.bsl-sparkline__svg`.

Tokens en `themes/components.json`: `sparkline.*` (`strokeWidth`, `barGapRatio`, `areaFillOpacity`, `series`, `margins`).
