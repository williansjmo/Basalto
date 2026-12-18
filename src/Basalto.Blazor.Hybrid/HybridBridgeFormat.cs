using System.Text.Json;
using Basalto.Core.Motion;
using Basalto.Core.Theming;

namespace Basalto.Blazor.Hybrid;

/// <summary>
/// Converts between the host bridge wire format (strings and primitive numbers) and
/// <see cref="HybridHostState"/> without reflection-based serializers.
/// </summary>
internal static class HybridBridgeFormat
{
    internal const string ModulePath = "./_content/Basalto.Blazor.Hybrid/basalto.hybrid.js";

    internal static string ThemeToValue(ThemeVariant theme) => theme switch
    {
        ThemeVariant.Light => "light",
        ThemeVariant.Dark => "dark",
        ThemeVariant.HighContrast => "high-contrast",
        _ => "system",
    };

    internal static string MotionToValue(MotionPreference motionPreference) =>
        motionPreference == MotionPreference.Reduced ? "reduced" : "full";

    internal static ThemeVariant ParseTheme(string? value) => value switch
    {
        "light" => ThemeVariant.Light,
        "dark" => ThemeVariant.Dark,
        "high-contrast" => ThemeVariant.HighContrast,
        _ => ThemeVariant.System,
    };

    internal static MotionPreference ParseMotion(string? value) =>
        value == "reduced" ? MotionPreference.Reduced : MotionPreference.Full;

    internal static double SanitizeLength(double value) =>
        double.IsFinite(value) && value > 0 ? value : 0;

    internal static HybridHostState CreateState(
        string? theme,
        double top,
        double right,
        double bottom,
        double left,
        bool canGoBack,
        string? motion) => new(
        ParseTheme(theme),
        new HybridSafeArea(
            SanitizeLength(top),
            SanitizeLength(right),
            SanitizeLength(bottom),
            SanitizeLength(left)),
        canGoBack,
        ParseMotion(motion));

    internal static HybridHostState ParseState(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
        {
            return HybridHostState.Default;
        }

        string? theme = ReadString(element, "theme");
        bool canGoBack = ReadBoolean(element, "canGoBack");
        string? motion = ReadString(element, "motion");
        double top = 0;
        double right = 0;
        double bottom = 0;
        double left = 0;
        if (element.TryGetProperty("safeArea", out JsonElement safeArea) &&
            safeArea.ValueKind == JsonValueKind.Object)
        {
            top = ReadLength(safeArea, "top");
            right = ReadLength(safeArea, "right");
            bottom = ReadLength(safeArea, "bottom");
            left = ReadLength(safeArea, "left");
        }

        return CreateState(theme, top, right, bottom, left, canGoBack, motion);
    }

    private static string? ReadString(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out JsonElement property) &&
        property.ValueKind == JsonValueKind.String
            ? property.GetString()
            : null;

    private static bool ReadBoolean(JsonElement element, string propertyName) =>
        element.TryGetProperty(propertyName, out JsonElement property) &&
        property.ValueKind is JsonValueKind.True or JsonValueKind.False &&
        property.GetBoolean();

    private static double ReadLength(JsonElement element, string propertyName)
    {
        if (!element.TryGetProperty(propertyName, out JsonElement property) ||
            property.ValueKind != JsonValueKind.Number ||
            !property.TryGetDouble(out double value))
        {
            return 0;
        }

        return SanitizeLength(value);
    }
}
