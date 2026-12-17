namespace Basalto.Core.Theming;

/// <summary>
/// WCAG 2.x contrast thresholds shared by theme audits and tests.
/// </summary>
public static class Contrast
{
    /// <summary>Minimum contrast ratio for normal-size text (WCAG AA, 4.5:1).</summary>
    public const double TextMinimum = 4.5;

    /// <summary>Minimum contrast ratio for large text and graphical objects (WCAG AA, 3:1).</summary>
    public const double LargeTextMinimum = 3.0;

    /// <summary>Minimum contrast ratio for user-interface components and graphical objects (WCAG AA, 3:1).</summary>
    public const double NonTextMinimum = 3.0;

    /// <summary>
    /// Computes the WCAG contrast ratio between two colors.
    /// </summary>
    /// <param name="foreground">Foreground color.</param>
    /// <param name="background">Background color.</param>
    /// <returns>The contrast ratio from 1.0 to 21.0.</returns>
    public static double Ratio(BasaltoColor foreground, BasaltoColor background) =>
        foreground.ContrastRatio(background);

    /// <summary>
    /// Returns whether a contrast ratio satisfies a minimum threshold.
    /// </summary>
    /// <param name="ratio">Measured contrast ratio.</param>
    /// <param name="minimum">Minimum required ratio.</param>
    /// <returns><see langword="true"/> when the ratio meets or exceeds the threshold.</returns>
    public static bool Meets(double ratio, double minimum) => ratio >= minimum;

    /// <summary>
    /// Resolves the minimum ratio for a named audit category (<c>text</c>, <c>largeText</c> or <c>nonText</c>).
    /// </summary>
    /// <param name="category">Category name.</param>
    /// <returns>The minimum contrast ratio.</returns>
    /// <exception cref="ArgumentException">Thrown when the category is unknown.</exception>
    public static double MinimumFor(string category) => category switch
    {
        "text" => TextMinimum,
        "largeText" => LargeTextMinimum,
        "nonText" => NonTextMinimum,
        _ => throw new ArgumentException($"Unknown contrast category '{category}'.", nameof(category)),
    };
}
