namespace Basalto.Core.Theming;

/// <summary>
/// A resolved, concrete Basalto theme (light, dark or high contrast) with its semantic palette.
/// </summary>
public sealed class Theme
{
    /// <summary>
    /// Initializes a new instance of the <see cref="Theme"/> class.
    /// </summary>
    /// <param name="variant">Concrete theme variant (not <see cref="ThemeVariant.System"/>).</param>
    /// <param name="palette">Resolved semantic colors.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="variant"/> is <see cref="ThemeVariant.System"/> or undefined.</exception>
    public Theme(ThemeVariant variant, SemanticPalette palette)
    {
        ArgumentNullException.ThrowIfNull(palette);

        var (name, isHighContrast) = variant switch
        {
            ThemeVariant.Light => ("light", false),
            ThemeVariant.Dark => ("dark", false),
            ThemeVariant.HighContrast => ("high-contrast", true),
            _ => throw new ArgumentException("A theme must use a concrete variant: Light, Dark or HighContrast.", nameof(variant)),
        };

        Name = name;
        Variant = variant;
        IsHighContrast = isHighContrast;
        Palette = palette;
    }

    /// <summary>Gets the lowercase theme name used in CSS attributes and diagnostics (<c>light</c>, <c>dark</c>, <c>high-contrast</c>).</summary>
    public string Name { get; }

    /// <summary>Gets the concrete theme variant.</summary>
    public ThemeVariant Variant { get; }

    /// <summary>Gets a value indicating whether this is the high-contrast theme.</summary>
    public bool IsHighContrast { get; }

    /// <summary>Gets the resolved semantic color palette.</summary>
    public SemanticPalette Palette { get; }
}
