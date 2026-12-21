namespace Basalto.Core.Charts;

/// <summary>
/// Result of a hit test against a rendered donut chart: the matched slice and its resolved layout data.
/// </summary>
public sealed class DonutChartHitResult
{
    internal DonutChartHitResult(DonutSliceLayout slice)
    {
        Slice = slice;
    }

    /// <summary>Gets the matched slice layout.</summary>
    public DonutSliceLayout Slice { get; }

    /// <summary>Gets the zero-based slice index.</summary>
    public int SliceIndex => Slice.SliceIndex;

    /// <summary>Gets the matched slice label.</summary>
    public string Label => Slice.Label;

    /// <summary>Gets the matched slice value.</summary>
    public double Value => Slice.Value;

    /// <summary>Gets the matched slice share of the total in [0, 1].</summary>
    public double Fraction => Slice.Fraction;

    /// <summary>Gets the matched slice color token.</summary>
    public string ColorToken => Slice.ColorToken;
}
