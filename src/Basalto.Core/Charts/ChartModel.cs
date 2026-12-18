namespace Basalto.Core.Charts;

/// <summary>
/// Immutable chart description: visual kind, stacking mode, optional title and category labels,
/// and an ordered list of unique named series.
/// </summary>
public sealed class ChartModel
{
    /// <summary>
    /// Initializes a chart model.
    /// </summary>
    /// <param name="series">Series in drawing and legend order. Entries must not be null and their names must be unique (ordinal comparison).</param>
    /// <param name="kind">Visual form of the series.</param>
    /// <param name="stacked">Whether series values are stacked. Stacking is not supported for <see cref="ChartKind.Line"/>.</param>
    /// <param name="title">Optional chart title. When provided it cannot be null, empty or whitespace.</param>
    /// <param name="categories">Optional category labels. Labels cannot be null, empty or whitespace.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="series"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a series entry is null, series names are duplicated, <paramref name="stacked"/> is used with
    /// <see cref="ChartKind.Line"/>, or <paramref name="title"/> is whitespace.
    /// </exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="kind"/> is not a defined <see cref="ChartKind"/> value.</exception>
    public ChartModel(
        IEnumerable<ChartSeries> series,
        ChartKind kind = ChartKind.Line,
        bool stacked = false,
        string? title = null,
        IReadOnlyList<string>? categories = null)
    {
        ArgumentNullException.ThrowIfNull(series);
        if (!Enum.IsDefined(kind))
        {
            throw new ArgumentOutOfRangeException(nameof(kind), kind, "Unknown chart kind.");
        }

        if (stacked && kind == ChartKind.Line)
        {
            throw new ArgumentException("Line charts cannot be stacked; use ChartKind.Area instead.", nameof(stacked));
        }

        if (title is not null && string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Chart title cannot be empty or whitespace when provided.", nameof(title));
        }

        List<ChartSeries> snapshot = new();
        HashSet<string> names = new(StringComparer.Ordinal);
        long pointCount = 0;
        foreach (ChartSeries? entry in series)
        {
            if (entry is null)
            {
                throw new ArgumentException("Chart series cannot contain null entries.", nameof(series));
            }

            if (!names.Add(entry.Name))
            {
                throw new ArgumentException($"Chart series names must be unique; '{entry.Name}' is duplicated.", nameof(series));
            }

            snapshot.Add(entry);
            pointCount += entry.Points.Count;
        }

        List<string> categorySnapshot = new();
        if (categories is not null)
        {
            for (int i = 0; i < categories.Count; i++)
            {
                string? label = categories[i];
                if (string.IsNullOrWhiteSpace(label))
                {
                    throw new ArgumentException("Category labels cannot be null, empty or whitespace.", nameof(categories));
                }

                categorySnapshot.Add(label);
            }
        }

        Series = snapshot.AsReadOnly();
        Categories = categorySnapshot.AsReadOnly();
        Kind = kind;
        IsStacked = stacked;
        Title = title;
        PointCount = pointCount;
    }

    /// <summary>Gets the visual form of the series.</summary>
    public ChartKind Kind { get; }

    /// <summary>Gets a value indicating whether series values are stacked.</summary>
    public bool IsStacked { get; }

    /// <summary>Gets the optional chart title, or <see langword="null"/> when none was provided.</summary>
    public string? Title { get; }

    /// <summary>Gets the immutable series list in drawing and legend order.</summary>
    public IReadOnlyList<ChartSeries> Series { get; }

    /// <summary>Gets the immutable category labels, or an empty list when none were provided.</summary>
    public IReadOnlyList<string> Categories { get; }

    /// <summary>Gets the number of series.</summary>
    public int SeriesCount => Series.Count;

    /// <summary>Gets the total number of points across all series.</summary>
    public long PointCount { get; }

    /// <summary>Gets a value indicating whether the chart has no points to draw.</summary>
    public bool IsEmpty => PointCount == 0;
}
