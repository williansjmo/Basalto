namespace Basalto.Core.Controls;

/// <summary>
/// Diameter of a progress ring, mapped to the <c>progressring.size.*</c> component tokens.
/// </summary>
public enum ProgressRingSize
{
    /// <summary>Compact 32 DIP ring for inline indicators.</summary>
    Small,

    /// <summary>Default 48 DIP ring for general use.</summary>
    Medium,

    /// <summary>Large 64 DIP ring for prominent progress.</summary>
    Large,
}
