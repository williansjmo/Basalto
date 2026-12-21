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

    /// <summary>Gets the subtle border color of the active theme.</summary>
    public static System.Drawing.Color BorderSubtle => ToColor(Palette.BorderSubtle);

    /// <summary>Gets the strong border color of the active theme.</summary>
    public static System.Drawing.Color BorderStrong => ToColor(Palette.BorderStrong);

    /// <summary>Gets the accent color of the active theme.</summary>
    public static System.Drawing.Color AccentDefault => ToColor(Palette.AccentDefault);

    /// <summary>Gets the accent hover color of the active theme.</summary>
    public static System.Drawing.Color AccentHover => ToColor(Palette.AccentHover);

    /// <summary>Gets the accent pressed color of the active theme.</summary>
    public static System.Drawing.Color AccentPressed => ToColor(Palette.AccentPressed);

    /// <summary>Gets the on-accent text color of the active theme.</summary>
    public static System.Drawing.Color OnAccent => ToColor(Palette.OnAccent);

    /// <summary>Gets the focus ring color of the active theme.</summary>
    public static System.Drawing.Color FocusRing => ToColor(Palette.FocusRing);
}
