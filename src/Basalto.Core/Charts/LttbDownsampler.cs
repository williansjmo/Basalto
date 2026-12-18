namespace Basalto.Core.Charts;

/// <summary>
/// Reduces a chart point sequence to a target size with Largest-Triangle-Three-Buckets (LTTB) downsampling.
/// </summary>
/// <remarks>
/// The first and last points are always kept verbatim. Each interior output point is the candidate from its
/// bucket that maximizes the triangle area formed with the previously selected point and the average of the
/// next bucket, preserving spikes and visual shape. Ties select the first candidate in the bucket.
/// The algorithm is linear in the number of input points and does not assume sorted X values.
/// </remarks>
public static class LttbDownsampler
{
    /// <summary>
    /// Downsamples <paramref name="points"/> to at most <paramref name="targetCount"/> points.
    /// </summary>
    /// <param name="points">Input points in drawing order. Must not be null.</param>
    /// <param name="targetCount">Maximum number of output points. Must be at least one.</param>
    /// <returns>
    /// A read-only list in drawing order. When the input has no more than <paramref name="targetCount"/>
    /// points, all points are returned unchanged. A target of one returns the first point (or an empty list
    /// for an empty input); a target of two returns the first and last points.
    /// </returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="points"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="targetCount"/> is less than one.</exception>
    public static IReadOnlyList<ChartPoint> Downsample(IEnumerable<ChartPoint> points, int targetCount)
    {
        ArgumentNullException.ThrowIfNull(points);
        if (targetCount < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(targetCount), targetCount, "Target point count must be at least one.");
        }

        ChartPoint[] data = points.ToArray();
        if (targetCount >= data.Length)
        {
            return Array.AsReadOnly(data);
        }

        if (targetCount == 1)
        {
            return Array.AsReadOnly([data[0]]);
        }

        if (targetCount == 2)
        {
            return Array.AsReadOnly([data[0], data[^1]]);
        }

        ChartPoint[] sampled = new ChartPoint[targetCount];
        sampled[0] = data[0];
        sampled[^1] = data[^1];

        int interiorBucketCount = targetCount - 2;
        int interiorPointSpan = data.Length - 2;
        int selectedIndex = 0;

        for (int bucket = 0; bucket < interiorBucketCount; bucket++)
        {
            int rangeStart = BucketBoundary(bucket, interiorPointSpan, interiorBucketCount, data.Length);
            int rangeEnd = BucketBoundary(bucket + 1, interiorPointSpan, interiorBucketCount, data.Length);
            int averageStart = rangeEnd;
            int averageEnd = BucketBoundary(bucket + 2, interiorPointSpan, interiorBucketCount, data.Length);

            double averageX = 0;
            double averageY = 0;
            int averageCount = averageEnd - averageStart;
            for (int index = averageStart; index < averageEnd; index++)
            {
                averageX += data[index].X;
                averageY += data[index].Y;
            }

            averageX /= averageCount;
            averageY /= averageCount;

            ChartPoint anchor = data[selectedIndex];
            double maxArea = -1;
            int nextIndex = rangeStart;
            for (int index = rangeStart; index < rangeEnd; index++)
            {
                double area = TriangleArea(anchor, data[index], averageX, averageY);
                if (area > maxArea)
                {
                    maxArea = area;
                    nextIndex = index;
                }
            }

            selectedIndex = nextIndex;
            sampled[bucket + 1] = data[selectedIndex];
        }

        return Array.AsReadOnly(sampled);
    }

    private static int BucketBoundary(int boundaryIndex, int interiorPointSpan, int interiorBucketCount, int dataLength)
    {
        long boundary = 1L + (((long)boundaryIndex * interiorPointSpan) / interiorBucketCount);
        return boundary >= dataLength ? dataLength : (int)boundary;
    }

    private static double TriangleArea(ChartPoint anchor, ChartPoint candidate, double nextAverageX, double nextAverageY)
    {
        double area = Math.Abs(
            ((anchor.X - nextAverageX) * (candidate.Y - anchor.Y))
            - ((anchor.X - candidate.X) * (nextAverageY - anchor.Y)));
        return double.IsNaN(area) ? 0.0 : area;
    }
}
