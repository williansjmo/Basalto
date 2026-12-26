namespace Basalto.Rendering;

/// <summary>
/// Default motion (duration and easing) for state transitions of a component.
/// </summary>
public sealed class MotionSpec
{
    /// <summary>Initializes a motion spec.</summary>
    public MotionSpec() { }

    /// <summary>Gets or sets the duration token or literal in milliseconds.</summary>
    public TokenRef Duration { get; set; } = TokenRef.FromNumber(0);

    /// <summary>Gets or sets the ease token or literal.</summary>
    public TokenRef? Ease { get; set; }
}

/// <summary>
/// A named style variant (for example primary, secondary, outline, ghost, danger) that overrides states.
/// </summary>
public sealed class VariantSpec
{
    /// <summary>Initializes a variant spec.</summary>
    public VariantSpec() { }

    /// <summary>Gets or sets the per-state overrides for this variant.</summary>
    public IReadOnlyDictionary<VisualState, StateSpec> States { get; set; } =
        new Dictionary<VisualState, StateSpec>();
}
