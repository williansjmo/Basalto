namespace Basalto.Rendering;

/// <summary>Active state-layer overlay applied on top of a container color.</summary>
public enum VisualStateLayer
{
    /// <summary>No overlay; the base surface color is used as-is.</summary>
    None,

    /// <summary>Hover state layer (translucent content color over the container).</summary>
    Hover,

    /// <summary>Pressed state layer.</summary>
    Pressed,

    /// <summary>Focus state layer (focus ring/halo).</summary>
    Focus,

    /// <summary>Dragged state layer.</summary>
    Dragged,

    /// <summary>Disabled container layer.</summary>
    DisabledContainer,
}
