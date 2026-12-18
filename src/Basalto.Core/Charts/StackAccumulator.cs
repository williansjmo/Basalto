namespace Basalto.Core.Charts;

/// <summary>
/// Computes stacked base/top extents for series, independently per horizontal value and sign.
/// </summary>
/// <remarks>
/// <para>
/// Series are accumulated in input order, bottom to top, and points keep their original order within each
/// series. For every distinct X value, non-negative values (including zero) stack upward from zero and
/// negative values stack downward from zero, so positive and negative totals never mix. Points from different
/// series only stack when their X values are exactly equal; missing X values contribute nothing.
/// </para>
/// <para>
/// Duplicate X values within a single series are rejected because they make the visual stacking of that
/// series ambiguous. The input series and points are not modified.
/// </para>
/// </remarks>
public static class StackAccumulator
{
    /// <summary>
    /// Accumulates series into stacked points.
    /// </summary>
    /// <param name="series">Series in bottom-to-top stacking order. Must not contain null entries.</param>
    /// <returns>
    /// A read-only list with one read-only list of <see cref="StackedPoint"/> per input series, in the same
    /// order as the input. Empty series produce empty inner lists.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="series"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when an entry of <paramref name="series"/> is null or a series contains duplicate X values.</exception>
    /// <exception cref="OverflowException">Thrown when accumulating a value produces a non-finite stacked bound.</exception>
    public static IReadOnlyList<IReadOnlyList<StackedPoint>> Accumulate(IEnumerable<ChartSeries> series)
    {
        ArgumentNullException.ThrowIfNull(series);

        List<IReadOnlyList<StackedPoint>> result = new();
        Dictionary<double, double> positiveTotals = new();
        Dictionary<double, double> negativeTotals = new();
        int seriesIndex = 0;

        foreach (ChartSeries? entry in series)
        {
            if (entry is null)
            {
                throw new ArgumentException("Stacked series cannot contain null entries.", nameof(series));
            }

            IReadOnlyList<ChartPoint> points = entry.Points;
            List<StackedPoint> stacked = new(points.Count);
            HashSet<double> seenX = new(points.Count);
            for (int pointIndex = 0; pointIndex < points.Count; pointIndex++)
            {
                ChartPoint point = points[pointIndex];
                if (!seenX.Add(point.X))
                {
                    throw new ArgumentException(
                        $"Series '{entry.Name}' contains more than one point with X = {point.X:R}.",
                        nameof(series));
                }

                if (point.Y < 0)
                {
                    negativeTotals.TryGetValue(point.X, out double currentTop);
                    double baseValue = currentTop + point.Y;
                    if (!double.IsFinite(baseValue))
                    {
                        throw new OverflowException(
                            $"Stacking series '{entry.Name}' at X = {point.X:R} produced a non-finite negative bound.");
                    }

                    negativeTotals[point.X] = baseValue;
                    stacked.Add(new StackedPoint(seriesIndex, pointIndex, point, baseValue, currentTop));
                }
                else
                {
                    positiveTotals.TryGetValue(point.X, out double currentBase);
                    double top = currentBase + point.Y;
                    if (!double.IsFinite(top))
                    {
                        throw new OverflowException(
                            $"Stacking series '{entry.Name}' at X = {point.X:R} produced a non-finite positive bound.");
                    }

                    positiveTotals[point.X] = top;
                    stacked.Add(new StackedPoint(seriesIndex, pointIndex, point, currentBase, top));
                }
            }

            result.Add(stacked.AsReadOnly());
            seriesIndex++;
        }

        return result.AsReadOnly();
    }
}
