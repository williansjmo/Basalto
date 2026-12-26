namespace Basalto.Rendering;

/// <summary>
/// A named visual part of a component (for example label, field, icon, helper, error or counter).
/// </summary>
public sealed class PartsSpec
{
    /// <summary>Initializes a parts spec.</summary>
    public PartsSpec() { }

    /// <summary>Gets or sets the label text part.</summary>
    public TextPart? Label { get; set; }

    /// <summary>Gets or sets the field (input surface/border) part.</summary>
    public FieldPart? Field { get; set; }

    /// <summary>Gets or sets the icon part.</summary>
    public IconPart? Icon { get; set; }

    /// <summary>Gets or sets the helper text part.</summary>
    public TextPart? Helper { get; set; }

    /// <summary>Gets or sets the error text part.</summary>
    public TextPart? Error { get; set; }

    /// <summary>Gets or sets the counter text part.</summary>
    public TextPart? Counter { get; set; }
}

/// <summary>Text part styling.</summary>
public sealed class TextPart
{
    /// <summary>Initializes a text part.</summary>
    public TextPart() { }

    /// <summary>Gets or sets the font size token or literal in DIP.</summary>
    public TokenRef? FontSize { get; set; }

    /// <summary>Gets or sets the font weight.</summary>
    public double? FontWeight { get; set; }

    /// <summary>Gets or sets the line height token or literal.</summary>
    public TokenRef? LineHeight { get; set; }

    /// <summary>Gets or sets the color token.</summary>
    public TokenRef? Color { get; set; }

    /// <summary>Gets or sets the opacity in 0..1.</summary>
    public double? Opacity { get; set; }
}

/// <summary>Field (input surface/border) part styling.</summary>
public sealed class FieldPart
{
    /// <summary>Initializes a field part.</summary>
    public FieldPart() { }

    /// <summary>Gets or sets the background surface token.</summary>
    public TokenRef? Surface { get; set; }

    /// <summary>Gets or sets the border color token.</summary>
    public TokenRef? Border { get; set; }

    /// <summary>Gets or sets the border stroke width in DIP.</summary>
    public double? BorderWidth { get; set; }

    /// <summary>Gets or sets the corner radius token or literal.</summary>
    public TokenRef? Radius { get; set; }

    /// <summary>Gets or sets the horizontal padding in DIP.</summary>
    public double? PaddingInline { get; set; }

    /// <summary>Gets or sets the vertical padding in DIP.</summary>
    public double? PaddingBlock { get; set; }
}

/// <summary>Icon part styling.</summary>
public sealed class IconPart
{
    /// <summary>Initializes an icon part.</summary>
    public IconPart() { }

    /// <summary>Gets or sets the built-in icon name, or null when there is no icon.</summary>
    public string? Name { get; set; }

    /// <summary>Gets or sets the icon size in DIP.</summary>
    public double Size { get; set; } = 16;

    /// <summary>Gets or sets the icon stroke width in DIP.</summary>
    public double Stroke { get; set; } = 2;

    /// <summary>Gets or sets the icon color token.</summary>
    public TokenRef? Color { get; set; }

    /// <summary>Gets or sets the icon opacity in 0..1.</summary>
    public double? Opacity { get; set; }
}
