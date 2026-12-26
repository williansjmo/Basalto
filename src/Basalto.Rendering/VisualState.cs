namespace Basalto.Rendering;

/// <summary>Interaction/visual state of a control used to select the visual appearance.</summary>
public enum VisualState
{
    /// <summary>Resting, enabled, unfocused state.</summary>
    Default,

    /// <summary>Pointer is over the control.</summary>
    Hover,

    /// <summary>Control is pressed (pointer down or Enter/Space held).</summary>
    Pressed,

    /// <summary>Control is focused and the focus ring should be visible.</summary>
    FocusVisible,

    /// <summary>Control is disabled.</summary>
    Disabled,

    /// <summary>Control is read-only (not editable but visually present).</summary>
    ReadOnly,

    /// <summary>Control has a validation error.</summary>
    Error,

    /// <summary>Control is checked/on.</summary>
    Checked,

    /// <summary>Control is in the indeterminate/mixed state.</summary>
    Indeterminate,

    /// <summary>Control is selected (for example a selected row or tab).</summary>
    Selected,

    /// <summary>Control is in a loading/busy state.</summary>
    Loading,
}
