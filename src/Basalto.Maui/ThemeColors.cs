using Microsoft.Maui.Graphics;

namespace Basalto.Maui;

/// <summary>
/// Color shortcuts from the active <see cref="BasaltoTheme"/> palette for MAUI controls.
/// </summary>
internal static class ThemeColors
{
    public static MauiColor SurfaceBase => BasaltoTheme.ToColor(BasaltoTheme.Palette.SurfaceBase);

    public static MauiColor SurfaceRaised => BasaltoTheme.ToColor(BasaltoTheme.Palette.SurfaceRaised);

    public static MauiColor SurfaceSunken => BasaltoTheme.ToColor(BasaltoTheme.Palette.SurfaceSunken);

    public static MauiColor OnSurfacePrimary => BasaltoTheme.ToColor(BasaltoTheme.Palette.OnSurfacePrimary);

    public static MauiColor OnSurfaceSecondary => BasaltoTheme.ToColor(BasaltoTheme.Palette.OnSurfaceSecondary);

    public static MauiColor OnSurfaceDisabled => BasaltoTheme.ToColor(BasaltoTheme.Palette.OnSurfaceDisabled);

    public static MauiColor BorderSubtle => BasaltoTheme.ToColor(BasaltoTheme.Palette.BorderSubtle);

    public static MauiColor BorderStrong => BasaltoTheme.ToColor(BasaltoTheme.Palette.BorderStrong);

    public static MauiColor AccentDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.AccentDefault);

    public static MauiColor AccentHover => BasaltoTheme.ToColor(BasaltoTheme.Palette.AccentHover);

    public static MauiColor AccentPressed => BasaltoTheme.ToColor(BasaltoTheme.Palette.AccentPressed);

    public static MauiColor OnAccent => BasaltoTheme.ToColor(BasaltoTheme.Palette.OnAccent);

    public static MauiColor FocusRing => BasaltoTheme.ToColor(BasaltoTheme.Palette.FocusRing);

    public static MauiColor DangerContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.DangerContainer);

    public static MauiColor DangerOnContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.DangerOnContainer);

    public static MauiColor DangerDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.DangerDefault);

    public static MauiColor DangerOnDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.DangerOnDefault);

    public static MauiColor SuccessContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.SuccessContainer);

    public static MauiColor SuccessOnContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.SuccessOnContainer);

    public static MauiColor SuccessDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.SuccessDefault);

    public static MauiColor WarningContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.WarningContainer);

    public static MauiColor WarningOnContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.WarningOnContainer);

    public static MauiColor WarningDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.WarningDefault);

    public static MauiColor InfoContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.InfoContainer);

    public static MauiColor InfoOnContainer => BasaltoTheme.ToColor(BasaltoTheme.Palette.InfoOnContainer);

    public static MauiColor InfoDefault => BasaltoTheme.ToColor(BasaltoTheme.Palette.InfoDefault);

    public static MauiColor Transparent => Colors.Transparent;
}
