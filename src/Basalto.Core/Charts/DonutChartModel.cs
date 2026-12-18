namespace Basalto.Core.Charts;

/// <summary>
/// Immutable donut chart description: optional title and an ordered list of non-negative labelled
/// slices. Slice order determines drawing order, legend order and token cycling.
/// </summary>
public sealed class DonutChartModel
{
    /// <summary>
    /// Initializes a donut chart model.
    /// </summary>
    /// <param name="slices">Slices in drawing and legend order. Entries must not be null.</param>
    /// <param name="title">Optional chart title. When provided it cannot be empty or whitespace.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="slices"/> is null.</exception>
    /// <exception cref="ArgumentException">
    /// Thrown when a slice entry is null, the sum of slice values overflows, or <paramref name="title"/> is whitespace.
    /// </exception>
    public DonutChartModel(IEnumerable<DonutSlice> slices, string? title = null)
    {
        ArgumentNullException.ThrowIfNull(slices);
        if (title is not null && string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Donut chart title cannot be empty or whitespace when provided.", nameof(title));
        }

        List<DonutSlice> snapshot = new();
        double total = 0;
        foreach (DonutSlice? entry in slices)
        {
            if (entry is null)
            {
                throw new ArgumentException("Donut chart slices cannot contain null entries.", nameof(slices));
            }

            snapshot.Add(entry);
            total += entry.Value;
            if (!double.IsFinite(total))
            {
                throw new ArgumentException("Donut chart slice values overflow the total.", nameof(slices));
            }
        }

        Slices = snapshot.AsReadOnly();
        Total = total;
        Title = title;
    }

    /// <summary>Gets the immutable slices in drawing and legend order.</summary>
    public IReadOnlyList<DonutSlice> Slices { get; }

    /// <summary>Gets the sum of all slice values, or zero when there are no slices.</summary>
    public double Total { get; }

    /// <summary>Gets the optional chart title, or <see langword="null"/> when none was provided.</summary>
    public string? Title { get; }

    /// <summary>Gets the number of slices.</summary>
    public int SliceCount => Slices.Count;

    /// <summary>Gets a value indicating whether the model has no slices.</summary>
    public bool IsEmpty => Slices.Count == 0;
}
