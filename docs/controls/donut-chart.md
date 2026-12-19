# DonutChart

Gráfico de anillo (donut) con leyenda, porcentajes y resumen accesible. Soporta radio interno configurable, separación angular entre porciones, ángulo de inicio personalizable y leyenda opcional.

- **Estado:** Preview en Blazor (Server / WASM / Hybrid); estático en Razor SSR.
- **Galería Blazor:** `/controls/donut-chart` (interactiva)
- **Galería Razor:** `/controls/donut-chart` (SVG estático)
- **Componente:** `Basalto.Blazor.Components.DonutChart`
- **Modelo:** `Basalto.Core.Charts.DonutChartModel`
- **Opciones:** `Basalto.Core.Charts.DonutChartLayoutOptions`
- **Núcleo:** `DonutChartLayout`, `DonutChartSceneBuilder`, `DonutSlice`, `DonutSliceLayout`

> **Alcance v1:** sin interactividad (tooltips, selección de porciones, animaciones de entrada), sin porciones explotadas ni drill-down.

## Parámetros

| Parámetro | Tipo | Predeterminado | Descripción |
|---|---|---|---|
| `Model` | `DonutChartModel?` | `null` | Modelo del gráfico (porciones, título). |
| `Options` | `DonutChartLayoutOptions?` | `null` | Opciones de layout (radio interno, gap, ángulo inicio, leyenda). |
| `Width` | `double` | `300` | Ancho en píxeles del SVG. |
| `Height` | `double` | `300` | Alto en píxeles del SVG. |
| `AriaLabel` | `string?` | `null` | Nombre accesible (`aria-label`). |
| `Id` | `string?` | `null` | Identificador para `id` del SVG y prefix ARIA. |

Los atributos adicionales se renderizan sobre la raíz `.bsl-donutchart` (la clase se fusiona con `ClassMerge`).

## DonutChartModel

`DonutChartModel` describe el gráfico de forma inmutable:

- `Slices`: lista de `DonutSlice` (etiqueta, valor ≥ 0).
- `Title`: título opcional.
- `Total`: suma de valores (calculada automáticamente).

```csharp
var model = new DonutChartModel(
    slices: new[]
    {
        new DonutSlice("Web", 45),
        new DonutSlice("Móvil", 25),
        new DonutSlice("Tienda", 15),
        new DonutSlice("Partner", 10),
        new DonutSlice("Otros", 5),
    },
    title: "Canales de venta 2024");
```

## DonutChartLayoutOptions

Controla la geometría del anillo:

- `InnerRadiusRatio`: ratio radio interno/externo (0, 1), default `0.6`.
- `GapDegrees`: separación angular entre porciones en grados [0, 360), default `0`.
- `StartAngleDegrees`: ángulo de inicio (0 = 3 en punto, -90 = 12 en punto), default `-90`.
- `ShowLegend`: muestra leyenda si hay porciones, default `true`.
- `Margins`: márgenes exteriores (`ChartMargins`).

## Ejemplo Blazor

```razor
<DonutChart Model="_channelModel"
            Options="_layoutOptions"
            Width="350"
            Height="350"
            AriaLabel="Distribución de canales"
            Id="donut-channels" />

@code {
    private static readonly DonutChartModel _channelModel = new(
        slices: new[]
        {
            new DonutSlice("Web", 45),
            new DonutSlice("Móvil", 25),
            new DonutSlice("Tienda", 15),
            new DonutSlice("Partner", 10),
            new DonutSlice("Otros", 5),
        },
        title: "Canales de venta 2024");

    private static readonly DonutChartLayoutOptions _layoutOptions = new(
        innerRadiusRatio: 0.6,
        gapDegrees: 4,
        startAngleDegrees: -90,
        showLegend: true);
}
```

## Accesibilidad

- SVG con `role="img"`, `<title>` y `<desc>` generados automáticamente por `DonutChartAccessibilitySummary` (título, descripción y tabla porción/valor/porcentaje).
- Colores referenciados como `var(--bsl-chart.series.N)` para herencia de tema.
- Foco visible y `forced-colors` (Alto Contraste) mediante tokens.
- Movimiento reducido respetado.

## CSS y tokens

Clases: `.bsl-donutchart`, `.bsl-donutchart__svg`.

Tokens en `themes/components.json`: `donutChart.*` (`innerRadiusRatio`, `gapDegrees`, `startAngleDegrees`, `degreesPerArcSegment`, `legendSwatchSize`, `legendSwatchRadius`, `titleFontSize`, `labelFontSize`, `text`).
