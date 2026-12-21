namespace Basalto.Gallery.Maui;

public sealed class App : Application
{
    public App()
    {
        UserAppTheme = AppTheme.Light;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage())
        {
            Title = "Galería de Basalto",
            Width = 1100,
            Height = 760,
            MinimumWidth = 760,
            MinimumHeight = 520,
        };
}
