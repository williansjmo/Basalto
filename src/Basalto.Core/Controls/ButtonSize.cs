namespace Basalto.Core.Controls;

/// <summary>
/// Density of a button, mapped to the <c>button.height.*</c> and <c>button.paddingInline.*</c> component tokens.
/// </summary>
public enum ButtonSize
{
    /// <summary>Compact 32 DIP button for dense toolbars and inline actions.</summary>
    Small,

    /// <summary>Default 40 DIP button for general actions.</summary>
    Medium,

    /// <summary>Large 48 DIP button for primary calls to action.</summary>
    Large,
}
