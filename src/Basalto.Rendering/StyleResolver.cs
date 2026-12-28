using System;
using Basalto.Core.Theming;

namespace Basalto.Rendering;

/// <summary>
/// Resolves a <see cref="VisualSpec"/> plus an interaction <see cref="VisualState"/> into a concrete
/// <see cref="ResolvedStyle"/> against an active <see cref="Theme"/>. Colors and metrics are resolved from
/// semantic palette tokens and design-token primitives.
/// </summary>
public sealed class StyleResolver
{
    private readonly Theme _theme;
    private readonly IReadOnlyDictionary<string, BasaltoColor> _colors;
    private readonly IReadOnlyDictionary<string, double> _numbers;

    /// <summary>
    /// Initializes a style resolver for the given theme.
    /// </summary>
    /// <param name="theme">Active concrete theme (Light, Dark or HighContrast).</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="theme"/> is null.</exception>
    public StyleResolver(Theme theme)
    {
        ArgumentNullException.ThrowIfNull(theme);
        _theme = theme;
        _colors = BuildColorMap(theme.Palette);
        _numbers = BuildNumberMap();
    }

    /// <summary>
    /// Resolves the visual style of <paramref name="spec"/> for <paramref name="state"/>, optionally applying
    /// a named <paramref name="variant"/> and <paramref name="size"/>. When <paramref name="state"/> is not
    /// defined in the spec, <see cref="VisualState.Default"/> is used.
    /// </summary>
    /// <param name="spec">Visual specification to resolve.</param>
    /// <param name="state">Interaction state.</param>
    /// <param name="variant">Optional variant name (for example <c>primary</c>, <c>danger</c>).</param>
    /// <param name="size">Size key (<c>sm</c>, <c>md</c>, <c>lg</c>). Defaults to <c>md</c>.</param>
    /// <returns>A resolved style ready to be painted by a host adapter.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="spec"/> is null.</exception>
    /// <exception cref="InvalidDataException">Thrown when a token reference cannot be resolved.</exception>
    public ResolvedStyle Resolve(VisualSpec spec, VisualState state, string? variant = null, string size = "md")
    {
        ArgumentNullException.ThrowIfNull(spec);

        if (!spec.States.TryGetValue(VisualState.Default, out var defaultState) || defaultState is null)
        {
            throw new InvalidDataException($"Visual spec '{spec.Name}' must define a {VisualState.Default} state.");
        }

        var stateSpec = spec.States.TryGetValue(state, out var s) && s is not null
            ? s
            : defaultState;

        var variantDefault = TryVariantState(spec, variant, VisualState.Default);
        var variantState = TryVariantState(spec, variant, state);

        // Each property resolves independently with priority:
        // variant[state] > spec[state] > variant[Default] > spec[Default] > spec-level default.
        var surface = FirstNonNull(
            variantState?.Surface, stateSpec.Surface,
            variantDefault?.Surface, defaultState.Surface);
        var border = FirstNonNull(
            variantState?.Border, stateSpec.Border,
            variantDefault?.Border, defaultState.Border);
        var borderWidth = FirstNumber(
            variantState?.BorderWidth, stateSpec.BorderWidth,
            variantDefault?.BorderWidth, defaultState.BorderWidth,
            spec.BorderWidth);
        var radius = FirstNonNull(
            variantState?.Radius, stateSpec.Radius,
            variantDefault?.Radius, defaultState.Radius,
            spec.Radius);
        var label = FirstNonNull(
            variantState?.Label, stateSpec.Label,
            variantDefault?.Label, defaultState.Label);
        var stateLayer = FirstLayer(
            variantState?.StateLayer ?? VisualStateLayer.None, stateSpec.StateLayer,
            variantDefault?.StateLayer ?? VisualStateLayer.None, defaultState.StateLayer);
        var stateContent = FirstNonNull(
            variantState?.StateContent, stateSpec.StateContent,
            variantDefault?.StateContent, defaultState.StateContent);
        var shadow = FirstNonNull(
            variantState?.Shadow, stateSpec.Shadow,
            variantDefault?.Shadow, defaultState.Shadow);
        var opacity = FirstNumber(
            variantState?.Opacity, stateSpec.Opacity,
            variantDefault?.Opacity, defaultState.Opacity,
            1.0);

        var sizeSpec = ResolveSize(spec, size);
        var fontSize = ResolveNumberOrNull(FirstNonNull(sizeSpec.FontSize));
        var lineHeight = ResolveNumberOrNull(FirstNonNull(sizeSpec.LineHeight));

        var resolvedSurface = ResolveColor(surface);
        var resolvedBorder = ResolveColor(border);
        var resolvedLabel = ResolveColor(label);
        var resolvedStateContent = ResolveColor(stateContent);

        return new ResolvedStyle
        {
            Surface = resolvedSurface,
            SurfaceToken = SurfaceTokenName(surface),
            Border = resolvedBorder,
            BorderToken = BorderTokenName(border),
            BorderWidth = borderWidth ?? 0,
            Radius = ResolveNumber(radius ?? spec.Radius),
            Label = resolvedLabel,
            LabelToken = LabelTokenName(label),
            FontSize = fontSize,
            FontWeight = sizeSpec.FontWeight ?? DesignTokens.FontWeightRegular,
            LineHeight = lineHeight,
            StateLayer = stateLayer,
            StateContent = resolvedStateContent,
            StateContentToken = TokenReferenceName(stateContent),
            Shadow = ResolveShadow(shadow),
            Opacity = opacity ?? 1,
            FocusRingWidth = ResolveNumber(spec.FocusRing.Width),
            FocusRingOffset = ResolveNumber(spec.FocusRing.Offset),
            Height = sizeSpec.Height ?? 0,
            PaddingInline = sizeSpec.PaddingInline ?? 0,
            PaddingBlock = sizeSpec.PaddingBlock ?? 0,
            Gap = sizeSpec.Gap ?? 0,
            IconSize = sizeSpec.IconSize ?? 0,
            TrackHeight = sizeSpec.TrackHeight ?? 0,
            TrackWidth = sizeSpec.TrackWidth ?? 0,
            ThumbSize = sizeSpec.ThumbSize ?? 0,
        };
    }

