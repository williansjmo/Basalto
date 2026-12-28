using System.Windows.Media;
using Basalto.Core.Theming;

namespace Basalto.Wpf;

/// <summary>
/// Provides the active Basalto theme for WPF controls and helper methods to convert
/// Basalto colors to <see cref="Color"/>.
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

    /// <summary>Converts a <see cref="BasaltoColor"/> to a WPF <see cref="Color"/>.</summary>
    /// <param name="color">The Basalto color to convert.</param>
    /// <returns>The equivalent WPF color.</returns>
    public static Color ToColor(BasaltoColor color) =>
        Color.FromArgb(color.A, color.R, color.G, color.B);
}
