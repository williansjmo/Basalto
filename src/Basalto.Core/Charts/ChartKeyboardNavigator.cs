namespace Basalto.Core.Charts;

/// <summary>
/// Pure keyboard navigation over laid-out chart points: Left/Right move within the current series,
/// Up/Down move between non-empty series, and Home/End jump to the first/last point of the current series.
/// Navigation clamps at the edges and never wraps.
/// </summary>
/// <remarks>
/// The navigator is stateless and thread-safe. An empty chart yields an unhandled result with no target.
/// </remarks>
public static class ChartKeyboardNavigator
{
    /// <summary>
    /// Computes the effect of pressing a chart navigation key.
    /// </summary>
    /// <param name="layout">Chart layout providing the series and points.</param>
    /// <param name="current">Current active point, or <see langword="null"/> when nothing is active yet.</param>
    /// <param name="key">Navigation key pressed.</param>
    /// <returns>The target point and whether the key was handled.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="key"/> is undefined or <paramref name="current"/> has a negative index.</exception>
    public static ChartNavigationResult Move(ChartLayout layout, ChartPointReference? current, ChartKey key)
    {
        ArgumentNullException.ThrowIfNull(layout);
        if (!Enum.IsDefined(key))
        {
            throw new ArgumentOutOfRangeException(nameof(key), key, "Unknown chart navigation key.");
        }

        if (current is { } currentReference && (currentReference.SeriesIndex < 0 || currentReference.PointIndex < 0))
        {
            throw new ArgumentOutOfRangeException(nameof(current), current, "Chart point indices cannot be negative.");
        }

        if (layout.Series.Count == 0)
        {
            return new ChartNavigationResult(null, false);
        }

        int seriesIndex;
        int pointIndex;
        if (current is null)
        {
            seriesIndex = FirstNonEmptySeries(layout, 0, 1);
            if (seriesIndex < 0)
            {
                return new ChartNavigationResult(null, false);
            }

            pointIndex = 0;
        }
        else
        {
            ChartPointReference reference = current.Value;
            int requestedSeries = Math.Min(reference.SeriesIndex, layout.Series.Count - 1);
            seriesIndex = layout.Series[requestedSeries].Points.Count > 0
                ? requestedSeries
                : FirstNonEmptySeries(layout, requestedSeries, 1);
            if (seriesIndex < 0)
            {
                seriesIndex = FirstNonEmptySeries(layout, Math.Min(requestedSeries, layout.Series.Count - 1), -1);
            }

            if (seriesIndex < 0)
            {
                return new ChartNavigationResult(null, false);
            }

            pointIndex = Math.Min(reference.PointIndex, layout.Series[seriesIndex].Points.Count - 1);
        }

        switch (key)
        {
            case ChartKey.Left:
                pointIndex = Math.Max(0, pointIndex - 1);
                break;
            case ChartKey.Right:
                pointIndex = Math.Min(layout.Series[seriesIndex].Points.Count - 1, pointIndex + 1);
                break;
            case ChartKey.Up:
                {
                    int targetSeries = FirstNonEmptySeries(layout, seriesIndex - 1, -1);
                    if (targetSeries >= 0)
                    {
                        seriesIndex = targetSeries;
                        pointIndex = Math.Min(pointIndex, layout.Series[seriesIndex].Points.Count - 1);
                    }

                    break;
                }

            case ChartKey.Down:
                {
                    int targetSeries = FirstNonEmptySeries(layout, seriesIndex + 1, 1);
                    if (targetSeries >= 0)
                    {
                        seriesIndex = targetSeries;
                        pointIndex = Math.Min(pointIndex, layout.Series[seriesIndex].Points.Count - 1);
                    }

                    break;
                }

            case ChartKey.Home:
                pointIndex = 0;
                break;
            case ChartKey.End:
                pointIndex = layout.Series[seriesIndex].Points.Count - 1;
                break;
        }

        return new ChartNavigationResult(new ChartPointReference(seriesIndex, pointIndex), true);
    }

    private static int FirstNonEmptySeries(ChartLayout layout, int start, int step)
    {
        for (int i = start; i >= 0 && i < layout.Series.Count; i += step)
        {
            if (layout.Series[i].Points.Count > 0)
            {
                return i;
            }
        }

        return -1;
    }
}
