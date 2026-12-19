namespace Basalto.Core.Controls;

/// <summary>
/// Density of a text box, mapped to the <c>textbox.height.*</c> and <c>textbox.paddingInline.*</c> component tokens.
/// </summary>
public enum TextBoxSize
{
    /// <summary>Compact 32 DIP text box for dense forms.</summary>
    Small,

    /// <summary>Default 40 DIP text box for general forms.</summary>
    Medium,

    /// <summary>Large 48 DIP text box for prominent inputs.</summary>
    Large,
}