    /// <summary>
    /// Resolves a color token reference to a concrete <see cref="BasaltoColor"/>.
    /// </summary>
    /// <param name="token">Token reference, or null.</param>
    /// <returns>Resolved color, or null when <paramref name="token"/> is null or a transparent/none literal.</returns>
    /// <exception cref="InvalidDataException">Thrown when a token reference cannot be resolved.</exception>
    public BasaltoColor? ResolveColor(TokenRef? token)
    {
        if (token is null)
        {
            return null;
        }

        if (token.Value.IsText)
        {
            var text = token.Value.Raw;
            if (string.Equals(text, "transparent", StringComparison.OrdinalIgnoreCase)
                || string.Equals(text, "none", StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            throw new InvalidDataException($"Color token '{token.Value.Raw}' is a text literal, not a color reference.");
        }

        if (token.Value.IsNumber)
        {
            throw new InvalidDataException($"Color token '{token.Value.Raw}' is a number, not a color reference.");
        }

        if (!_colors.TryGetValue(token.Value.Reference!, out var color))
        {
            throw new InvalidDataException($"Unknown color token '{token.Value.Reference}'.");
        }

        return color;
    }

    /// <summary>
    /// Resolves a numeric token reference to a <see cref="double"/>.
    /// </summary>
    /// <param name="token">Token reference, or null.</param>
    /// <param name="fallback">Fallback value when the token is null.</param>
    /// <returns>Resolved number.</returns>
    /// <exception cref="InvalidDataException">Thrown when a token reference cannot be resolved.</exception>
    public double ResolveNumber(TokenRef? token, double fallback = 0)
    {
        if (token is null)
        {
            return fallback;
        }

        if (token.Value.IsNumber)
        {
            return token.Value.Number!.Value;
        }

        if (token.Value.IsText)
        {
            throw new InvalidDataException($"Numeric token '{token.Value.Raw}' is a text literal, not a number.");
        }

        if (!_numbers.TryGetValue(token.Value.Reference!, out var number))
        {
            throw new InvalidDataException($"Unknown numeric token '{token.Value.Reference}'.");
        }

        return number;
    }

    private static TokenRef? FirstNonNull(params TokenRef?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (candidate is not null)
            {
                return candidate;
            }
        }

        return null;
    }

    private static double? FirstNumber(params double?[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (candidate is not null)
            {
                return candidate;
            }
        }

        return null;
    }

    private static VisualStateLayer FirstLayer(params VisualStateLayer[] candidates)
    {
        foreach (var candidate in candidates)
        {
            if (candidate != VisualStateLayer.None)
            {
                return candidate;
            }
        }

        return VisualStateLayer.None;
    }

    private double? ResolveNumberOrNull(TokenRef? token) => token is null ? null : (double?)ResolveNumber(token);

    private SizeSpec ResolveSize(VisualSpec spec, string size)
    {
        if (spec.Sizes.TryGetValue(size, out var exact) && exact is not null)
        {
            return exact;
        }

        if (spec.Sizes.TryGetValue("md", out var md) && md is not null)
        {
            return md;
        }

        return new SizeSpec();
    }

    private static string? SurfaceTokenName(TokenRef? token) => TokenReferenceName(token);

    private static string? BorderTokenName(TokenRef? token) => TokenReferenceName(token);

    private static string? LabelTokenName(TokenRef? token) => TokenReferenceName(token);

    private static string? TokenReferenceName(TokenRef? token) =>
        token is not null && token.Value.IsReference ? token.Value.Reference : null;

    private static string? ResolveShadow(TokenRef? shadow)
    {
        if (shadow is null)
        {
            return null;
        }

        if (shadow.Value.IsText)
        {
            return string.Equals(shadow.Value.Raw, "none", StringComparison.OrdinalIgnoreCase)
                ? null
                : shadow.Value.Raw;
        }

        if (shadow.Value.IsReference)
        {
            return shadow.Value.Reference;
        }

        return null;
    }

    private static StateSpec? TryVariantState(VisualSpec spec, string? variant, VisualState state)
    {
        if (variant is null || !spec.Variants.TryGetValue(variant, out var variantSpec) || variantSpec is null)
        {
            return null;
        }

        return variantSpec.States.TryGetValue(state, out var s) && s is not null ? s : null;
    }

    private static Dictionary<string, BasaltoColor> BuildColorMap(SemanticPalette palette) =>
        new(StringComparer.Ordinal)
        {
            ["color.surface.base"] = palette.SurfaceBase,
            ["color.surface.raised"] = palette.SurfaceRaised,
            ["color.surface.sunken"] = palette.SurfaceSunken,
            ["color.surface.overlay"] = palette.SurfaceOverlay,
            ["color.onSurface.primary"] = palette.OnSurfacePrimary,
            ["color.onSurface.secondary"] = palette.OnSurfaceSecondary,
            ["color.onSurface.disabled"] = palette.OnSurfaceDisabled,
            ["color.border.hairline"] = palette.BorderHairline,
            ["color.border.subtle"] = palette.BorderSubtle,
            ["color.border.strong"] = palette.BorderStrong,
            ["color.border.control"] = palette.BorderControl,
            ["color.accent.default"] = palette.AccentDefault,
            ["color.accent.hover"] = palette.AccentHover,
            ["color.accent.pressed"] = palette.AccentPressed,
            ["color.accent.container"] = palette.AccentContainer,
            ["color.accent.onContainer"] = palette.AccentOnContainer,
            ["color.onAccent"] = palette.OnAccent,
            ["color.focus.ring"] = palette.FocusRing,
            ["color.focus.halo"] = palette.FocusHalo,
            ["color.selection.container"] = palette.SelectionContainer,
            ["color.selection.onContainer"] = palette.SelectionOnContainer,
            ["color.selection.indicator"] = palette.SelectionIndicator,
            ["color.gridCellEditingBorder"] = palette.GridCellEditingBorder,
            ["color.gridCellEditingBackground"] = palette.GridCellEditingBackground,
            ["color.gridCellErrorBorder"] = palette.GridCellErrorBorder,
            ["color.gridCellErrorText"] = palette.GridCellErrorText,
            ["color.danger.container"] = palette.DangerContainer,
            ["color.danger.onContainer"] = palette.DangerOnContainer,
            ["color.danger.default"] = palette.DangerDefault,
            ["color.danger.onDefault"] = palette.DangerOnDefault,
            ["color.success.container"] = palette.SuccessContainer,
            ["color.success.onContainer"] = palette.SuccessOnContainer,
            ["color.success.default"] = palette.SuccessDefault,
            ["color.success.onDefault"] = palette.SuccessOnDefault,
            ["color.warning.container"] = palette.WarningContainer,
            ["color.warning.onContainer"] = palette.WarningOnContainer,
            ["color.warning.default"] = palette.WarningDefault,
            ["color.warning.onDefault"] = palette.WarningOnDefault,
            ["color.info.container"] = palette.InfoContainer,
            ["color.info.onContainer"] = palette.InfoOnContainer,
            ["color.info.default"] = palette.InfoDefault,
            ["color.info.onDefault"] = palette.InfoOnDefault,
            ["color.overlay.scrim"] = palette.OverlayScrim,
            ["color.data.series.1"] = palette.DataSeries1,
            ["color.data.series.2"] = palette.DataSeries2,
            ["color.data.series.3"] = palette.DataSeries3,
            ["color.data.series.4"] = palette.DataSeries4,
            ["color.data.series.5"] = palette.DataSeries5,
            ["color.data.series.6"] = palette.DataSeries6,
            ["color.data.series.7"] = palette.DataSeries7,
            ["color.data.series.8"] = palette.DataSeries8,
        };

    private static Dictionary<string, double> BuildNumberMap() =>
        new(StringComparer.Ordinal)
        {
            ["space.0"] = DesignTokens.Spacing0,
            ["space.2"] = DesignTokens.Spacing2,
            ["space.4"] = DesignTokens.Spacing4,
            ["space.8"] = DesignTokens.Spacing8,
            ["space.12"] = DesignTokens.Spacing12,
            ["space.16"] = DesignTokens.Spacing16,
            ["space.24"] = DesignTokens.Spacing24,
            ["space.32"] = DesignTokens.Spacing32,
            ["space.48"] = DesignTokens.Spacing48,
            ["space.64"] = DesignTokens.Spacing64,
            ["radius.none"] = DesignTokens.RadiusNone,
            ["radius.sm"] = DesignTokens.RadiusSm,
            ["radius.md"] = DesignTokens.RadiusMd,
            ["radius.lg"] = DesignTokens.RadiusLg,
            ["radius.xl"] = DesignTokens.RadiusXl,
            ["radius.full"] = DesignTokens.RadiusFull,
            ["font.size.display"] = DesignTokens.FontSizeDisplay,
            ["font.size.title"] = DesignTokens.FontSizeTitle,
            ["font.size.subtitle"] = DesignTokens.FontSizeSubtitle,
            ["font.size.body"] = DesignTokens.FontSizeBody,
            ["font.size.label"] = DesignTokens.FontSizeLabel,
            ["font.size.caption"] = DesignTokens.FontSizeCaption,
            ["font.weight.regular"] = DesignTokens.FontWeightRegular,
            ["font.weight.medium"] = DesignTokens.FontWeightMedium,
            ["font.weight.semibold"] = DesignTokens.FontWeightSemibold,
            ["font.weight.bold"] = DesignTokens.FontWeightBold,
            ["font.lineHeight.tight"] = DesignTokens.LineHeightTight,
            ["font.lineHeight.normal"] = DesignTokens.LineHeightNormal,
            ["font.lineHeight.relaxed"] = DesignTokens.LineHeightRelaxed,
            ["motion.duration.instant"] = DesignTokens.DurationInstant,
            ["motion.duration.fast"] = DesignTokens.DurationFast,
            ["motion.duration.normal"] = DesignTokens.DurationNormal,
            ["motion.duration.slow"] = DesignTokens.DurationSlow,
            ["motion.duration.emphasized"] = DesignTokens.DurationEmphasized,
            ["motion.spring.stiffness"] = DesignTokens.SpringStiffness,
            ["motion.spring.damping"] = DesignTokens.SpringDamping,
            ["motion.spring.mass"] = DesignTokens.SpringMass,
            ["opacity.state.hover"] = DesignTokens.StateHover,
            ["opacity.state.focus"] = DesignTokens.StateFocus,
            ["opacity.state.pressed"] = DesignTokens.StatePressed,
            ["opacity.state.dragged"] = DesignTokens.StateDragged,
            ["opacity.state.disabledContainer"] = DesignTokens.StateDisabledContainer,
            ["opacity.state.disabledContent"] = DesignTokens.StateDisabledContent,
            ["focus.ringWidth"] = DesignTokens.FocusRingWidth,
            ["focus.ringOffset"] = DesignTokens.FocusRingOffset,
        };
}
