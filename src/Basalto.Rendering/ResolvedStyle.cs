using Basalto.Core.Theming;

namespace Basalto.Rendering;

/// <summary>
/// Resolved visual style for a component in a given state, ready to be painted by a host adapter.
/// Colors are resolved against the active theme; token names are preserved where a host prefers to resolve
/// them itself (for example when re-theming a cached scene).
/// </summary>
public sealed class ResolvedStyle
{
    /// <summary>Initializes a resolved style.</summary>
    public ResolvedStyle() { }

    /// <summary>Gets the resolved background surface color, or null when there is no fill (<c>transparent</c>).</summary>
    public BasaltoColor? Surface { get; init; }

    /// <summary>Gets the resolved border color, or null when there is no border.</summary>
    public BasaltoColor? Border { get; init; }

    /// <summary>Gets the border stroke width in DIP.</summary>
    public double BorderWidth { get; init; }

    /// <summary>Gets the corner radius in DIP.</summary>
    public double Radius { get; init; }

    /// <summary>Gets the resolved label/content color, or null when not applicable.</summary>
    public BasaltoColor? Label { get; init; }

    /// <summary>Gets the resolved font size in DIP, or null when not specified.</summary>
    public double? FontSize { get; init; }

    /// <summary>Gets the resolved font weight (for example 400, 500, 600, 700).</summary>
    public double FontWeight { get; init; } = DesignTokens.FontWeightRegular;

    /// <summary>Gets the resolved line height, or null when not specified.</summary>
    public double? LineHeight { get; init; }

    /// <summary>Gets the active state layer.</summary>
    public VisualStateLayer StateLayer { get; init; }

    /// <summary>Gets the resolved state-layer content color, or null when no layer is active.</summary>
    public BasaltoColor? StateContent { get; init; }

    /// <summary>Gets the elevation/shadow token (for example <c>elevation.1</c>), or null/none for no shadow.</summary>
    public string? Shadow { get; init; }

    /// <summary>Gets the overall opacity in 0..1.</summary>
    public double Opacity { get; init; } = 1;

    /// <summary>Gets the default token name used for the surface, when the host resolves tokens itself.</summary>
    public string? SurfaceToken { get; init; }

    /// <summary>Gets the default token name used for the border, when the host resolves tokens itself.</summary>
    public string? BorderToken { get; init; }

    /// <summary>Gets the default token name used for the label, when the host resolves tokens itself.</summary>
    public string? LabelToken { get; init; }

    /// <summary>Gets the resolved state-layer content color token name, or null when no layer is active.</summary>
    public string? StateContentToken { get; init; }

    /// <summary>Gets the resolved focus ring width in DIP.</summary>
    public double FocusRingWidth { get; init; }

    /// <summary>Gets the resolved focus ring offset in DIP.</summary>
    public double FocusRingOffset { get; init; }

    /// <summary>Gets the resolved control height in DIP.</summary>
    public double Height { get; init; }

    /// <summary>Gets the resolved horizontal padding in DIP.</summary>
    public double PaddingInline { get; init; }

    /// <summary>Gets the resolved vertical padding in DIP.</summary>
    public double PaddingBlock { get; init; }

    /// <summary>Gets the gap between visual parts in DIP.</summary>
    public double Gap { get; init; }

    /// <summary>Gets the resolved icon size in DIP.</summary>
    public double IconSize { get; init; }

    /// <summary>Gets the resolved toggle track height in DIP.</summary>
    public double TrackHeight { get; init; }

    /// <summary>Gets the resolved toggle track width in DIP.</summary>
    public double TrackWidth { get; init; }

    /// <summary>Gets the resolved toggle thumb size in DIP.</summary>
    public double ThumbSize { get; init; }
}
