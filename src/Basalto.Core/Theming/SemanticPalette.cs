namespace Basalto.Core.Theming;

/// <summary>
/// Resolved semantic colors of a <see cref="Theme"/>. Values are generated from
/// <c>themes/semantic.*.json</c> and audited for WCAG contrast.
/// </summary>
public sealed record SemanticPalette
{
    /// <summary>Gets the base application surface.</summary>
    public required BasaltoColor SurfaceBase { get; init; }

    /// <summary>Gets the raised surface used by cards, popups and dialogs.</summary>
    public required BasaltoColor SurfaceRaised { get; init; }

    /// <summary>Gets the sunken surface used behind grouped content.</summary>
    public required BasaltoColor SurfaceSunken { get; init; }

    /// <summary>Gets the overlay surface used by elevated menus, popovers and dialogs.</summary>
    public required BasaltoColor SurfaceOverlay { get; init; }

    /// <summary>Gets the primary content color on surfaces.</summary>
    public required BasaltoColor OnSurfacePrimary { get; init; }

    /// <summary>Gets the secondary content color on surfaces.</summary>
    public required BasaltoColor OnSurfaceSecondary { get; init; }

    /// <summary>Gets the disabled content color (WCAG exempts inactive controls from contrast minimums).</summary>
    public required BasaltoColor OnSurfaceDisabled { get; init; }

    /// <summary>Gets the decorative hairline border color for containers and separators.</summary>
    public required BasaltoColor BorderHairline { get; init; }

    /// <summary>Gets the subtle border color for containers and separators.</summary>
    public required BasaltoColor BorderSubtle { get; init; }

    /// <summary>Gets the strong border color for emphasized boundaries.</summary>
    public required BasaltoColor BorderStrong { get; init; }

    /// <summary>Gets the border color of interactive controls (meets 3:1 against surfaces).</summary>
    public required BasaltoColor BorderControl { get; init; }

    /// <summary>Gets the accent color in its rest state.</summary>
    public required BasaltoColor AccentDefault { get; init; }

    /// <summary>Gets the accent color in its hover state.</summary>
    public required BasaltoColor AccentHover { get; init; }

    /// <summary>Gets the accent color in its pressed state.</summary>
    public required BasaltoColor AccentPressed { get; init; }

    /// <summary>Gets the tonal accent container background color.</summary>
    public required BasaltoColor AccentContainer { get; init; }

    /// <summary>Gets the content color on accent containers.</summary>
    public required BasaltoColor AccentOnContainer { get; init; }

    /// <summary>Gets the content color drawn on top of accent fills.</summary>
    public required BasaltoColor OnAccent { get; init; }

    /// <summary>Gets the focus ring color.</summary>
    public required BasaltoColor FocusRing { get; init; }

    /// <summary>Gets the translucent focus halo color drawn around focused controls.</summary>
    public required BasaltoColor FocusHalo { get; init; }

    /// <summary>Gets the background color of selected rows and items.</summary>
    public required BasaltoColor SelectionContainer { get; init; }

    /// <summary>Gets the content color on selected containers.</summary>
    public required BasaltoColor SelectionOnContainer { get; init; }

    /// <summary>Gets the accent indicator color that marks selected rows and items.</summary>
    public required BasaltoColor SelectionIndicator { get; init; }

    /// <summary>Gets the border color of a grid cell in edit mode.</summary>
    public required BasaltoColor GridCellEditingBorder { get; init; }

    /// <summary>Gets the background color of a grid cell in edit mode.</summary>
    public required BasaltoColor GridCellEditingBackground { get; init; }

    /// <summary>Gets the border color of a grid cell with a validation error.</summary>
    public required BasaltoColor GridCellErrorBorder { get; init; }

    /// <summary>Gets the text color of a grid cell validation error.</summary>
    public required BasaltoColor GridCellErrorText { get; init; }

    /// <summary>Gets the danger container background color.</summary>
    public required BasaltoColor DangerContainer { get; init; }

    /// <summary>Gets the content color on danger containers.</summary>
    public required BasaltoColor DangerOnContainer { get; init; }

    /// <summary>Gets the solid danger fill color.</summary>
    public required BasaltoColor DangerDefault { get; init; }

    /// <summary>Gets the content color on solid danger fills.</summary>
    public required BasaltoColor DangerOnDefault { get; init; }

    /// <summary>Gets the success container background color.</summary>
    public required BasaltoColor SuccessContainer { get; init; }

    /// <summary>Gets the content color on success containers.</summary>
    public required BasaltoColor SuccessOnContainer { get; init; }

    /// <summary>Gets the solid success fill color.</summary>
    public required BasaltoColor SuccessDefault { get; init; }

    /// <summary>Gets the content color on solid success fills.</summary>
    public required BasaltoColor SuccessOnDefault { get; init; }

    /// <summary>Gets the warning container background color.</summary>
    public required BasaltoColor WarningContainer { get; init; }

    /// <summary>Gets the content color on warning containers.</summary>
    public required BasaltoColor WarningOnContainer { get; init; }

    /// <summary>Gets the solid warning fill color.</summary>
    public required BasaltoColor WarningDefault { get; init; }

    /// <summary>Gets the content color on solid warning fills.</summary>
    public required BasaltoColor WarningOnDefault { get; init; }

    /// <summary>Gets the info container background color.</summary>
    public required BasaltoColor InfoContainer { get; init; }

    /// <summary>Gets the content color on info containers.</summary>
    public required BasaltoColor InfoOnContainer { get; init; }

    /// <summary>Gets the solid info fill color.</summary>
    public required BasaltoColor InfoDefault { get; init; }

    /// <summary>Gets the content color on solid info fills.</summary>
    public required BasaltoColor InfoOnDefault { get; init; }

    /// <summary>Gets the overlay/scrim color.</summary>
    public required BasaltoColor OverlayScrim { get; init; }

    /// <summary>Gets data series color 1.</summary>
    public required BasaltoColor DataSeries1 { get; init; }

    /// <summary>Gets data series color 2.</summary>
    public required BasaltoColor DataSeries2 { get; init; }

    /// <summary>Gets data series color 3.</summary>
    public required BasaltoColor DataSeries3 { get; init; }

    /// <summary>Gets data series color 4.</summary>
    public required BasaltoColor DataSeries4 { get; init; }

    /// <summary>Gets data series color 5.</summary>
    public required BasaltoColor DataSeries5 { get; init; }

    /// <summary>Gets data series color 6.</summary>
    public required BasaltoColor DataSeries6 { get; init; }

    /// <summary>Gets data series color 7.</summary>
    public required BasaltoColor DataSeries7 { get; init; }

    /// <summary>Gets data series color 8.</summary>
    public required BasaltoColor DataSeries8 { get; init; }

    /// <summary>
    /// Returns the data series color for a 1-based series index (1 to 8).
    /// </summary>
    /// <param name="index">One-based series index between 1 and 8.</param>
    /// <returns>The series color.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside 1..8.</exception>
    public BasaltoColor GetDataSeries(int index) => index switch
    {
        1 => DataSeries1,
        2 => DataSeries2,
        3 => DataSeries3,
        4 => DataSeries4,
        5 => DataSeries5,
        6 => DataSeries6,
        7 => DataSeries7,
        8 => DataSeries8,
        _ => throw new ArgumentOutOfRangeException(nameof(index), index, "Data series index must be between 1 and 8."),
    };
}
