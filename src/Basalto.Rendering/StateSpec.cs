namespace Basalto.Rendering;

/// <summary>
/// Visual appearance of a control in a single <see cref="VisualState"/>. Color values are token references
/// (or literals such as <c>transparent</c>) resolved by the style resolver against the active theme.
/// </summary>
public sealed class StateSpec
{
    /// <summary>Initializes a state spec.</summary>
    public StateSpec() { }

    /// <summary>Gets or sets the background surface token, or <c>transparent</c> for no fill.</summary>
    public TokenRef? Surface { get; set; }

    /// <summary>Gets or sets the border color token.</summary>
    public TokenRef? Border { get; set; }

    /// <summary>Gets or sets the border stroke width in DIP.</summary>
    public double? BorderWidth { get; set; }

    /// <summary>Gets or sets the corner radius token or literal.</summary>
    public TokenRef? Radius { get; set; }

    /// <summary>Gets or sets the label/content color token.</summary>
    public TokenRef? Label { get; set; }

    /// <summary>Gets or sets the active state layer.</summary>
    public VisualStateLayer StateLayer { get; set; }

    /// <summary>Gets or sets the content color composited by the state layer.</summary>
    public TokenRef? StateContent { get; set; }

    /// <summary>Gets or sets the elevation/shadow token, or <c>none</c> for no shadow.</summary>
    public TokenRef? Shadow { get; set; }

    /// <summary>Gets or sets the overall opacity in 0..1.</summary>
    public double? Opacity { get; set; }
}
