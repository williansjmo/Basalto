using Basalto.Core.Rendering;

namespace Basalto.Core.Charts;

/// <summary>
/// Stateless hit testing for laid-out charts. Column/bar points are matched against their bar rectangles;
/// line/area points are matched against their rendered positions within a tolerance radius. Ties are resolved
/// in favor of the lowest series index and then the lowest point index.
/// </summary>
public static class ChartHitTester
{
    /// <summary>Default hit tolerance in DIP for line and area points.</summary>
    public const double DefaultTolerance = 12.0;

    /// <summary>
    /// Finds the closest chart point or bar to <paramref name="position"/> within <paramref name="tolerance"/>.
    /// </summary>
    /// <param name="layout">Chart layout to test against.</param>
    /// <param name="position">Position in layout scene coordinates.</param>
    /// <param name="tolerance">Non-negative hit tolerance in DIP. Defaults to <see cref="DefaultTolerance"/>.</param>
    /// <returns>The matching point, or <see langword="null"/> when no point is within tolerance or the chart is empty.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="tolerance"/> is not finite or is negative.</exception>
    public static ChartHitResult? HitTest(ChartLayout layout, ScenePoint position, double tolerance = DefaultTolerance)
    {
        ArgumentNullException.ThrowIfNull(layout);
        if (!double.IsFinite(tolerance) || tolerance < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(tolerance), tolerance, "Hit tolerance must be finite and non-negative.");
        }

        ChartPointLayout? best = null;
        double bestDistance = double.PositiveInfinity;
        foreach (ChartSeriesLayout series in layout.Series)
        {
            foreach (ChartPointLayout point in series.Points)
            {
                double distance = point.Bar is { } bar
                    ? bar.DistanceTo(position)
                    : Distance(position, point.Position);
                if (distance <= tolerance && distance < bestDistance)
                {
                    best = point;
                    bestDistance = distance;
                }
            }
        }

        return best is null ? null : new ChartHitResult(best, bestDistance);
    }

    /// <summary>
    /// Finds the closest chart point or bar to the coordinates (<paramref name="x"/>, <paramref name="y"/>).
    /// </summary>
    /// <param name="layout">Chart layout to test against.</param>
    /// <param name="x">Horizontal position in layout scene coordinates. Must be finite.</param>
    /// <param name="y">Vertical position in layout scene coordinates. Must be finite.</param>
    /// <param name="tolerance">Non-negative hit tolerance in DIP. Defaults to <see cref="DefaultTolerance"/>.</param>
    /// <returns>The matching point, or <see langword="null"/> when no point is within tolerance.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a coordinate is not finite or <paramref name="tolerance"/> is invalid.</exception>
    public static ChartHitResult? HitTest(ChartLayout layout, double x, double y, double tolerance = DefaultTolerance)
    {
        ArgumentNullException.ThrowIfNull(layout);
        return HitTest(layout, new ScenePoint(x, y), tolerance);
    }

    private static double Distance(ScenePoint a, ScenePoint b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return Math.Sqrt((dx * dx) + (dy * dy));
    }
}
