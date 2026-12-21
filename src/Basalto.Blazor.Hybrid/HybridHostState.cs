using Basalto.Core.Motion;
using Basalto.Core.Theming;

namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Immutable snapshot of the host state synchronized with a Blazor Hybrid WebView.
/// </summary>
public sealed record HybridHostState
{
    private readonly ThemeVariant _theme;
    private readonly MotionPreference _motionPreference;

    /// <summary>
    /// Initializes a new host state snapshot.
    /// </summary>
    /// <param name="theme">Theme requested by the host; <see cref="ThemeVariant.System"/> follows the host preference.</param>
    /// <param name="safeArea">Host safe area insets.</param>
    /// <param name="canGoBack">Whether the host can navigate back.</param>
    /// <param name="motionPreference">Whether the host requests reduced motion.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when an enum value is not defined.</exception>
    public HybridHostState(
        ThemeVariant theme = ThemeVariant.System,
        HybridSafeArea safeArea = default,
        bool canGoBack = false,
        MotionPreference motionPreference = MotionPreference.Full)
    {
        ValidateTheme(theme);
        _theme = theme;
        SafeArea = safeArea;
        CanGoBack = canGoBack;
        ValidateMotionPreference(motionPreference);
        _motionPreference = motionPreference;
    }

    /// <summary>Default state: system theme, no safe area, back navigation unavailable and full motion.</summary>
    public static HybridHostState Default { get; } = new();

    /// <summary>Gets the theme requested by the host.</summary>
    public ThemeVariant Theme
    {
        get => _theme;
        init
        {
            ValidateTheme(value);
            _theme = value;
        }
    }

    /// <summary>Gets the host safe area insets.</summary>
    public HybridSafeArea SafeArea { get; init; }

    /// <summary>Gets whether the host can navigate back.</summary>
    public bool CanGoBack { get; init; }

    /// <summary>Gets whether the host requests reduced motion.</summary>
    public MotionPreference MotionPreference
    {
        get => _motionPreference;
        init
        {
            ValidateMotionPreference(value);
            _motionPreference = value;
        }
    }

    private static void ValidateTheme(ThemeVariant theme)
    {
        if (!Enum.IsDefined(theme))
        {
            throw new ArgumentOutOfRangeException(nameof(theme), theme, "Unknown theme variant.");
        }
    }

    private static void ValidateMotionPreference(MotionPreference motionPreference)
    {
        if (!Enum.IsDefined(motionPreference))
        {
            throw new ArgumentOutOfRangeException(
                nameof(motionPreference),
                motionPreference,
                "Unknown motion preference.");
        }
    }
}
