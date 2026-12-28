using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Rendering.VisualBuilders;

/// <summary>
/// Shared helpers used by the platform-neutral visual scene builders.
/// </summary>
internal static class VisualBuilderHelpers
{
    /// <summary>Maps a numeric CSS-like font weight to a scene font weight.</summary>
    internal static SceneFontWeight ToSceneFontWeight(double weight) =>
        weight switch
        {
            >= DesignTokens.FontWeightBold => SceneFontWeight.Bold,
            >= DesignTokens.FontWeightSemibold => SceneFontWeight.SemiBold,
            >= DesignTokens.FontWeightMedium => SceneFontWeight.Medium,
            _ => SceneFontWeight.Regular,
        };

    /// <summary>
    /// Adds a focus ring behind a control part, following the outline geometry used by the web CSS
    /// (<c>outline: width solid token; outline-offset: offset</c>).
    /// </summary>
    internal static void AddFocusRing(
        ICollection<SceneNode> nodes,
        ResolvedStyle style,
        double x,
        double y,
        double width,
        double height,
        double cornerRadius)
    {
        if (style.StateLayer != VisualStateLayer.Focus
            || style.StateContentToken is not { } focusToken
            || style.FocusRingWidth <= 0)
        {
            return;
        }

        var expand = style.FocusRingOffset + (style.FocusRingWidth / 2.0);
        nodes.Add(new SceneRectangle(
            new SceneRect(x - expand, y - expand, width + (expand * 2), height + (expand * 2)),
            null,
            1,
            cornerRadius + expand,
            new SceneStroke(focusToken, style.FocusRingWidth),
            "Focus ring"));
    }

    /// <summary>Gets the state-layer opacity for hover and pressed overlays.</summary>
    internal static double? GetStateLayerOpacity(VisualStateLayer layer) =>
        layer switch
        {
            VisualStateLayer.Hover => DesignTokens.StateHover,
            VisualStateLayer.Pressed => DesignTokens.StatePressed,
            _ => null,
        };
}
