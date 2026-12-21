namespace Basalto.Maui;

/// <summary>
/// Subscribes a control to <see cref="BasaltoTheme.ThemeChanged"/> while it is loaded in the visual tree.
/// </summary>
internal static class ThemeHelper
{
    /// <summary>
    /// Applies the current theme immediately and re-applies it whenever the active theme changes while
    /// <paramref name="element"/> is loaded.
    /// </summary>
    /// <param name="element">Element whose lifetime controls the event subscription.</param>
    /// <param name="applyTheme">Callback that updates colors and sizes from the active theme.</param>
    public static void Attach(VisualElement element, Action applyTheme)
    {
        ArgumentNullException.ThrowIfNull(element);
        ArgumentNullException.ThrowIfNull(applyTheme);

        var subscribed = false;

        void OnThemeChanged(object? sender, EventArgs e) => applyTheme();

        element.Loaded += (_, _) =>
        {
            if (!subscribed)
            {
                BasaltoTheme.ThemeChanged += OnThemeChanged;
                subscribed = true;
            }

            applyTheme();
        };

        element.Unloaded += (_, _) =>
        {
            if (subscribed)
            {
                BasaltoTheme.ThemeChanged -= OnThemeChanged;
                subscribed = false;
            }
        };

        applyTheme();
    }
}
