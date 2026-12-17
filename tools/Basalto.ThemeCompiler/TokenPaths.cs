using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

namespace Basalto.ThemeCompiler;

/// <summary>
/// Naming and formatting conventions shared by every generated target.
/// </summary>
internal static partial class TokenPaths
{
    /// <summary>
    /// Converts a dotted token path (for example <c>color.onSurface.primary</c>)
    /// into kebab case segments joined by hyphens (<c>color-on-surface-primary</c>).
    /// </summary>
    public static string Kebab(string path)
    {
        var segments = path.Split('.');
        var builder = new StringBuilder(path.Length + 8);
        for (var i = 0; i < segments.Length; i++)
        {
            if (i > 0)
            {
                builder.Append('-');
            }

            builder.Append(KebabSegment(segments[i]));
        }

        return builder.ToString();
    }

    /// <summary>CSS custom property name for a token path (<c>--bsl-...</c>).</summary>
    public static string CssVar(string path) => "--bsl-" + Kebab(path);

    /// <summary>CSS reference to a token's custom property (<c>var(--bsl-...)</c>).</summary>
    public static string CssVarRef(string path) => $"var({CssVar(path)})";

    /// <summary>
    /// Pascal-cases each dot-separated segment, preserving inner camel case
    /// (<c>color.onSurface.primary</c> becomes <c>ColorOnSurfacePrimary</c>).
    /// </summary>
    public static string Pascal(string path)
    {
        var builder = new StringBuilder(path.Length);
        foreach (var segment in path.Split('.'))
        {
            if (segment.Length == 0)
            {
                continue;
            }

            builder.Append(char.ToUpperInvariant(segment[0]));
            if (segment.Length > 1)
            {
                builder.Append(segment.AsSpan(1));
            }
        }

        return builder.ToString();
    }

    /// <summary>Formats a number invariantly without trailing zeros.</summary>
    public static string Number(double value)
    {
        if (value == 0)
        {
            return "0";
        }

        return value.ToString("0.############", CultureInfo.InvariantCulture);
    }

    /// <summary>Formats DIPs as CSS <c>rem</c> assuming a 16px reference root font size.</summary>
    public static string Rem(double dips)
    {
        if (dips == 0)
        {
            return "0";
        }

        return Number(dips / 16.0) + "rem";
    }

    /// <summary>Formats DIPs as CSS pixels.</summary>
    public static string Px(double dips)
    {
        if (dips == 0)
        {
            return "0";
        }

        return Number(dips) + "px";
    }

    /// <summary>Extracts the reference path from a token reference such as <c>{color.accent.600}</c>.</summary>
    public static bool TryGetReference(string value, out string reference)
    {
        var trimmed = value.AsSpan().Trim();
        if (trimmed.Length > 2 && trimmed[0] == '{' && trimmed[^1] == '}')
        {
            reference = trimmed[1..^1].Trim().ToString();
            return true;
        }

        reference = string.Empty;
        return false;
    }

    private static string KebabSegment(string segment)
    {
        var spaced = CamelBoundary().Replace(segment, "-");
        return spaced.ToLowerInvariant();
    }

    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])", RegexOptions.CultureInvariant)]
    private static partial Regex CamelBoundary();
}
