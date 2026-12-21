using Basalto.Core.Charts;
using Basalto.Core.Rendering;
using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class DonutChartPageModel : PageModel
{
    public string Theme { get; private set; } = "system";

    public string BasicSvg { get; private set; } = string.Empty;
    public string GapSvg { get; private set; } = string.Empty;
    public string ThinSvg { get; private set; } = string.Empty;
    public string StartSvg { get; private set; } = string.Empty;
    public string NoLegendSvg { get; private set; } = string.Empty;
    public string TitledSvg { get; private set; } = string.Empty;

    public void OnGet(string? theme)
    {
        Theme = GalleryCatalog.NormalizeTheme(theme);

        BasicSvg = RenderDonut(BasicModel, 300, 300, "donut-basic");
        GapSvg = RenderDonut(BasicModel, 300, 300, "donut-gap", GapOptions);
        ThinSvg = RenderDonut(BasicModel, 300, 300, "donut-thin", ThinOptions);
        StartSvg = RenderDonut(BasicModel, 300, 300, "donut-start", StartOptions);
        NoLegendSvg = RenderDonut(BasicModel, 250, 250, "donut-nolegend", NoLegendOptions);
        TitledSvg = RenderDonut(TitledModel, 300, 300, "donut-title");
    }

    private static string RenderDonut(DonutChartModel model, double width, double height, string idPrefix, DonutChartLayoutOptions? options = null)
    {
        if (model is null || model.IsEmpty)
        {
            return string.Empty;
        }

        DonutChartLayout layout = DonutChartLayout.Create(model, width, height, options);
        RenderScene scene = DonutChartSceneBuilder.Build(layout);
        return SvgSceneRenderer.Render(scene, idPrefix);
    }

    private static readonly DonutSlice[] BasicSlices =
    [
        new("Web", 45),
        new("Móvil", 25),
        new("Tienda", 15),
        new("Partner", 10),
        new("Otros", 5),
    ];

    private static readonly DonutSlice[] TitledSlices =
    [
        new("Online", 60),
        new("Presencial", 30),
        new("Telefónico", 10),
    ];

    private DonutChartModel BasicModel => new(BasicSlices);
    private DonutChartModel TitledModel => new(TitledSlices, "Canales de venta 2024");

    private DonutChartLayoutOptions GapOptions => new(
        innerRadiusRatio: 0.6,
        gapDegrees: 4,
        startAngleDegrees: -90,
        showLegend: true);

    private DonutChartLayoutOptions ThinOptions => new(
        innerRadiusRatio: 0.8,
        gapDegrees: 0,
        startAngleDegrees: -90,
        showLegend: true);

    private DonutChartLayoutOptions StartOptions => new(
        innerRadiusRatio: 0.6,
        gapDegrees: 0,
        startAngleDegrees: 0,
        showLegend: true);

    private DonutChartLayoutOptions NoLegendOptions => new(
        innerRadiusRatio: 0.6,
        gapDegrees: 0,
        startAngleDegrees: -90,
        showLegend: false);
}
