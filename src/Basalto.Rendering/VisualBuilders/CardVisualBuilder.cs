using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Rendering.VisualBuilders;

/// <summary>
/// Builds the neutral display list (<see cref="RenderScene"/>) for a card control from a resolved
/// <see cref="VisualSpec"/> and <see cref="ResolvedStyle"/>. Host adapters (WPF, Windows Forms, MAUI) dispatch
/// the resulting scene to their platform canvas through <see cref="IBasaltoCanvas"/>.
/// </summary>
/// <remarks>
/// The scene is theme-neutral: colors are referenced by token name and resolved by the platform canvas
/// against the active palette. Card content (title, body, footer) is rendered as text nodes; richer content
/// is composed by the host adapter around this scene.
/// </remarks>
public static class CardVisualBuilder
{
    /// <summary>
    /// Builds a card render scene.
    /// </summary>
    /// <param name="spec">Card visual specification.</param>
    /// <param name="style">Resolved card style for the current state and theme.</param>
    /// <param name="width">Available width in DIP. Must be positive.</param>
    /// <param name="height">Available height in DIP. Must be positive.</param>
    /// <param name="title">Optional card title.</param>
    /// <param name="body">Optional card body text.</param>
    /// <returns>A render scene with card surface/border/shadow, title and body text.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="spec"/> or <paramref name="style"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static RenderScene Build(
        VisualSpec spec,
        ResolvedStyle style,
        double width,
        double height,
        string? title = null,
        string? body = null)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(style);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Card width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Card height must be finite and greater than zero.");
        }

        title ??= string.Empty;
        body ??= string.Empty;

        var sceneWidth = width;
        var sceneHeight = style.Height > 0 ? style.Height : height;
        if (sceneHeight <= 0)
        {
            sceneHeight = height;
        }

        var nodes = new List<SceneNode>();
        var paddingInline = style.PaddingInline;
        var paddingBlock = style.PaddingBlock;
        var cursorX = paddingInline;
        var cursorY = paddingBlock;

        // Shadow is represented as a token on the style; hosts may draw it separately. Here we paint the
        // card surface first so shadows (if drawn by the host) sit behind it.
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
                "Card surface"));
        }

        // Title.
        if (title.Length > 0)
        {
            nodes.Add(new SceneText(
                title,
                new ScenePoint(cursorX, cursorY + DesignTokens.FontSizeBody * 0.8),
                DesignTokens.FontSizeBody,
                style.LabelToken ?? "color.onSurface.primary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Alphabetic,
                SceneFontWeight.SemiBold,
                "Card title"));
            cursorY += DesignTokens.FontSizeBody * 0.8 + DesignTokens.Spacing12;
        }

        // Body.
        if (body.Length > 0)
        {
            nodes.Add(new SceneText(
                body,
                new ScenePoint(cursorX, cursorY + DesignTokens.FontSizeBody * 0.8),
                DesignTokens.FontSizeBody,
                style.LabelToken ?? "color.onSurface.secondary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Alphabetic,
                SceneFontWeight.Regular,
                "Card body"));
        }

        return new RenderScene(new SceneSize(sceneWidth, sceneHeight), nodes, "card");
    }
}
