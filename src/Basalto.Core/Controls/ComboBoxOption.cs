namespace Basalto.Core.Controls;

/// <summary>An option shown by a combo box, with a stable submitted value and a visible label.</summary>
/// <param name="Value">Stable value submitted when the option is selected.</param>
/// <param name="Label">Visible text displayed for the option.</param>
/// <param name="Disabled">Whether the option is shown but cannot be selected.</param>
public sealed record ComboBoxOption(string Value, string Label, bool Disabled = false);
