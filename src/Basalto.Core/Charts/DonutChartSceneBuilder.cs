using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Core.Charts;

/// <summary>
/// Builds a theme-neutral <see cref="RenderScene"/> from a <see cref="DonutChartLayout"/>: one filled
/// annular polygon per visible slice, optional title and slice legend. Slice arcs are approximated with
/// polyline segments, so the scene works with every native canvas and with <see cref="SvgSceneRenderer"/>.
/// </summary>
public static class DonutChartSceneBuilder
{
    /// <summary>Color token used for the title and legend labels.</summary>
    public const string PrimaryTextColorToken = "color.onSurface.primary";

    private const double LegendSwatchSize = 10;
    private const double LegendSwatchRadius = 2;
    private const double DegreesPerArcSegment = 5.625;

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/>, including accessible title and description.
    /// </summary>
    /// <param name="layout">Donut layout to render.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static RenderScene Build(DonutChartLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return Build(layout, DonutChartAccessibilitySummary.Create(layout));
    }

    /// <summary>
    /// Builds the render scene for <paramref name="layout"/> using a previously computed accessibility
    /// summary for the scene title and description.
    /// </summary>
    /// <param name="layout">Donut layout to render.</param>
    /// <param name="accessibility">Accessibility summary of the same layout.</param>
    /// <returns>The immutable scene in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> or <paramref name="accessibility"/> is null.</exception>
    public static RenderScene Build(DonutChartLayout layout, DonutChartAccessibilitySummary accessibility)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ArgumentNullException.ThrowIfNull(accessibility);

        List<SceneNode> nodes = new();
        bool ringValid = layout.OuterRadius > 0
            && layout.InnerRadius > 0
            && layout.InnerRadius < layout.OuterRadius;
        if (ringValid)
        {
            foreach (DonutSliceLayout slice in layout.Slices)
            {
                if (!slice.IsVisible)
                {
                    continue;
                }

                nodes.Add(BuildSlice(layout, slice));
            }
        }

        if (layout.TitleBounds is { } titleBounds && layout.Model.Title is not null)
        {
            nodes.Add(new SceneText(
                layout.Model.Title,
                new ScenePoint(titleBounds.Left, titleBounds.CenterY),
                DesignTokens.FontSizeSubtitle,
                PrimaryTextColorToken,
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle,
                SceneFontWeight.SemiBold));
        }

        foreach (ChartLegendItem item in layout.LegendItems)
        {
            SceneRect swatch = new(
                item.Bounds.Left,
                item.Bounds.CenterY - (LegendSwatchSize / 2.0),
                LegendSwatchSize,
                LegendSwatchSize);
            nodes.Add(new SceneRectangle(
                swatch,
                item.ColorToken,
                cornerRadius: LegendSwatchRadius,
                title: item.Label));
            nodes.Add(new SceneText(
                item.Label,
                new ScenePoint(item.Bounds.Left + 16, item.Bounds.CenterY),
                DesignTokens.FontSizeLabel,
                PrimaryTextColorToken,
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle));
        }

        return new RenderScene(
            new SceneSize(layout.Width, layout.Height),
            nodes,
            accessibility.Title,
            accessibility.Description);
    }

    private static ScenePolyline BuildSlice(DonutChartLayout layout, DonutSliceLayout slice)
    {
        int segments = Math.Max(1, (int)Math.Ceiling(Math.Abs(slice.SweepAngleDegrees) / DegreesPerArcSegment));
        List<ScenePoint> points = new((segments + 1) * 2);
        for (int i = 0; i <= segments; i++)
        {
            double angle = slice.StartAngleDegrees + ((slice.SweepAngleDegrees * i) / segments);
            points.Add(PointAt(layout.Center, layout.OuterRadius, angle));
        }

        for (int i = segments; i >= 0; i--)
        {
            double angle = slice.StartAngleDegrees + ((slice.SweepAngleDegrees * i) / segments);
            points.Add(PointAt(layout.Center, layout.InnerRadius, angle));
        }

        string title =
            $"{slice.Label}: {ChartLayout.FormatNumber(slice.Value)} ({DonutChartLayout.FormatPercent(slice.Fraction)})";
        return new ScenePolyline(
            points,
            fillToken: slice.ColorToken,
            fillOpacity: 1.0,
            isClosed: true,
            title: title);
    }

    private static ScenePoint PointAt(ScenePoint center, double radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180.0;
        return new ScenePoint(
            center.X + (radius * Math.Cos(radians)),
            center.Y + (radius * Math.Sin(radians)));
    }
}
