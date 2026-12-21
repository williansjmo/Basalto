using System.Text;

namespace Basalto.Core.Rendering;

/// <summary>
/// Maps Basalto token paths (for example <c>color.onSurface.primary</c> or <c>chart.series.1</c>)
/// to the CSS custom property names emitted by the theme compiler (<c>--bsl-color-on-surface-primary</c>,
/// <c>--bsl-chart-series-1</c>).
/// </summary>
public static class CssTokenVariables
{
    private const string Prefix = "--bsl-";

    /// <summary>
    /// Converts a dotted, camelCase token path into its CSS custom property name.
    /// </summary>
    /// <param name="token">Token path such as <c>color.border.subtle</c>. Dots separate segments; segments cannot be empty and may contain only ASCII letters and digits.</param>
    /// <returns>The custom property name, including the leading <c>--bsl-</c> prefix.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="token"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="token"/> is empty, whitespace, has an empty segment or contains unsupported characters.</exception>
    public static string Name(string token)
    {
        ArgumentNullException.ThrowIfNull(token);
        if (string.IsNullOrWhiteSpace(token))
        {
            throw new ArgumentException("Token names cannot be empty or whitespace.", nameof(token));
        }

        string[] segments = token.Split('.');
        StringBuilder builder = new(token.Length + Prefix.Length);
        builder.Append(Prefix);
        for (int i = 0; i < segments.Length; i++)
        {
            string segment = segments[i];
            if (segment.Length == 0)
            {
                throw new ArgumentException($"Token '{token}' contains an empty segment.", nameof(token));
            }

            if (i > 0)
            {
                builder.Append('-');
            }

            AppendKebabSegment(builder, segment, token);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Converts a token path into a CSS <c>var(...)</c> reference to its custom property.
    /// </summary>
    /// <param name="token">Token path such as <c>color.onSurface.primary</c>.</param>
    /// <returns>A reference in the form <c>var(--bsl-...)</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="token"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="token"/> is not a valid token path.</exception>
    public static string Reference(string token) => $"var({Name(token)})";

    private static void AppendKebabSegment(StringBuilder builder, string segment, string token)
    {
        for (int i = 0; i < segment.Length; i++)
        {
            char character = segment[i];
            if (!char.IsAsciiLetterOrDigit(character))
            {
                throw new ArgumentException($"Token '{token}' contains unsupported character '{character}' in segment '{segment}'.", nameof(token));
            }

            if (char.IsAsciiLetterUpper(character))
            {
                if (i > 0 && (char.IsAsciiLetterLower(segment[i - 1]) || char.IsAsciiDigit(segment[i - 1])))
                {
                    builder.Append('-');
                }

                builder.Append(char.ToLowerInvariant(character));
            }
            else
            {
                builder.Append(character);
            }
        }
    }
}
