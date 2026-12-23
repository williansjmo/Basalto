using Basalto.Core.Theming;

namespace Basalto.Maui;

/// <summary>
/// Provides the active Basalto theme for .NET MAUI controls and helpers to convert Basalto colors
/// and token names to <see cref="MauiColor"/>.
/// </summary>
public static class BasaltoTheme
{
    private static Theme current = ThemeCatalog.Light;

    /// <summary>Gets or sets the active theme. Defaults to <see cref="ThemeCatalog.Light"/>.</summary>
    public static Theme Current
    {
        get => current;
        set
        {
            ArgumentNullException.ThrowIfNull(value);
            if (ReferenceEquals(current, value))
            {
                return;
            }

            current = value;
            ThemeChanged?.Invoke(null, EventArgs.Empty);
        }
    }

    /// <summary>Occurs when the active theme changes.</summary>
    public static event EventHandler? ThemeChanged;

    /// <summary>Gets the semantic palette of the active theme.</summary>
    public static SemanticPalette Palette => current.Palette;

    /// <summary>Applies the light theme.</summary>
    public static void UseLight() => Current = ThemeCatalog.Light;

    /// <summary>Applies the dark theme.</summary>
    public static void UseDark() => Current = ThemeCatalog.Dark;

    /// <summary>Applies the high-contrast theme.</summary>
    public static void UseHighContrast() => Current = ThemeCatalog.HighContrast;

    /// <summary>Converts a <see cref="BasaltoColor"/> to a <see cref="MauiColor"/>.</summary>
    /// <param name="color">The Basalto color to convert.</param>
    /// <returns>The equivalent MAUI Graphics color.</returns>
    public static MauiColor ToColor(BasaltoColor color) =>
        new(color.R / 255f, color.G / 255f, color.B / 255f, color.A / 255f);

    /// <summary>Converts a <see cref="BasaltoColor"/> to a <see cref="MauiColor"/> with an additional opacity multiplier.</summary>
    /// <param name="color">The Basalto color to convert.</param>
    /// <param name="opacity">Opacity multiplier in the 0..1 range.</param>
    /// <returns>The equivalent MAUI Graphics color with the combined alpha.</returns>
    public static MauiColor ToColor(BasaltoColor color, double opacity)
    {
        var alpha = Math.Clamp(opacity, 0, 1) * (color.A / 255.0);
        return new MauiColor(color.R / 255f, color.G / 255f, color.B / 255f, (float)alpha);
    }

    /// <summary>
    /// Resolves a semantic or chart token name (for example <c>color.accent.default</c> or
    /// <c>chart.series.1</c>) to a <see cref="BasaltoColor"/> of the active theme palette.
    /// </summary>
    /// <param name="token">Token path used by the shared rendering scene builders.</param>
    /// <returns>The resolved Basalto color for the active theme.</returns>
    /// <exception cref="ArgumentException">Thrown when <paramref name="token"/> is empty or whitespace.</exception>
    public static BasaltoColor ResolveColor(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);
        SemanticPalette palette = Palette;
        return token switch
        {
            "color.surface.base" => palette.SurfaceBase,
            "color.surface.raised" => palette.SurfaceRaised,
            "color.surface.sunken" => palette.SurfaceSunken,
            "color.surface.overlay" => palette.SurfaceOverlay,
            "color.onSurface.primary" => palette.OnSurfacePrimary,
            "color.onSurface.secondary" => palette.OnSurfaceSecondary,
            "color.onSurface.disabled" => palette.OnSurfaceDisabled,
            "color.border.hairline" => palette.BorderHairline,
            "color.border.subtle" => palette.BorderSubtle,
            "color.border.strong" => palette.BorderStrong,
            "color.border.control" => palette.BorderControl,
            "color.accent.default" => palette.AccentDefault,
            "color.accent.hover" => palette.AccentHover,
            "color.accent.pressed" => palette.AccentPressed,
            "color.accent.container" => palette.AccentContainer,
            "color.accent.onContainer" => palette.AccentOnContainer,
            "color.onAccent" => palette.OnAccent,
            "color.focus.ring" => palette.FocusRing,
            "color.focus.halo" => palette.FocusHalo,
            "color.selection.container" => palette.SelectionContainer,
            "color.selection.onContainer" => palette.SelectionOnContainer,
            "color.selection.indicator" => palette.SelectionIndicator,
            "color.danger.container" => palette.DangerContainer,
            "color.danger.onContainer" => palette.DangerOnContainer,
            "color.danger.default" => palette.DangerDefault,
            "color.danger.onDefault" => palette.DangerOnDefault,
            "color.success.container" => palette.SuccessContainer,
            "color.success.onContainer" => palette.SuccessOnContainer,
            "color.success.default" => palette.SuccessDefault,
            "color.success.onDefault" => palette.SuccessOnDefault,
            "color.warning.container" => palette.WarningContainer,
            "color.warning.onContainer" => palette.WarningOnContainer,
            "color.warning.default" => palette.WarningDefault,
            "color.warning.onDefault" => palette.WarningOnDefault,
            "color.info.container" => palette.InfoContainer,
            "color.info.onContainer" => palette.InfoOnContainer,
            "color.info.default" => palette.InfoDefault,
            "color.info.onDefault" => palette.InfoOnDefault,
            "color.overlay.scrim" => palette.OverlayScrim,
            "color.data.series.1" or "chart.series.1" => palette.DataSeries1,
            "color.data.series.2" or "chart.series.2" => palette.DataSeries2,
            "color.data.series.3" or "chart.series.3" => palette.DataSeries3,
            "color.data.series.4" or "chart.series.4" => palette.DataSeries4,
            "color.data.series.5" or "chart.series.5" => palette.DataSeries5,
            "color.data.series.6" or "chart.series.6" => palette.DataSeries6,
            "color.data.series.7" or "chart.series.7" => palette.DataSeries7,
            "color.data.series.8" or "chart.series.8" => palette.DataSeries8,
            _ => palette.OnSurfacePrimary,
        };
    }

    /// <summary>
    /// Resolves a semantic or chart token name against the active theme palette and converts it to a <see cref="MauiColor"/>.
    /// </summary>
    /// <param name="token">Token path used by the shared rendering scene builders.</param>
    /// <returns>The resolved color for the active theme.</returns>
    public static MauiColor ResolveToken(string token) => ToColor(ResolveColor(token));
}
