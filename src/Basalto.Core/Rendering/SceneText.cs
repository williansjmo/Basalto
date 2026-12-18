namespace Basalto.Core.Rendering;

/// <summary>
/// A single line of text anchored at a scene point.
/// </summary>
public sealed class SceneText : SceneNode
{
    /// <summary>
    /// Initializes a text node.
    /// </summary>
    /// <param name="text">Text content. Cannot be null.</param>
    /// <param name="position">Anchor position in DIP.</param>
    /// <param name="fontSize">Font size in DIP. Must be finite and positive.</param>
    /// <param name="colorToken">Non-empty color token name.</param>
    /// <param name="anchor">Horizontal anchor alignment. Defaults to <see cref="SceneTextAnchor.Start"/>.</param>
    /// <param name="baseline">Vertical anchor alignment. Defaults to <see cref="SceneTextBaseline.Alphabetic"/>.</param>
    /// <param name="weight">Font weight. Defaults to <see cref="SceneFontWeight.Regular"/>.</param>
    /// <param name="title">Optional title.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="colorToken"/> is whitespace or an enum value is undefined.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="fontSize"/> is not finite/positive.</exception>
    public SceneText(
        string text,
        ScenePoint position,
        double fontSize,
        string colorToken,
        SceneTextAnchor anchor = SceneTextAnchor.Start,
        SceneTextBaseline baseline = SceneTextBaseline.Alphabetic,
        SceneFontWeight weight = SceneFontWeight.Regular,
        string? title = null)
        : base(title)
    {
        ArgumentNullException.ThrowIfNull(text);
        if (!double.IsFinite(fontSize) || fontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize), fontSize, "Font size must be finite and greater than zero.");
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(colorToken);
        if (!Enum.IsDefined(anchor))
        {
            throw new ArgumentOutOfRangeException(nameof(anchor), anchor, "Unknown text anchor.");
        }

        if (!Enum.IsDefined(baseline))
        {
            throw new ArgumentOutOfRangeException(nameof(baseline), baseline, "Unknown text baseline.");
        }

        if (!Enum.IsDefined(weight))
        {
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Unknown font weight.");
        }

        Text = text;
        Position = position;
        FontSize = fontSize;
        ColorToken = colorToken;
        Anchor = anchor;
        Baseline = baseline;
        Weight = weight;
    }

    /// <summary>Gets the text content.</summary>
    public string Text { get; }

    /// <summary>Gets the anchor position in DIP.</summary>
    public ScenePoint Position { get; }

    /// <summary>Gets the font size in DIP.</summary>
    public double FontSize { get; }

    /// <summary>Gets the color token name.</summary>
    public string ColorToken { get; }

    /// <summary>Gets the horizontal anchor alignment.</summary>
    public SceneTextAnchor Anchor { get; }

    /// <summary>Gets the vertical anchor alignment.</summary>
    public SceneTextBaseline Baseline { get; }

    /// <summary>Gets the font weight.</summary>
    public SceneFontWeight Weight { get; }
}

internal static class SceneNodeValidation
{
    internal static void ValidateOptionalToken(string? token, string paramName)
    {
        if (token is not null && string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Scene color token cannot be empty or whitespace when provided.", paramName);
        }
    }

    internal static void ValidateOpacity(double opacity, string paramName)
    {
        if (!double.IsFinite(opacity) || opacity is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(paramName, opacity, "Opacity must be between 0 and 1.");
        }
    }
}
