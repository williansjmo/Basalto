using Basalto.Core.Controls;

namespace Basalto.Blazor.Components;

/// <summary>Maps button parameters to deterministic CSS class names and validation helpers.</summary>
internal static class ButtonMarkup
{
    public static string BuildClass(
        string baseClass,
        ButtonVariant variant,
        ButtonSize size,
        IReadOnlyDictionary<string, object>? additionalAttributes)
    {
        string className = $"{baseClass} bsl-button--{VariantModifier(variant)} bsl-button--{SizeModifier(size)}";
        if (additionalAttributes is not null &&
            additionalAttributes.TryGetValue("class", out object? value) &&
            value?.ToString() is { Length: > 0 } extra)
        {
            className = $"{className} {extra}";
        }

        return className;
    }

    public static string NormalizeType(string? type) => type switch
    {
        null or "" => "button",
        "button" or "submit" or "reset" => type,
        _ => throw new ArgumentException("Button type must be 'button', 'submit' or 'reset'.", nameof(type)),
    };

    public static double IconPixels(ButtonSize size) => size switch
    {
        ButtonSize.Small => 16,
        ButtonSize.Medium => 18,
        ButtonSize.Large => 20,
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown button size."),
    };

    private static string VariantModifier(ButtonVariant variant) => variant switch
    {
        ButtonVariant.Primary => "primary",
        ButtonVariant.Secondary => "secondary",
        ButtonVariant.Outline => "outline",
        ButtonVariant.Ghost => "ghost",
        ButtonVariant.Danger => "danger",
        _ => throw new ArgumentOutOfRangeException(nameof(variant), variant, "Unknown button variant."),
    };

    private static string SizeModifier(ButtonSize size) => size switch
    {
        ButtonSize.Small => "sm",
        ButtonSize.Medium => "md",
        ButtonSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown button size."),
    };
}
