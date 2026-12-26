using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Rendering.VisualBuilders;

/// <summary>
/// Builds the neutral display list (<see cref="RenderScene"/>) for a toggle switch control from a resolved
/// <see cref="VisualSpec"/> and <see cref="ResolvedStyle"/>. Host adapters (WPF, Windows Forms, MAUI) dispatch
/// the resulting scene to their platform canvas through <see cref="IBasaltoCanvas"/>.
/// </summary>
/// <remarks>
/// The scene is theme-neutral: colors are referenced by token name and resolved by the platform canvas
/// against the active palette. The track and thumb geometry are computed from the spec's size metrics.
/// </remarks>
public static class ToggleSwitchVisualBuilder
{
    /// <summary>
    /// Builds a toggle switch render scene.
    /// </summary>
    /// <param name="spec">Toggle switch visual specification.</param>
    /// <param name="style">Resolved toggle switch style for the current state and theme.</param>
    /// <param name="width">Available width in DIP. Must be positive.</param>
    /// <param name="height">Available height in DIP. Must be positive.</param>
    /// <param name="isChecked">Whether the switch is in the on/checked state.</param>
    /// <param name="label">Optional label text beside the switch.</param>
    /// <returns>A render scene with track, thumb, optional focus ring and label.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="spec"/> or <paramref name="style"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static RenderScene Build(
        VisualSpec spec,
        ResolvedStyle style,
        double width,
        double height,
        bool isChecked = false,
        string? label = null)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(style);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Toggle switch width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Toggle switch height must be finite and greater than zero.");
        }

        label ??= string.Empty;

        var sceneWidth = width;
        var sceneHeight = style.Height > 0 ? style.Height : height;
        if (sceneHeight <= 0)
        {
            sceneHeight = height;
        }

        var nodes = new List<SceneNode>();

        // Track dimensions from the resolved md size (fall back to scene height).
        var trackHeight = ResolveTrackHeight(spec, sceneHeight);
        var trackWidth = ResolveTrackWidth(spec, trackHeight);
        var thumbSize = ResolveThumbSize(spec, trackHeight);
        var trackRadius = trackHeight / 2.0;
        var thumbRadius = thumbSize / 2.0;

        // Center the control vertically in the available height.
        var trackY = (sceneHeight - trackHeight) / 2.0;
        var trackX = 0.0;

        // Focus ring behind the track.
        if (style.StateLayer == VisualStateLayer.Focus
            && style.StateContentToken is { } focusToken
            && style.FocusRingWidth > 0)
        {
            var offset = style.FocusRingOffset;
            nodes.Add(new SceneRectangle(
                new SceneRect(trackX - offset, trackY - offset, trackWidth + 2 * offset, trackHeight + 2 * offset),
                null,
                1,
                0,
                new SceneStroke(focusToken, style.FocusRingWidth),
                "Focus ring"));
        }

        // Track surface + border.
        var trackSurfaceToken = isChecked ? "color.accent.default" : style.SurfaceToken;
        var trackBorderToken = style.BorderToken;
        var trackWidthStroke = style.BorderWidth > 0 ? style.BorderWidth : 1.0;
        nodes.Add(new SceneRectangle(
            new SceneRect(trackX, trackY, trackWidth, trackHeight),
            trackSurfaceToken,
            style.Opacity,
            trackRadius,
            trackBorderToken is not null ? new SceneStroke(trackBorderToken, trackWidthStroke) : null,
            "Toggle track"));

        // Thumb.
        var thumbX = isChecked
            ? trackX + trackWidth - thumbSize - DesignTokens.Spacing2
            : trackX + DesignTokens.Spacing2;
        var thumbY = trackY + (trackHeight - thumbSize) / 2.0;
        var thumbToken = isChecked ? "color.onAccent" : style.SurfaceToken;
        nodes.Add(new SceneCircle(
            new ScenePoint(thumbX + thumbRadius, thumbY + thumbRadius),
            thumbRadius,
            thumbToken,
            style.Opacity,
            null,
            "Toggle thumb"));

        // Label to the right of the track.
        if (label.Length > 0)
        {
            var labelX = trackX + trackWidth + DesignTokens.Spacing8;
            nodes.Add(new SceneText(
                label,
                new ScenePoint(labelX, sceneHeight / 2.0),
                (style.FontSize ?? DesignTokens.FontSizeBody),
                style.LabelToken ?? "color.onSurface.primary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle,
                SceneFontWeight.Regular,
                "Toggle switch label"));
        }

        return new RenderScene(new SceneSize(sceneWidth, sceneHeight), nodes, "toggleswitch");
    }

    private static double ResolveTrackHeight(VisualSpec spec, double fallback)
    {
        if (spec.Sizes.TryGetValue("md", out var md) && md.TrackHeight is { } th)
        {
            return th;
        }

        return fallback;
    }

    private static double ResolveTrackWidth(VisualSpec spec, double trackHeight)
    {
        if (spec.Sizes.TryGetValue("md", out var md) && md.TrackWidth is { } tw)
        {
            return tw;
        }

        return trackHeight * 2.0;
    }

    private static double ResolveThumbSize(VisualSpec spec, double trackHeight)
    {
        if (spec.Sizes.TryGetValue("md", out var md) && md.ThumbSize is { } ts)
        {
            return ts;
        }

        return trackHeight - 4.0;
    }
}
