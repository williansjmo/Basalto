using Basalto.Core.Motion;

namespace Basalto.Maui;

/// <summary>
/// Exposes the host's reduced-motion preference (<see cref="MotionPreference"/>) so Basalto controls can skip
/// indeterminate animations. The preference is sampled from the platform settings each time it is read.
/// </summary>
public static class MotionPreferences
{
    /// <summary>
    /// Gets a value indicating whether the host requests reduced motion. On Android the animator duration scale
    /// must be zero; on iOS and Mac Catalyst <c>UIAccessibility.IsReduceMotionEnabled</c> is used; on Windows
    /// <c>UISettings.AnimationsEnabled</c> is inverted. Unsupported hosts return <see langword="false"/>.
    /// </summary>
    public static bool IsReducedMotionEnabled
    {
        get
        {
#if ANDROID
            try
            {
                var resolver = Android.App.Application.Context.ContentResolver;
                if (resolver is not null)
                {
                    float scale = Android.Provider.Settings.Global.GetFloat(
                        resolver,
                        Android.Provider.Settings.Global.AnimatorDurationScale,
                        1f);
                    return scale <= 0f;
                }
            }
            catch (Exception)
            {
                // Platform settings may be unavailable during early startup; fall back to full motion.
            }

            return false;
#elif IOS || MACCATALYST
            return UIKit.UIAccessibility.IsReduceMotionEnabled;
#elif WINDOWS
            try
            {
                return !new Windows.UI.ViewManagement.UISettings().AnimationsEnabled;
            }
            catch (Exception)
            {
                // Settings can be unavailable in headless or unpackaged contexts; fall back to full motion.
                return false;
            }
#else
            return false;
#endif
        }
    }

    /// <summary>
    /// Gets the active host <see cref="MotionPreference"/>: <see cref="MotionPreference.Reduced"/> when
    /// <see cref="IsReducedMotionEnabled"/> is <see langword="true"/>; otherwise <see cref="MotionPreference.Full"/>.
    /// </summary>
    public static MotionPreference Current =>
        IsReducedMotionEnabled ? MotionPreference.Reduced : MotionPreference.Full;
}
