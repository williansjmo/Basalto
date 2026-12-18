namespace Basalto.Core.Charts;

/// <summary>
/// Rendered geometry and resolved color for one donut slice.
/// </summary>
public sealed class DonutSliceLayout
{
    internal DonutSliceLayout(
        int sliceIndex,
        DonutSlice slice,
        double fraction,
        double startAngleDegrees,
        double sweepAngleDegrees,
        string colorToken)
    {
        SliceIndex = sliceIndex;
        Slice = slice;
        Fraction = fraction;
        StartAngleDegrees = startAngleDegrees;
        SweepAngleDegrees = sweepAngleDegrees;
        ColorToken = colorToken;
    }

    /// <summary>Gets the zero-based slice index in the model.</summary>
    public int SliceIndex { get; }

    /// <summary>Gets the source slice.</summary>
    public DonutSlice Slice { get; }

    /// <summary>Gets the label of the source slice.</summary>
    public string Label => Slice.Label;

    /// <summary>Gets the value of the source slice.</summary>
    public double Value => Slice.Value;

    /// <summary>Gets the slice share of the total in [0, 1], or zero when the total is zero.</summary>
    public double Fraction { get; }

    /// <summary>Gets the starting angle of the drawn arc in degrees.</summary>
    public double StartAngleDegrees { get; }

    /// <summary>Gets the angular sweep of the drawn arc in degrees. Zero for zero-value or gap-suppressed slices.</summary>
    public double SweepAngleDegrees { get; }

    /// <summary>Gets the ending angle of the drawn arc in degrees.</summary>
    public double EndAngleDegrees => StartAngleDegrees + SweepAngleDegrees;

    /// <summary>Gets the resolved color token (cycling through the eight data series tokens).</summary>
    public string ColorToken { get; }

    /// <summary>Gets a value indicating whether the slice has a positive drawn sweep.</summary>
    public bool IsVisible => SweepAngleDegrees > 0;
}
