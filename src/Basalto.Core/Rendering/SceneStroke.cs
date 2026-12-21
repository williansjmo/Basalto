namespace Basalto.Core.Rendering;

/// <summary>
/// A stroke paint in a <see cref="RenderScene"/>. The color is referenced by a Basalto token name
/// (for example <c>color.border.subtle</c>) so the same scene can be recolored per theme by CSS variables
/// or a platform token resolver.
/// </summary>
public sealed class SceneStroke
{
    private readonly double[] _dashPattern;

    /// <summary>
    /// Initializes a stroke.
    /// </summary>
    /// <param name="colorToken">Non-empty token name, such as <c>color.border.subtle</c>.</param>
    /// <param name="width">Stroke width. Must be finite and positive.</param>
    /// <param name="opacity">Stroke opacity in 0..1. Defaults to 1.</param>
    /// <param name="dashPattern">Optional dash lengths. Each value must be finite and positive.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="colorToken"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="colorToken"/> is whitespace or <paramref name="dashPattern"/> contains a non-positive value.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> is not finite/positive or <paramref name="opacity"/> is outside 0..1.</exception>
    public SceneStroke(string colorToken, double width, double opacity = 1.0, IEnumerable<double>? dashPattern = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(colorToken);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Stroke width must be finite and greater than zero.");
        }

        if (!double.IsFinite(opacity) || opacity is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(opacity), opacity, "Stroke opacity must be between 0 and 1.");
        }

        double[] dashes = dashPattern?.ToArray() ?? [];
        foreach (double dash in dashes)
        {
            if (!double.IsFinite(dash) || dash <= 0)
            {
                throw new ArgumentException("Dash lengths must be finite and greater than zero.", nameof(dashPattern));
            }
        }

        ColorToken = colorToken;
        Width = width;
        Opacity = opacity;
        _dashPattern = dashes;
    }

    /// <summary>Gets the token name used to resolve the stroke color.</summary>
    public string ColorToken { get; }

    /// <summary>Gets the stroke width in DIP.</summary>
    public double Width { get; }

    /// <summary>Gets the stroke opacity (0..1).</summary>
    public double Opacity { get; }

    /// <summary>Gets the dash lengths in DIP, or an empty list for a solid stroke.</summary>
    public IReadOnlyList<double> DashPattern => Array.AsReadOnly(_dashPattern);

    /// <summary>Gets a value indicating whether the stroke is dashed.</summary>
    public bool IsDashed => _dashPattern.Length > 0;
}
