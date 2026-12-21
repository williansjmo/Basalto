namespace Basalto.Blazor.Components;

/// <summary>Merges a generated class list with a caller-supplied <c>class</c> attribute.</summary>
internal static class ClassMerge
{
    public static string Merge(string baseClass, IReadOnlyDictionary<string, object>? additionalAttributes)
    {
        if (additionalAttributes is not null &&
            additionalAttributes.TryGetValue("class", out object? value) &&
            value?.ToString() is { Length: > 0 } extra)
        {
            return $"{baseClass} {extra}";
        }

        return baseClass;
    }
}
