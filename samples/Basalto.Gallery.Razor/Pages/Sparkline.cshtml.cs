using Basalto.Core.Charts;
using Basalto.Core.Rendering;
using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class SparklinePageModel : PageModel
{
    public string Theme { get; private set; } = "system";

    public string CpuSvg { get; private set; } = string.Empty;
    public string MemorySvg { get; private set; } = string.Empty;
    public string TrafficSvg { get; private set; } = string.Empty;
    public string DownloadsSvg { get; private set; } = string.Empty;
    public string SalesSvg { get; private set; } = string.Empty;
    public string ErrorsSvg { get; private set; } = string.Empty;
    public string ThickLineSvg { get; private set; } = string.Empty;
    public string TallAreaSvg { get; private set; } = string.Empty;
    public string SingleSvg { get; private set; } = string.Empty;

    public void OnGet(string? theme)
    {
        Theme = GalleryCatalog.NormalizeTheme(theme);

        CpuSvg = RenderSparkline(CpuModel, 200, 50, "sparkline-cpu", LineOptions);
        MemorySvg = RenderSparkline(MemoryModel, 200, 50, "sparkline-mem", LineOptions);
        TrafficSvg = RenderSparkline(TrafficModel, 200, 50, "sparkline-traffic", AreaOptions);
        DownloadsSvg = RenderSparkline(DownloadsModel, 200, 50, "sparkline-downloads", AreaOptions);
        SalesSvg = RenderSparkline(SalesModel, 200, 50, "sparkline-sales", ColumnOptions);
        ErrorsSvg = RenderSparkline(ErrorsModel, 200, 50, "sparkline-errors", ColumnOptions);
        ThickLineSvg = RenderSparkline(CpuModel, 200, 50, "sparkline-thick", ThickLineOptions);
        TallAreaSvg = RenderSparkline(TrafficModel, 200, 80, "sparkline-tall", AreaOptions);
        SingleSvg = RenderSparkline(SingleModel, 100, 50, "sparkline-single", LineOptions);
    }

    private static string RenderSparkline(SparklineModel model, double width, double height, string idPrefix, SparklineLayoutOptions? options = null)
    {
        if (model is null || model.IsEmpty)
        {
            return string.Empty;
        }

        SparklineLayout layout = SparklineLayout.Create(model, width, height, options);
        RenderScene scene = SparklineSceneBuilder.Build(layout);
        return SvgSceneRenderer.Render(scene, idPrefix);
    }

    private static readonly double[] CpuValues = [12.5, 15.2, 18.1, 22.3, 25.7, 28.9, 30.1, 28.5, 24.3, 20.1, 18.7, 15.8, 14.2, 13.5];
    private static readonly double[] MemoryValues = [1024, 1156, 1289, 1456, 1589, 1723, 1845, 1789, 1623, 1478, 1356, 1234, 1156, 1089];
    private static readonly double[] TrafficValues = [45, 52, 38, 61, 73, 89, 95, 87, 72, 58, 44, 39, 41, 48];
    private static readonly double[] DownloadsValues = [120, 145, 132, 167, 189, 201, 223, 210, 187, 156, 134, 128, 119, 125];
    private static readonly double[] SalesValues = [8, 12, 15, 9, 11, 14, 18, 16, 13, 10, 7, 9, 12, 14];
    private static readonly double[] ErrorsValues = [0, 1, 0, 2, 0, 0, 3, 1, 0, 0, 2, 0, 1, 0];

    private SparklineModel CpuModel => new(CpuValues);
    private SparklineModel MemoryModel => new(MemoryValues);
    private SparklineModel TrafficModel => new(TrafficValues);
    private SparklineModel DownloadsModel => new(DownloadsValues);
    private SparklineModel SalesModel => new(SalesValues);
    private SparklineModel ErrorsModel => new(ErrorsValues);
    private SparklineModel SingleModel => new([42]);

    private SparklineLayoutOptions LineOptions => new(SparklineKind.Line, strokeWidth: 2);
    private SparklineLayoutOptions AreaOptions => new(SparklineKind.Area, strokeWidth: 2);
    private SparklineLayoutOptions ColumnOptions => new(SparklineKind.Column, strokeWidth: 0, barGapRatio: 0.2);
    private SparklineLayoutOptions ThickLineOptions => new(SparklineKind.Line, strokeWidth: 3);
}
