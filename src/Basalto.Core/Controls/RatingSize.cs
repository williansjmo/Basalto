namespace Basalto.Core.Controls;

/// <summary>
/// Density of a rating, mapped to the <c>rating.starSize</c> component token and derived sizes.
/// </summary>
public enum RatingSize
{
    /// <summary>Compact 24 DIP stars for dense forms.</summary>
    Small,

    /// <summary>Default 32 DIP stars for general forms.</summary>
    Medium,

    /// <summary>Large 40 DIP stars for prominent inputs.</summary>
    Large,
}
