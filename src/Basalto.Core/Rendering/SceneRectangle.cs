namespace Basalto.Core.Rendering;

/// <summary>
/// A filled and/or stroked axis-aligned rectangle, optionally with rounded corners.
/// </summary>
public sealed class SceneRectangle : SceneNode
{
    /// <summary>
    /// Initializes a rectangle node.
    /// </summary>
    /// <param name="bounds">Rectangle geometry in DIP.</param>
    /// <param name="fillToken">Optional fill color token. Cannot be empty or whitespace when provided.</param>
    /// <param name="fillOpacity">Fill opacity in 0..1. Defaults to 1.</param>
    /// <param name="cornerRadius">Corner radius in DIP. Must be finite and zero or greater. Defaults to 0.</param>
    /// <param name="stroke">Optional stroke.</param>
    /// <param name="title">Optional title.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="fillToken"/> is whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="fillOpacity"/> is outside 0..1 or <paramref name="cornerRadius"/> is not finite/negative.</exception>
    public SceneRectangle(
        SceneRect bounds,
        string? fillToken = null,
        double fillOpacity = 1.0,
        double cornerRadius = 0,
        SceneStroke? stroke = null,
        string? title = null)
        : base(title)
    {
        SceneNodeValidation.ValidateOptionalToken(fillToken, nameof(fillToken));
        SceneNodeValidation.ValidateOpacity(fillOpacity, nameof(fillOpacity));
        if (!double.IsFinite(cornerRadius) || cornerRadius < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(cornerRadius), cornerRadius, "Corner radius must be finite and non-negative.");
        }

        Bounds = bounds;
        FillToken = fillToken;
        FillOpacity = fillOpacity;
        CornerRadius = cornerRadius;
        Stroke = stroke;
    }

    /// <summary>Gets the rectangle geometry.</summary>
    public SceneRect Bounds { get; }

    /// <summary>Gets the optional fill color token.</summary>
    public string? FillToken { get; }

    /// <summary>Gets the fill opacity (0..1).</summary>
    public double FillOpacity { get; }

    /// <summary>Gets the corner radius in DIP.</summary>
    public double CornerRadius { get; }

    /// <summary>Gets the optional stroke.</summary>
    public SceneStroke? Stroke { get; }
}
