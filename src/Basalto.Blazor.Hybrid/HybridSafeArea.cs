using System.Globalization;

namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Insets in device-independent pixels that keep content clear of host chrome, notches and system bars.
/// </summary>
public readonly record struct HybridSafeArea
{
    private readonly double _top;
    private readonly double _right;
    private readonly double _bottom;
    private readonly double _left;

    /// <summary>
    /// Initializes a new safe area.
    /// </summary>
    /// <param name="top">Top inset; must be finite and non-negative.</param>
    /// <param name="right">Right inset; must be finite and non-negative.</param>
    /// <param name="bottom">Bottom inset; must be finite and non-negative.</param>
    /// <param name="left">Left inset; must be finite and non-negative.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an inset is negative, NaN or infinite.</exception>
    public HybridSafeArea(double top, double right, double bottom, double left)
    {
        Validate(top, nameof(top));
        Validate(right, nameof(right));
        Validate(bottom, nameof(bottom));
        Validate(left, nameof(left));
        _top = top;
        _right = right;
        _bottom = bottom;
        _left = left;
    }

    /// <summary>No safe area insets.</summary>
    public static HybridSafeArea Zero => default;

    /// <summary>Gets the top inset.</summary>
    public double Top
    {
        get => _top;
        init
        {
            Validate(value, nameof(Top));
            _top = value;
        }
    }

    /// <summary>Gets the right inset.</summary>
    public double Right
    {
        get => _right;
        init
        {
            Validate(value, nameof(Right));
            _right = value;
        }
    }

    /// <summary>Gets the bottom inset.</summary>
    public double Bottom
    {
        get => _bottom;
        init
        {
            Validate(value, nameof(Bottom));
            _bottom = value;
        }
    }

    /// <summary>Gets the left inset.</summary>
    public double Left
    {
        get => _left;
        init
        {
            Validate(value, nameof(Left));
            _left = value;
        }
    }

    /// <summary>Gets the sum of the left and right insets.</summary>
    public double Horizontal => Left + Right;

    /// <summary>Gets the sum of the top and bottom insets.</summary>
    public double Vertical => Top + Bottom;

    /// <summary>
    /// Formats the insets as a CSS padding shorthand in <c>top right bottom left</c> order,
    /// using invariant culture and up to three decimal places.
    /// </summary>
    /// <returns>A CSS length list such as <c>12px 0 8px 0</c>.</returns>
    public string ToCssPadding() => string.Create(
        CultureInfo.InvariantCulture,
        $"{FormatLength(Top)} {FormatLength(Right)} {FormatLength(Bottom)} {FormatLength(Left)}");

    private static string FormatLength(double value)
    {
        double rounded = Math.Round(value, 3, MidpointRounding.AwayFromZero);
        if (rounded == 0)
        {
            return "0";
        }

        return string.Create(CultureInfo.InvariantCulture, $"{rounded:0.###}px");
    }

    private static void Validate(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value < 0)
        {
            throw new ArgumentOutOfRangeException(
                parameterName,
                value,
                "Safe area insets must be finite and non-negative.");
        }
    }
}
