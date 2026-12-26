namespace Basalto.Rendering;

/// <summary>
/// Generated visual specification for a single component: geometry, typography, borders, focus ring,
/// per-state appearance, variants, parts, icon and motion. Instances are produced by
/// the style resolver together with the active theme to obtain resolved colors and metrics.
/// </summary>
public sealed class VisualSpec
{
    /// <summary>Initializes a visual spec.</summary>
    public VisualSpec() { }

    /// <summary>Gets the stable kebab-case component identifier.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets the per-size geometry and typography (keys <c>sm</c>, <c>md</c>, <c>lg</c>).</summary>
    public IReadOnlyDictionary<string, SizeSpec> Sizes { get; set; } =
        new Dictionary<string, SizeSpec>();

    /// <summary>Gets the default corner radius token or literal.</summary>
    public TokenRef? Radius { get; set; }

    /// <summary>Gets the default border stroke width in DIP.</summary>
    public double? BorderWidth { get; set; }

    /// <summary>Gets the default border color token.</summary>
    public TokenRef? BorderToken { get; set; }

    /// <summary>Gets the focus ring configuration.</summary>
    public FocusRingSpec FocusRing { get; set; } = new();

    /// <summary>Gets the named visual parts.</summary>
    public PartsSpec Parts { get; set; } = new();

    /// <summary>Gets the icon used when no part-specific icon is defined.</summary>
    public IconPart Icon { get; set; } = new();

    /// <summary>Gets the per-state appearance (<see cref="VisualState.Default"/> is required).</summary>
    public IReadOnlyDictionary<VisualState, StateSpec> States { get; set; } =
        new Dictionary<VisualState, StateSpec>();

    /// <summary>Gets the named style variants that override states.</summary>
    public IReadOnlyDictionary<string, VariantSpec> Variants { get; set; } =
        new Dictionary<string, VariantSpec>();

    /// <summary>Gets the default motion for state transitions.</summary>
    public MotionSpec Motion { get; set; } = new();
}
