using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Rendering.VisualBuilders;

/// <summary>
/// Builds the neutral display list (<see cref="RenderScene"/>) for a button control from a resolved
/// <see cref="VisualSpec"/> and <see cref="ResolvedStyle"/>. Host adapters (WPF, Windows Forms, MAUI) dispatch
/// the resulting scene to their platform canvas through <see cref="IBasaltoCanvas"/>.
/// </summary>
/// <remarks>
/// The scene is theme-neutral: colors are referenced by token name and resolved by the platform canvas
/// against the active palette. Vector icon paths are not rendered yet; they are deferred to Phase 2 together
/// with a scene node for icons and its canvas support.
/// </remarks>
public static class ButtonVisualBuilder
{
    /// <summary>
    /// Builds a button render scene.
    /// </summary>
    /// <param name="spec">Button visual specification.</param>
    /// <param name="style">Resolved button style for the current state and theme.</param>
    /// <param name="width">Available width in DIP. Must be positive.</param>
    /// <param name="height">Available height in DIP. Must be positive.</param>
    /// <param name="label">Button label text. May be empty.</param>
    /// <param name="iconName">Optional built-in icon name. Not rendered in Phase 1; reserved for Phase 2.</param>
    /// <param name="iconStart">Whether the icon sits at the start (<see langword="true"/>) or end of the label.</param>
    /// <returns>A render scene with the button background, border, optional state layer, optional focus ring and label text.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="spec"/> or <paramref name="style"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static RenderScene Build(
        VisualSpec spec,
        ResolvedStyle style,
        double width,
        double height,
        string label,
        string? iconName = null,
        bool iconStart = true)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(style);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Button width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Button height must be finite and greater than zero.");
        }

        label ??= string.Empty;

        var sceneWidth = width;
        var sceneHeight = height;
        var nodes = new List<SceneNode>();

        // Focus ring is painted first (behind the background) so only its stroke shows around the edges.
        VisualBuilderHelpers.AddFocusRing(nodes, style, 0, 0, sceneWidth, sceneHeight, style.Radius);

        // Background + border.
        var hasFill = style.SurfaceToken is not null;
        var hasBorder = style.BorderToken is not null && style.BorderWidth > 0;
        if (hasFill || hasBorder)
        {
            var stroke = hasBorder ? new SceneStroke(style.BorderToken!, style.BorderWidth) : null;
            nodes.Add(new SceneRectangle(
                new SceneRect(0, 0, sceneWidth, sceneHeight),
                style.SurfaceToken,
                style.Opacity,
                style.Radius,
                stroke,
                "Button background"));
        }

        // Hover/pressed state layer (CSS ::after { background: currentColor; opacity }).
        if (VisualBuilderHelpers.GetStateLayerOpacity(style.StateLayer) is { } layerOpacity
            && style.LabelToken is { } layerToken)
        {
            nodes.Add(new SceneRectangle(
                new SceneRect(0, 0, sceneWidth, sceneHeight),
                layerToken,
                layerOpacity * style.Opacity,
                style.Radius,
                null,
                "Button state layer"));
        }

        // Label text.
        if (label.Length > 0)
        {
            var fontSize = style.FontSize.GetValueOrDefault(DesignTokens.FontSizeBody);
            var colorToken = style.LabelToken ?? "color.onSurface.primary";
            nodes.Add(new SceneText(
                label,
                new ScenePoint(sceneWidth / 2.0, sceneHeight / 2.0),
                fontSize,
                colorToken,
                SceneTextAnchor.Middle,
                SceneTextBaseline.Middle,
                VisualBuilderHelpers.ToSceneFontWeight(style.FontWeight),
                "Button label"));
        }

        // Note: iconName is accepted for API compatibility but not rendered in Phase 1. Vector icon paths
        // are deferred to Phase 2 (a SceneIcon node plus canvas support).

        return new RenderScene(new SceneSize(sceneWidth, sceneHeight), nodes, "button");
    }
}
