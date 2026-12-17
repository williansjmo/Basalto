namespace Basalto.Core.Theming;

/// <summary>
/// Identifies a Basalto theme variant.
/// </summary>
public enum ThemeVariant
{
    /// <summary>The default light theme.</summary>
    Light,

    /// <summary>The dark theme.</summary>
    Dark,

    /// <summary>The high-contrast theme.</summary>
    HighContrast,

    /// <summary>
    /// Follows the host preference (operating system, browser or application setting).
    /// Resolved to <see cref="Light"/>, <see cref="Dark"/> or <see cref="HighContrast"/> by the host.
    /// </summary>
    System,
}
