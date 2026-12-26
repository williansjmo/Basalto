namespace Basalto.Rendering;

/// <summary>
/// Geometry and typography for a single control size (<c>sm</c>, <c>md</c> or <c>lg</c>).
/// </summary>
public sealed class SizeSpec
{
    /// <summary>Initializes a size spec.</summary>
    public SizeSpec() { }

    /// <summary>Gets or sets the control height in DIP.</summary>
    public double? Height { get; set; }

    /// <summary>Gets or sets the minimum height in DIP.</summary>
    public double? MinHeight { get; set; }

    /// <summary>Gets or sets the horizontal padding in DIP.</summary>
    public double? PaddingInline { get; set; }

    /// <summary>Gets or sets the vertical padding in DIP.</summary>
    public double? PaddingBlock { get; set; }

    /// <summary>Gets or sets the font size token or literal in DIP.</summary>
    public TokenRef? FontSize { get; set; }

    /// <summary>Gets or sets the font weight (for example 400, 500, 600, 700).</summary>
    public double? FontWeight { get; set; }

    /// <summary>Gets or sets the line height token or literal.</summary>
    public TokenRef? LineHeight { get; set; }

    /// <summary>Gets or sets the default icon size in DIP.</summary>
    public double? IconSize { get; set; }

    /// <summary>Gets or sets the gap between visual parts in DIP.</summary>
    public double? Gap { get; set; }

    /// <summary>Gets or sets the toggle track height in DIP.</summary>
    public double? TrackHeight { get; set; }

    /// <summary>Gets or sets the toggle track width in DIP.</summary>
    public double? TrackWidth { get; set; }

    /// <summary>Gets or sets the toggle thumb size in DIP.</summary>
    public double? ThumbSize { get; set; }
}
