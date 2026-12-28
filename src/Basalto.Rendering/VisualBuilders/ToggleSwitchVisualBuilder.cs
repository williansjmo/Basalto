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
    internal static double GetTrackHeight(ResolvedStyle style, double fallback = 20) =>
        style.TrackHeight > 0 ? style.TrackHeight : style.Height > 0 ? style.Height : fallback;

    internal static double GetTrackWidth(ResolvedStyle style, double trackHeight) =>
        style.TrackWidth > 0 ? style.TrackWidth : trackHeight * 2.0;

    internal static double GetThumbSize(ResolvedStyle style, double trackHeight) =>
        style.ThumbSize > 0 ? style.ThumbSize : trackHeight - 4.0;

    internal static double GetLabelGap(ResolvedStyle style)
    {
        var trackHeight = GetTrackHeight(style);
        if (trackHeight <= 16)
        {
            return DesignTokens.Spacing8;
        }

        return trackHeight >= 24 ? DesignTokens.Spacing16 : DesignTokens.Spacing12;
    }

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
        var trackHeight = GetTrackHeight(style);
        var trackWidth = GetTrackWidth(style, trackHeight);
        var thumbSize = GetThumbSize(style, trackHeight);
        var sceneHeight = Math.Max(height, trackHeight);
        var trackRadius = trackHeight / 2.0;
        var thumbRadius = thumbSize / 2.0;
        var trackY = (sceneHeight - trackHeight) / 2.0;
        const double trackX = 0.0;

        var nodes = new List<SceneNode>();

        // Focus ring behind the track.
        VisualBuilderHelpers.AddFocusRing(nodes, style, trackX, trackY, trackWidth, trackHeight, trackRadius);

        // Track surface + border. When the host resolved a checked/default style, honor it; otherwise
        // fall back to the accent color for an explicitly checked switch.
        var trackSurfaceToken = ResolveTrackSurface(style, isChecked);
        var trackBorderToken = style.BorderToken;
        var trackStrokeWidth = style.BorderWidth > 0 ? style.BorderWidth : 1.0;
        nodes.Add(new SceneRectangle(
            new SceneRect(trackX, trackY, trackWidth, trackHeight),
            trackSurfaceToken,
            style.Opacity,
            trackRadius,
            trackBorderToken is not null ? new SceneStroke(trackBorderToken, trackStrokeWidth) : null,
            "Toggle track"));

        // Thumb (raised surface; sunken when disabled).
        var thumbX = isChecked
            ? trackX + trackWidth - thumbSize - DesignTokens.Spacing2
            : trackX + DesignTokens.Spacing2;
        var thumbY = trackY + ((trackHeight - thumbSize) / 2.0);
        var thumbToken = IsDisabledSurface(style) ? "color.surface.sunken" : "color.surface.raised";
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
            var gap = GetLabelGap(style);
            var labelX = trackX + trackWidth + gap;
            nodes.Add(new SceneText(
                label,
                new ScenePoint(labelX, sceneHeight / 2.0),
                style.FontSize ?? DesignTokens.FontSizeBody,
                style.LabelToken ?? "color.onSurface.primary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle,
                VisualBuilderHelpers.ToSceneFontWeight(style.FontWeight),
                "Toggle switch label"));
        }

        return new RenderScene(new SceneSize(sceneWidth, sceneHeight), nodes, "toggleswitch");
    }

    private static string ResolveTrackSurface(ResolvedStyle style, bool isChecked)
    {
        if (!isChecked)
        {
            return style.SurfaceToken ?? "color.border.control";
        }

        if (style.SurfaceToken is null
            || style.SurfaceToken is "color.border.control" or "color.border.strong")
        {
            return "color.accent.default";
        }

        return style.SurfaceToken;
    }

    private static bool IsDisabledSurface(ResolvedStyle style) =>
        style.SurfaceToken is "color.border.hairline" or "color.surface.sunken" or "color.onSurface.disabled";
}
