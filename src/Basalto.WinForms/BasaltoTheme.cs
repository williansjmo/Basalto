using Basalto.Core.Theming;

namespace Basalto.WinForms;

/// <summary>
/// Provides the active Basalto theme for Windows Forms controls and helper methods to convert
/// Basalto colors to <see cref="System.Drawing.Color"/>.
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

    /// <summary>Converts a <see cref="BasaltoColor"/> to a <see cref="System.Drawing.Color"/>.</summary>
    /// <param name="color">The Basalto color to convert.</param>
    /// <returns>The equivalent GDI+ color.</returns>
    public static System.Drawing.Color ToColor(BasaltoColor color) =>
        System.Drawing.Color.FromArgb(color.A, color.R, color.G, color.B);

    /// <summary>Gets the base surface color of the active theme.</summary>
    public static System.Drawing.Color SurfaceBase => ToColor(Palette.SurfaceBase);

    /// <summary>Gets the raised surface color of the active theme.</summary>
    public static System.Drawing.Color SurfaceRaised => ToColor(Palette.SurfaceRaised);

    /// <summary>Gets the sunken surface color of the active theme.</summary>
    public static System.Drawing.Color SurfaceSunken => ToColor(Palette.SurfaceSunken);

    /// <summary>Gets the primary text color of the active theme.</summary>
    public static System.Drawing.Color OnSurfacePrimary => ToColor(Palette.OnSurfacePrimary);

    /// <summary>Gets the secondary text color of the active theme.</summary>
    public static System.Drawing.Color OnSurfaceSecondary => ToColor(Palette.OnSurfaceSecondary);

    /// <summary>Gets the disabled text color of the active theme.</summary>
    public static System.Drawing.Color OnSurfaceDisabled => ToColor(Palette.OnSurfaceDisabled);

    /// <summary>Gets the surface overlay color of the active theme.</summary>
    public static System.Drawing.Color SurfaceOverlay => ToColor(Palette.SurfaceOverlay);

    /// <summary>Gets the decorative hairline border color of the active theme.</summary>
    public static System.Drawing.Color BorderHairline => ToColor(Palette.BorderHairline);

    /// <summary>Gets the subtle border color of the active theme.</summary>
    public static System.Drawing.Color BorderSubtle => ToColor(Palette.BorderSubtle);

    /// <summary>Gets the strong border color of the active theme.</summary>
    public static System.Drawing.Color BorderStrong => ToColor(Palette.BorderStrong);

    /// <summary>Gets the control border color of the active theme.</summary>
    public static System.Drawing.Color BorderControl => ToColor(Palette.BorderControl);

    /// <summary>Gets the accent color of the active theme.</summary>
    public static System.Drawing.Color AccentDefault => ToColor(Palette.AccentDefault);

    /// <summary>Gets the accent hover color of the active theme.</summary>
    public static System.Drawing.Color AccentHover => ToColor(Palette.AccentHover);

    /// <summary>Gets the accent pressed color of the active theme.</summary>
    public static System.Drawing.Color AccentPressed => ToColor(Palette.AccentPressed);

    /// <summary>Gets the tonal accent container color of the active theme.</summary>
    public static System.Drawing.Color AccentContainer => ToColor(Palette.AccentContainer);

    /// <summary>Gets the content color on accent containers of the active theme.</summary>
    public static System.Drawing.Color AccentOnContainer => ToColor(Palette.AccentOnContainer);

    /// <summary>Gets the on-accent text color of the active theme.</summary>
    public static System.Drawing.Color OnAccent => ToColor(Palette.OnAccent);

    /// <summary>Gets the focus ring color of the active theme.</summary>
    public static System.Drawing.Color FocusRing => ToColor(Palette.FocusRing);

    /// <summary>Gets the focus halo color of the active theme.</summary>
    public static System.Drawing.Color FocusHalo => ToColor(Palette.FocusHalo);

    /// <summary>Gets the selection container background color of the active theme.</summary>
    public static System.Drawing.Color SelectionContainer => ToColor(Palette.SelectionContainer);

    /// <summary>Gets the selection content color of the active theme.</summary>
    public static System.Drawing.Color SelectionOnContainer => ToColor(Palette.SelectionOnContainer);

    /// <summary>Gets the selection indicator color of the active theme.</summary>
    public static System.Drawing.Color SelectionIndicator => ToColor(Palette.SelectionIndicator);

    /// <summary>Gets the success container color of the active theme.</summary>
    public static System.Drawing.Color SuccessContainer => ToColor(Palette.SuccessContainer);

    /// <summary>Gets the success content color of the active theme.</summary>
    public static System.Drawing.Color SuccessOnContainer => ToColor(Palette.SuccessOnContainer);

    /// <summary>Gets the warning container color of the active theme.</summary>
    public static System.Drawing.Color WarningContainer => ToColor(Palette.WarningContainer);

    /// <summary>Gets the warning content color of the active theme.</summary>
    public static System.Drawing.Color WarningOnContainer => ToColor(Palette.WarningOnContainer);

    /// <summary>Gets the danger container color of the active theme.</summary>
    public static System.Drawing.Color DangerContainer => ToColor(Palette.DangerContainer);

    /// <summary>Gets the danger content color of the active theme.</summary>
    public static System.Drawing.Color DangerOnContainer => ToColor(Palette.DangerOnContainer);

    /// <summary>Gets the info container color of the active theme.</summary>
    public static System.Drawing.Color InfoContainer => ToColor(Palette.InfoContainer);

    /// <summary>Gets the info content color of the active theme.</summary>
    public static System.Drawing.Color InfoOnContainer => ToColor(Palette.InfoOnContainer);

    /// <summary>Gets the danger default color of the active theme.</summary>
    public static System.Drawing.Color DangerDefault => ToColor(Palette.DangerDefault);

    /// <summary>Gets the success default color of the active theme.</summary>
    public static System.Drawing.Color SuccessDefault => ToColor(Palette.SuccessDefault);

    /// <summary>Gets the warning default color of the active theme.</summary>
    public static System.Drawing.Color WarningDefault => ToColor(Palette.WarningDefault);

    /// <summary>Gets the info default color of the active theme.</summary>
    public static System.Drawing.Color InfoDefault => ToColor(Palette.InfoDefault);
}
