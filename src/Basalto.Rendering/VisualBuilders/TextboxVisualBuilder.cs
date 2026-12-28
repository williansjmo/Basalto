using Basalto.Core.Rendering;
using Basalto.Core.Theming;

namespace Basalto.Rendering.VisualBuilders;

/// <summary>
/// Builds the neutral display list (<see cref="RenderScene"/>) for a text box control from a resolved
/// <see cref="VisualSpec"/> and <see cref="ResolvedStyle"/>. Host adapters (WPF, Windows Forms, MAUI) dispatch
/// the resulting scene to their platform canvas through <see cref="IBasaltoCanvas"/>.
/// </summary>
/// <remarks>
/// The scene is theme-neutral: colors are referenced by token name and resolved by the platform canvas
/// against the active palette. Text editing, IME and clipboard remain owned by the host's native input
/// primitives (ADR 0002 / ADR 0007).
/// </remarks>
public static class TextboxVisualBuilder
{
    internal static double LabelFontSize => DesignTokens.FontSizeLabel;

    internal static double LabelLineHeight => LabelFontSize * DesignTokens.LineHeightTight;

    internal static double FeedbackLineHeight => LabelFontSize * DesignTokens.LineHeightTight;

    /// <summary>Gets the top offset of the field rectangle inside the control.</summary>
    internal static double GetFieldTop(bool hasLabel) =>
        hasLabel ? LabelLineHeight + DesignTokens.Spacing4 : 0;

    /// <summary>Gets the field height for the resolved size (falling back to 40 DIP).</summary>
    internal static double GetFieldHeight(ResolvedStyle style, double fallback = 40) =>
        style.Height > 0 ? style.Height : fallback;

    /// <summary>Gets the top offset of the helper/error line inside the control.</summary>
    internal static double GetFeedbackTop(bool hasLabel, ResolvedStyle style) =>
        GetFieldTop(hasLabel) + GetFieldHeight(style) + DesignTokens.Spacing4;

    /// <summary>Gets the desired total height for a text box with optional label and feedback.</summary>
    internal static double GetDesiredHeight(bool hasLabel, bool hasFeedback, ResolvedStyle style) =>
        GetFieldTop(hasLabel)
        + GetFieldHeight(style)
        + (hasFeedback ? DesignTokens.Spacing4 + FeedbackLineHeight : 0);

    /// <summary>
    /// Builds a text box render scene.
    /// </summary>
    /// <param name="spec">Text box visual specification.</param>
    /// <param name="style">Resolved text box style for the current state and theme.</param>
    /// <param name="width">Available width in DIP. Must be positive.</param>
    /// <param name="height">Available height in DIP. Must be positive.</param>
    /// <param name="label">Optional label text.</param>
    /// <param name="value">Editable value text rendered inside the field.</param>
    /// <param name="helper">Optional helper text below the field.</param>
    /// <param name="error">Optional error text below the field.</param>
    /// <param name="iconName">Optional built-in icon name. Reserved for Phase 2 vector icon support.</param>
    /// <returns>A render scene with field background/border, label, helper/error text and optional focus ring.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="spec"/> or <paramref name="style"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="width"/> or <paramref name="height"/> is not positive.</exception>
    public static RenderScene Build(
        VisualSpec spec,
        ResolvedStyle style,
        double width,
        double height,
        string? label = null,
        string? value = null,
        string? helper = null,
        string? error = null,
        string? iconName = null)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(style);
        if (!double.IsFinite(width) || width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Text box width must be finite and greater than zero.");
        }

        if (!double.IsFinite(height) || height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Text box height must be finite and greater than zero.");
        }

        label ??= string.Empty;
        value ??= string.Empty;
        helper ??= string.Empty;
        error ??= string.Empty;

        var sceneWidth = width;
        var hasLabel = label.Length > 0;
        var hasFeedback = error.Length > 0 || helper.Length > 0;
        var fieldTop = GetFieldTop(hasLabel);
        var fieldHeight = GetFieldHeight(style);
        var feedbackTop = GetFeedbackTop(hasLabel, style);

        var nodes = new List<SceneNode>();

        // Label (above the field).
        if (hasLabel)
        {
            nodes.Add(new SceneText(
                label,
                new ScenePoint(0, LabelFontSize * 0.8),
                LabelFontSize,
                style.LabelToken ?? "color.onSurface.primary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Alphabetic,
                SceneFontWeight.Medium,
                "Text box label"));
        }

        // Focus ring behind the field.
        VisualBuilderHelpers.AddFocusRing(nodes, style, 0, fieldTop, sceneWidth, fieldHeight, style.Radius);

        // Field background + border.
        var hasFill = style.SurfaceToken is not null;
        var hasBorder = style.BorderToken is not null && style.BorderWidth > 0;
        if (hasFill || hasBorder)
        {
            var stroke = hasBorder ? new SceneStroke(style.BorderToken!, style.BorderWidth) : null;
            nodes.Add(new SceneRectangle(
                new SceneRect(0, fieldTop, sceneWidth, fieldHeight),
                style.SurfaceToken,
                style.Opacity,
                style.Radius,
                stroke,
                "Text box field"));
        }

        // Value text inside the field (vertically centered on the field rect).
        if (value.Length > 0)
        {
            nodes.Add(new SceneText(
                value,
                new ScenePoint(style.PaddingInline, fieldTop + (fieldHeight / 2.0)),
                style.FontSize ?? DesignTokens.FontSizeBody,
                style.LabelToken ?? "color.onSurface.primary",
                SceneTextAnchor.Start,
                SceneTextBaseline.Middle,
                VisualBuilderHelpers.ToSceneFontWeight(style.FontWeight),
                "Text box value"));
        }

        // Error text (takes precedence over helper when both present).
        var feedback = error.Length > 0 ? error : helper;
        if (feedback.Length > 0)
        {
            var feedbackColor = error.Length > 0 ? "color.danger.default" : "color.onSurface.secondary";
            nodes.Add(new SceneText(
                feedback,
                new ScenePoint(0, feedbackTop + (LabelFontSize * 0.8)),
                LabelFontSize,
                feedbackColor,
                SceneTextAnchor.Start,
                SceneTextBaseline.Alphabetic,
                SceneFontWeight.Regular,
                error.Length > 0 ? "Text box error" : "Text box helper"));
        }

        // Note: iconName is accepted for API compatibility but not rendered in Phase 1. Vector icon paths
        // are deferred to Phase 2 (a SceneIcon node plus canvas support).

        var desiredHeight = GetDesiredHeight(hasLabel, hasFeedback, style);
        return new RenderScene(new SceneSize(sceneWidth, Math.Max(height, desiredHeight)), nodes, "textbox");
    }
}
