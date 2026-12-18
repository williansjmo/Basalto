namespace Basalto.Core.Charts;

/// <summary>
/// One labelled non-negative value of a donut chart.
/// </summary>
public sealed class DonutSlice
{
    /// <summary>
    /// Initializes a donut slice.
    /// </summary>
    /// <param name="label">Non-empty label used in legends, tooltips and accessibility text.</param>
    /// <param name="value">Finite non-negative slice value. Zero slices keep their label in the legend and table but draw no arc.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="label"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="label"/> is empty or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="value"/> is not finite or is negative.</exception>
    public DonutSlice(string label, double value)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(label);
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Donut slice values must be finite and non-negative.");
        }

        Label = label;
        Value = value;
    }

    /// <summary>Gets the slice label.</summary>
    public string Label { get; }

    /// <summary>Gets the non-negative slice value.</summary>
    public double Value { get; }
}
