using Android.App;
using Android.Content.PM;
using Android.OS;

namespace Basalto.Gallery.Maui;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    LaunchMode = LaunchMode.SingleTop,
    ConfigurationChanges = ConfigChanges.ScreenSize
        | ConfigChanges.Orientation
        | ConfigChanges.UiMode
        | ConfigChanges.ScreenLayout
        | ConfigChanges.SmallestScreenSize
        | ConfigChanges.Density)]
public sealed class MainActivity : MauiAppCompatActivity
{
    /// <inheritdoc />
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        GalleryLaunchOptions.ControlSlug = Intent?.GetStringExtra("control");
        GalleryLaunchOptions.ThemeValue = Intent?.GetStringExtra("theme");
        base.OnCreate(savedInstanceState);
    }
}
