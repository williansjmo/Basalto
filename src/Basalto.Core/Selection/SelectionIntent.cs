namespace Basalto.Core.Selection;

/// <summary>
/// User intent applied to an item index in a <see cref="SelectionModel"/>.
/// </summary>
public enum SelectionIntent
{
    /// <summary>Replaces the current selection with the target item (plain click or arrow navigation).</summary>
    Replace,

    /// <summary>Adds or removes the target item from a multiple selection (Ctrl+click or Space).</summary>
    Toggle,

    /// <summary>Selects the inclusive range between the anchor and the target item (Shift+click or Shift+arrow).</summary>
    Extend,
}
