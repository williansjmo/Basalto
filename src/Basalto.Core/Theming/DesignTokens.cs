namespace Basalto.Core.Theming;

/// <summary>
/// Design primitives (spacing, radii, typography, motion, state layers and focus)
/// generated from <c>themes/primitives.json</c>, plus composition helpers shared by every platform.
/// </summary>
public static partial class DesignTokens
{
    /// <summary>
    /// Applies a state layer of <paramref name="content"/> at <paramref name="opacity"/> over <paramref name="container"/>,
    /// matching the CSS and XAML state-layer definitions.
    /// </summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">State/content color whose alpha is reduced.</param>
    /// <param name="opacity">Overlay opacity between 0 and 1.</param>
    /// <returns>The composited opaque color.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="opacity"/> is outside 0..1.</exception>
    public static BasaltoColor ApplyStateLayer(BasaltoColor container, BasaltoColor content, double opacity)
    {
        if (opacity is < 0 or > 1)
        {
            throw new ArgumentOutOfRangeException(nameof(opacity), opacity, "Opacity must be between 0 and 1.");
        }

        var alpha = (byte)Math.Round(opacity * 255.0, MidpointRounding.AwayFromZero);
        return content.WithAlpha(alpha).CompositeOver(container);
    }

    /// <summary>Applies the hover state layer over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Hover state color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyHover(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StateHover);

    /// <summary>Applies the focus state layer over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Focus state color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyFocus(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StateFocus);

    /// <summary>Applies the pressed state layer over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Pressed state color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyPressed(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StatePressed);

    /// <summary>Applies the dragged state layer over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Dragged state color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyDragged(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StateDragged);

    /// <summary>Applies the disabled container layer (12% of the content color) over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Content color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyDisabledContainer(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StateDisabledContainer);

    /// <summary>Applies the disabled content layer (38% of the content color) over a container.</summary>
    /// <param name="container">Base container color.</param>
    /// <param name="content">Content color.</param>
    /// <returns>The composited color.</returns>
    public static BasaltoColor ApplyDisabledContent(BasaltoColor container, BasaltoColor content) =>
        ApplyStateLayer(container, content, StateDisabledContent);
}
