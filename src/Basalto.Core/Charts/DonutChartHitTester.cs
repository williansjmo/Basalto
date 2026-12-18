using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Stateless hit testing for laid-out donut charts: positions inside the annulus match the visible
/// slice whose angular span contains them. Boundaries between adjacent slices resolve to the later
/// slice, and positions in gaps, within the hole or outside the ring return <see langword="null"/>.
/// </summary>
public static class DonutChartHitTester
{
    /// <summary>
    /// Finds the donut slice under <paramref name="position"/>.
    /// </summary>
    /// <param name="layout">Donut layout to test against.</param>
    /// <param name="position">Position in layout scene coordinates.</param>
    /// <returns>The matching slice, or <see langword="null"/> when the position is not inside a visible slice.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static DonutChartHitResult? HitTest(DonutChartLayout layout, ScenePoint position)
    {
        ArgumentNullException.ThrowIfNull(layout);
        if (layout.OuterRadius <= 0 || layout.InnerRadius <= 0 || layout.InnerRadius >= layout.OuterRadius)
        {
            return null;
        }

        double dx = position.X - layout.Center.X;
        double dy = position.Y - layout.Center.Y;
        double distance = Math.Sqrt((dx * dx) + (dy * dy));
        if (distance < layout.InnerRadius || distance > layout.OuterRadius)
        {
            return null;
        }

        double angle = Math.Atan2(dy, dx) * (180.0 / Math.PI);
        foreach (DonutSliceLayout slice in layout.Slices)
        {
            if (!slice.IsVisible)
            {
                continue;
            }

            if (slice.SweepAngleDegrees >= 360.0)
            {
                return new DonutChartHitResult(slice);
            }

            double relative = NormalizeDegrees(angle - slice.StartAngleDegrees);
            if (relative < slice.SweepAngleDegrees)
            {
                return new DonutChartHitResult(slice);
            }
        }

        return null;
    }

    /// <summary>
    /// Finds the donut slice under the coordinates (<paramref name="x"/>, <paramref name="y"/>).
    /// </summary>
    /// <param name="layout">Donut layout to test against.</param>
    /// <param name="x">Horizontal position in layout scene coordinates. Must be finite.</param>
    /// <param name="y">Vertical position in layout scene coordinates. Must be finite.</param>
    /// <returns>The matching slice, or <see langword="null"/> when the position is not inside a visible slice.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a coordinate is not finite.</exception>
    public static DonutChartHitResult? HitTest(DonutChartLayout layout, double x, double y)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return HitTest(layout, new ScenePoint(x, y));
    }

    private static double NormalizeDegrees(double degrees)
    {
        double normalized = degrees % 360.0;
        return normalized < 0 ? normalized + 360.0 : normalized;
    }
}
