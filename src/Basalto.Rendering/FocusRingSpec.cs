namespace Basalto.Rendering;

/// <summary>
/// Focus ring configuration: width, optional offset and color token.
/// </summary>
public sealed class FocusRingSpec
{
    /// <summary>Initializes a focus ring spec.</summary>
    public FocusRingSpec() { }

    /// <summary>Gets or sets the focus ring width token or literal in DIP.</summary>
    public TokenRef Width { get; set; } = TokenRef.FromNumber(0);

    /// <summary>Gets or sets the focus ring offset token or literal in DIP.</summary>
    public TokenRef? Offset { get; set; }

    /// <summary>Gets or sets the focus ring color token.</summary>
    public TokenRef Token { get; set; } = TokenRef.FromText("transparent");
}
