namespace Basalto.Core.Controls;

/// <summary>
/// Semantic tone of a badge, mapped to the <c>badge.*</c> component tokens.
/// </summary>
public enum BadgeTone
{
    /// <summary>Neutral surface for generic labels.</summary>
    Neutral,

    /// <summary>Accent-filled label for emphasis.</summary>
    Accent,

    /// <summary>Success container for positive states.</summary>
    Success,

    /// <summary>Warning container for caution states.</summary>
    Warning,

    /// <summary>Danger container for errors and destructive states.</summary>
    Danger,

    /// <summary>Info container for informational states.</summary>
    Info,
}
