namespace Basalto.Core.Interaction;

/// <summary>
/// Active state-layer overlay of a control, in descending priority order.
/// </summary>
public enum StateLayerKind
{
    /// <summary>No overlay is active.</summary>
    None,

    /// <summary>Pointer hover overlay (8% by default).</summary>
    Hover,

    /// <summary>Visible keyboard focus overlay (10% by default).</summary>
    Focus,

    /// <summary>Pointer or key press overlay (12% by default).</summary>
    Pressed,

    /// <summary>Drag overlay (16% by default).</summary>
    Dragged,
}
