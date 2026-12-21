namespace Basalto.Core.Rendering;

/// <summary>
/// A circle, used for point markers and progress indicators.
/// </summary>
public sealed class SceneCircle : SceneNode
{
    /// <summary>
    /// Initializes a circle node.
    /// </summary>
    /// <param name="center">Center point.</param>
    /// <param name="radius">Radius in DIP. Must be finite and positive.</param>
    /// <param name="fillToken">Optional fill color token. Cannot be empty or whitespace when provided.</param>
    /// <param name="fillOpacity">Fill opacity in 0..1. Defaults to 1.</param>
    /// <param name="stroke">Optional stroke.</param>
    /// <param name="title">Optional title.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="fillToken"/> is whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="radius"/> is not finite/positive or <paramref name="fillOpacity"/> is outside 0..1.</exception>
    public SceneCircle(
        ScenePoint center,
        double radius,
        string? fillToken = null,
        double fillOpacity = 1.0,
        SceneStroke? stroke = null,
        string? title = null)
        : base(title)
    {
        if (!double.IsFinite(radius) || radius <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(radius), radius, "Circle radius must be finite and greater than zero.");
        }

        SceneNodeValidation.ValidateOptionalToken(fillToken, nameof(fillToken));
        SceneNodeValidation.ValidateOpacity(fillOpacity, nameof(fillOpacity));

        Center = center;
        Radius = radius;
        FillToken = fillToken;
        FillOpacity = fillOpacity;
        Stroke = stroke;
    }

    /// <summary>Gets the center point.</summary>
    public ScenePoint Center { get; }

    /// <summary>Gets the radius in DIP.</summary>
    public double Radius { get; }

    /// <summary>Gets the optional fill color token.</summary>
    public string? FillToken { get; }

    /// <summary>Gets the fill opacity (0..1).</summary>
    public double FillOpacity { get; }

    /// <summary>Gets the optional stroke.</summary>
    public SceneStroke? Stroke { get; }
}
