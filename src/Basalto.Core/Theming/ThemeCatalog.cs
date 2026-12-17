namespace Basalto.Core.Theming;

/// <summary>
/// Provides the generated built-in themes (light, dark and high contrast) and host preference resolution.
/// </summary>
public static partial class ThemeCatalog
{
    private static readonly Lazy<IReadOnlyList<Theme>> AllThemes = new(
        () => Array.AsReadOnly(new[] { Light, Dark, HighContrast }),
        LazyThreadSafetyMode.ExecutionAndPublication);

    /// <summary>Gets all built-in concrete themes in the order light, dark, high contrast.</summary>
    public static IReadOnlyList<Theme> All => AllThemes.Value;

    /// <summary>
    /// Resolves a requested variant against the host preferences.
    /// </summary>
    /// <param name="variant">Requested variant; <see cref="ThemeVariant.System"/> follows the host flags.</param>
    /// <param name="systemPrefersDark">Whether the host prefers a dark color scheme.</param>
    /// <param name="systemPrefersHighContrast">Whether the host requests increased contrast.</param>
    /// <returns>The concrete built-in theme.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="variant"/> is not a defined value.</exception>
    public static Theme Resolve(ThemeVariant variant, bool systemPrefersDark, bool systemPrefersHighContrast = false) => variant switch
    {
        ThemeVariant.Light => Light,
        ThemeVariant.Dark => Dark,
        ThemeVariant.HighContrast => HighContrast,
        ThemeVariant.System => systemPrefersHighContrast
            ? HighContrast
            : systemPrefersDark ? Dark : Light,
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown theme variant."),
    };
}
