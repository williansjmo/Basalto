namespace Basalto.Core.Charts;

/// <summary>
/// Outer spacing around a cartesian chart in DIP. Axis labels and tick labels are drawn inside these margins.
/// </summary>
public readonly record struct ChartMargins
{
    /// <summary>
    /// Initializes chart margins.
    /// </summary>
    /// <param name="left">Left margin. Must be finite and zero or greater.</param>
    /// <param name="top">Top margin. Must be finite and zero or greater.</param>
    /// <param name="right">Right margin. Must be finite and zero or greater.</param>
    /// <param name="bottom">Bottom margin. Must be finite and zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a margin is not finite or is negative.</exception>
    public ChartMargins(double left, double top, double right, double bottom)
    {
        Validate(left, nameof(left));
        Validate(top, nameof(top));
        Validate(right, nameof(right));
        Validate(bottom, nameof(bottom));
        Left = left;
        Top = top;
        Right = right;
        Bottom = bottom;
    }

    /// <summary>Gets the left margin.</summary>
    public double Left { get; }

    /// <summary>Gets the top margin.</summary>
    public double Top { get; }

    /// <summary>Gets the right margin.</summary>
    public double Right { get; }

    /// <summary>Gets the bottom margin.</summary>
    public double Bottom { get; }

    /// <summary>Gets the total horizontal margin (<see cref="Left"/> plus <see cref="Right"/>).</summary>
    public double Horizontal => Left + Right;

    /// <summary>Gets the total vertical margin (<see cref="Top"/> plus <see cref="Bottom"/>).</summary>
    public double Vertical => Top + Bottom;

    /// <summary>Gets the default chart margins (<c>Left 56, Top 12, Right 16, Bottom 36</c>).</summary>
    public static ChartMargins Default => new(56, 12, 16, 36);

    private static void Validate(double value, string paramName)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Chart margins must be finite and non-negative.");
        }
    }
}
