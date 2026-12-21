using Basalto.Core.Charts;
using Basalto.Core.Rendering;
using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class ChartPageModel : PageModel
{
    public string Theme { get; private set; } = "system";

    public string LineSvg { get; private set; } = string.Empty;
    public string AreaSvg { get; private set; } = string.Empty;
    public string ColumnSvg { get; private set; } = string.Empty;
    public string BarSvg { get; private set; } = string.Empty;
    public string StackedSvg { get; private set; } = string.Empty;
    public string LogSvg { get; private set; } = string.Empty;
    public string TimeSvg { get; private set; } = string.Empty;

    public void OnGet(string? theme)
    {
        Theme = GalleryCatalog.NormalizeTheme(theme);

        LineSvg = RenderChart(LineModel, 600, 300, "chart-line");
        AreaSvg = RenderChart(AreaModel, 600, 300, "chart-area");
        ColumnSvg = RenderChart(ColumnModel, 600, 300, "chart-column");
        BarSvg = RenderChart(BarModel, 600, 350, "chart-bar");
        StackedSvg = RenderChart(StackedModel, 600, 300, "chart-stacked");
        LogSvg = RenderChart(LogModel, 600, 300, "chart-log", LogOptions);
        TimeSvg = RenderChart(TimeModel, 600, 300, "chart-time", TimeOptions);
    }

    private static string RenderChart(ChartModel model, double width, double height, string idPrefix, ChartLayoutOptions? options = null)
    {
        if (model is null || model.IsEmpty)
        {
            return string.Empty;
        }

        ChartLayout layout = ChartLayout.Create(model, width, height, options);
        RenderScene scene = ChartSceneBuilder.Build(layout);
        return SvgSceneRenderer.Render(scene, idPrefix);
    }

    private static readonly ChartSeries LineSeries1 = new("Producto A", new ChartPoint[]
    {
        new(1, 65), new(2, 59), new(3, 80), new(4, 81), new(5, 56), new(6, 55), new(7, 40), new(8, 30), new(9, 45), new(10, 60), new(11, 70), new(12, 85)
    });
    private static readonly ChartSeries LineSeries2 = new("Producto B", new ChartPoint[]
    {
        new(1, 28), new(2, 48), new(3, 40), new(4, 19), new(5, 86), new(6, 27), new(7, 90), new(8, 87), new(9, 30), new(10, 45), new(11, 50), new(12, 60)
    });

    private static readonly ChartSeries AreaSeries = new("Tráfico", new ChartPoint[]
    {
        new(1, 120), new(2, 132), new(3, 101), new(4, 134), new(5, 90), new(6, 230), new(7, 210), new(8, 240), new(9, 180), new(10, 150), new(11, 170), new(12, 190)
    });

    private static readonly ChartSeries ColumnSeries1 = new("Q1", new ChartPoint[]
    {
        new(0, 30), new(1, 45), new(2, 25), new(3, 50), new(4, 40)
    });
    private static readonly ChartSeries ColumnSeries2 = new("Q2", new ChartPoint[]
    {
        new(0, 20), new(1, 35), new(2, 30), new(3, 40), new(4, 50)
    });
    private static readonly ChartSeries ColumnSeries3 = new("Q3", new ChartPoint[]
    {
        new(0, 25), new(1, 40), new(2, 35), new(3, 45), new(4, 55)
    });

    private static readonly ChartSeries BarSeries1 = new("Ventas", new ChartPoint[]
    {
        new(0, 1200), new(1, 1900), new(2, 3000), new(3, 5000), new(4, 2300), new(5, 3400)
    });

    private static readonly ChartSeries StackedSeries1 = new("Directo", new ChartPoint[]
    {
        new(0, 120), new(1, 132), new(2, 101), new(3, 134)
    });
    private static readonly ChartSeries StackedSeries2 = new("Orgánico", new ChartPoint[]
    {
        new(0, 80), new(1, 92), new(2, 61), new(3, 94)
    });
    private static readonly ChartSeries StackedSeries3 = new("Referido", new ChartPoint[]
    {
        new(0, 30), new(1, 42), new(2, 21), new(3, 34)
    });

    private static readonly ChartSeries LogSeries = new("Crecimiento", new ChartPoint[]
    {
        new(1, 10), new(2, 100), new(3, 1000), new(4, 10000), new(5, 100000), new(6, 1000000)
    });

    private static readonly ChartSeries TimeSeries = new("Temperatura", new ChartPoint[]
    {
        new(DateTimeOffset.Parse("2024-01-01").ToUnixTimeMilliseconds(), 12.5),
        new(DateTimeOffset.Parse("2024-01-02").ToUnixTimeMilliseconds(), 13.2),
        new(DateTimeOffset.Parse("2024-01-03").ToUnixTimeMilliseconds(), 11.8),
        new(DateTimeOffset.Parse("2024-01-04").ToUnixTimeMilliseconds(), 14.1),
        new(DateTimeOffset.Parse("2024-01-05").ToUnixTimeMilliseconds(), 15.3),
        new(DateTimeOffset.Parse("2024-01-06").ToUnixTimeMilliseconds(), 16.0),
        new(DateTimeOffset.Parse("2024-01-07").ToUnixTimeMilliseconds(), 14.8),
        new(DateTimeOffset.Parse("2024-01-08").ToUnixTimeMilliseconds(), 13.5),
        new(DateTimeOffset.Parse("2024-01-09").ToUnixTimeMilliseconds(), 12.0),
        new(DateTimeOffset.Parse("2024-01-10").ToUnixTimeMilliseconds(), 11.2),
    });

    private static readonly IReadOnlyList<string> MonthCategories = ["Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic"];
    private static readonly IReadOnlyList<string> ProductCategories = ["Prod A", "Prod B", "Prod C", "Prod D", "Prod E"];
    private static readonly IReadOnlyList<string> DeptCategories = ["Mkt", "Dev", "Ventas", "RRHH", "Ops", "Fin"];

    private ChartModel LineModel => new([LineSeries1, LineSeries2], ChartKind.Line, false, "Ventas mensuales 2024", MonthCategories);
    private ChartModel AreaModel => new([AreaSeries], ChartKind.Area, false, "Tráfico web diario", MonthCategories);
    private ChartModel ColumnModel => new([ColumnSeries1, ColumnSeries2, ColumnSeries3], ChartKind.Column, false, "Ventas por producto", ProductCategories);
    private ChartModel BarModel => new([BarSeries1], ChartKind.Bar, false, "Presupuesto por departamento", DeptCategories);
    private ChartModel StackedModel => new([StackedSeries1, StackedSeries2, StackedSeries3], ChartKind.Area, true, "Ingresos apilados por trimestre", ["Q1", "Q2", "Q3", "Q4"]);
    private ChartModel LogModel => new([LogSeries], ChartKind.Line, false, "Crecimiento exponencial");
    private ChartModel TimeModel => new([TimeSeries], ChartKind.Line, false, "Serie temporal diaria");

    private ChartLayoutOptions LogOptions => new(
        xAxisKind: ChartAxisKind.Linear,
        yAxisKind: ChartAxisKind.Log,
        targetXTickCount: 6,
        targetYTickCount: 5);

    private ChartLayoutOptions TimeOptions => new(
        xAxisKind: ChartAxisKind.Time,
        yAxisKind: ChartAxisKind.Linear,
        targetXTickCount: 6,
        targetYTickCount: 5);
}
