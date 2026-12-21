namespace Basalto.Core.Controls;

/// <summary>
/// Density of a combo box, mapped to the <c>combobox.height.*</c> and <c>combobox.padding-inline.*</c> component tokens.
/// </summary>
public enum ComboBoxSize
{
    /// <summary>Compact 32 DIP combo box for dense forms.</summary>
    Small,

    /// <summary>Default 40 DIP combo box for general use.</summary>
    Medium,

    /// <summary>Large 48 DIP combo box for prominent forms.</summary>
    Large,
}
