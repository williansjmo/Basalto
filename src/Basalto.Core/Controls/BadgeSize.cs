namespace Basalto.Core.Controls;

/// <summary>
/// Density of a badge, mapped to the <c>badge.font-size.*</c> and padding component tokens.
/// </summary>
public enum BadgeSize
{
    /// <summary>Compact badge for dense rows and metadata.</summary>
    Small,

    /// <summary>Default badge for general use.</summary>
    Medium,

    /// <summary>Large badge for prominent counters and status.</summary>
    Large,
}
