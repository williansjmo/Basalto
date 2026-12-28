namespace Basalto.Gallery.Maui;

/// <summary>
/// Optional initial selection consumed once by <see cref="MainPage"/> when the app is launched from
/// an Android intent extra (for example <c>adb shell am start ... --es control toggle-switch</c>).
/// </summary>
public static class GalleryLaunchOptions
{
    /// <summary>Gets or sets the initial control slug.</summary>
    public static string? ControlSlug { get; set; }

    /// <summary>Gets or sets the initial theme value.</summary>
    public static string? ThemeValue { get; set; }
}
