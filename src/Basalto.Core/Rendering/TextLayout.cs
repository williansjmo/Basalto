namespace Basalto.Core.Rendering;

/// <summary>
/// Deterministic single-line truncation and word wrapping on top of an <see cref="ITextMeasurer"/>.
/// All results depend only on the measured widths reported by the platform measurer.
/// </summary>
public static class TextLayout
{
    /// <summary>The ellipsis appended to truncated text by default.</summary>
    public const string DefaultEllipsis = "\u2026";

    /// <summary>
    /// Measures the width of <paramref name="text"/> with a single platform call.
    /// </summary>
    /// <param name="text">Text to measure. Cannot be null.</param>
    /// <param name="measurer">Platform text measurer.</param>
    /// <param name="fontSize">Font size in DIP. Must be finite and positive.</param>
    /// <param name="weight">Font weight. Defaults to <see cref="SceneFontWeight.Regular"/>.</param>
    /// <returns>The measured width in DIP.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> or <paramref name="measurer"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="fontSize"/> is not finite/positive or <paramref name="weight"/> is undefined.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the measurer returns a negative or non-finite width.</exception>
    public static double MeasureWidth(
        string text,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight = SceneFontWeight.Regular)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(measurer);
        ValidateFontSize(fontSize);
        ValidateWeight(weight);
        return MeasureChecked(text, measurer, fontSize, weight);
    }

    /// <summary>
    /// Returns <paramref name="text"/> unchanged when it fits in <paramref name="maxWidth"/>; otherwise
    /// returns the longest prefix that fits together with <paramref name="ellipsis"/>, trimming trailing
    /// whitespace from that prefix. When not even the ellipsis fits, returns an empty string.
    /// </summary>
    /// <param name="text">Text to fit. Cannot be null.</param>
    /// <param name="maxWidth">Available width in DIP. Must be finite and positive.</param>
    /// <param name="measurer">Platform text measurer.</param>
    /// <param name="fontSize">Font size in DIP. Must be finite and positive.</param>
    /// <param name="weight">Font weight. Defaults to <see cref="SceneFontWeight.Regular"/>.</param>
    /// <param name="ellipsis">Marker appended when truncated. Defaults to <see cref="DefaultEllipsis"/>; empty string truncates without a marker.</param>
    /// <returns>The original text, a truncated prefix plus ellipsis, or an empty string.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/>, <paramref name="measurer"/> or <paramref name="ellipsis"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="ellipsis"/> contains a line break.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxWidth"/> or <paramref name="fontSize"/> is not finite/positive or <paramref name="weight"/> is undefined.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the measurer returns a negative or non-finite width.</exception>
    public static string Truncate(
        string text,
        double maxWidth,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight = SceneFontWeight.Regular,
        string ellipsis = DefaultEllipsis)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(ellipsis);
        ArgumentNullException.ThrowIfNull(measurer);
        ValidateMaxWidth(maxWidth);
        ValidateFontSize(fontSize);
        ValidateWeight(weight);
        if (ellipsis.IndexOfAny(['\r', '\n']) >= 0)
        {
            throw new ArgumentException("Ellipsis cannot contain line breaks.", nameof(ellipsis));
        }

        if (text.Length == 0)
        {
            return string.Empty;
        }

        double fullWidth = MeasureChecked(text, measurer, fontSize, weight);
        if (fullWidth <= maxWidth)
        {
            return text;
        }

        double ellipsisWidth = ellipsis.Length == 0
            ? 0
            : MeasureChecked(ellipsis, measurer, fontSize, weight);
        if (ellipsisWidth > maxWidth)
        {
            return string.Empty;
        }

        int low = 0;
        int high = text.Length - 1;
        while (low < high)
        {
            int mid = low + ((high - low + 1) / 2);
            double width = MeasureChecked(text[..mid], measurer, fontSize, weight) + ellipsisWidth;
            if (width <= maxWidth)
            {
                low = mid;
            }
            else
            {
                high = mid - 1;
            }
        }

        if (low > 0 && low < text.Length && char.IsHighSurrogate(text[low - 1]) && char.IsLowSurrogate(text[low]))
        {
            low--;
        }

        if (low == 0)
        {
            return ellipsis;
        }

        string prefix = text[..low].TrimEnd();
        return prefix.Length == 0 ? ellipsis : prefix + ellipsis;
    }

    /// <summary>
    /// Splits <paramref name="text"/> into lines no wider than <paramref name="maxWidth"/> on word
    /// boundaries, falling back to character breaks for words that do not fit on a single line.
    /// Explicit line breaks (<c>\r\n</c>, <c>\r</c>, <c>\n</c>) are preserved and whitespace runs
    /// collapse to single spaces. Empty text yields an empty list.
    /// </summary>
    /// <param name="text">Text to wrap. Cannot be null.</param>
    /// <param name="maxWidth">Maximum line width in DIP. Must be finite and positive.</param>
    /// <param name="measurer">Platform text measurer.</param>
    /// <param name="fontSize">Font size in DIP. Must be finite and positive.</param>
    /// <param name="weight">Font weight. Defaults to <see cref="SceneFontWeight.Regular"/>.</param>
    /// <returns>An immutable list of lines in reading order.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="text"/> or <paramref name="measurer"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxWidth"/> or <paramref name="fontSize"/> is not finite/positive or <paramref name="weight"/> is undefined.</exception>
    /// <exception cref="InvalidOperationException">Thrown when the measurer returns a negative or non-finite width.</exception>
    public static IReadOnlyList<string> Wrap(
        string text,
        double maxWidth,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight = SceneFontWeight.Regular)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentNullException.ThrowIfNull(measurer);
        ValidateMaxWidth(maxWidth);
        ValidateFontSize(fontSize);
        ValidateWeight(weight);
        if (text.Length == 0)
        {
            return Array.Empty<string>();
        }

        List<string> lines = new();
        string normalized = text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
        string[] paragraphs = normalized.Split('\n');
        foreach (string paragraph in paragraphs)
        {
            WrapParagraph(paragraph, maxWidth, measurer, fontSize, weight, lines);
        }

        return lines.AsReadOnly();
    }

    private static void WrapParagraph(
        string paragraph,
        double maxWidth,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight,
        List<string> lines)
    {
        string trimmed = paragraph.Trim();
        if (trimmed.Length == 0)
        {
            lines.Add(string.Empty);
            return;
        }

        string[] words = trimmed.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        string? current = null;
        foreach (string word in words)
        {
            if (current is not null)
            {
                string candidate = current + " " + word;
                if (MeasureChecked(candidate, measurer, fontSize, weight) <= maxWidth)
                {
                    current = candidate;
                    continue;
                }

                lines.Add(current);
                current = null;
            }

            if (MeasureChecked(word, measurer, fontSize, weight) <= maxWidth)
            {
                current = word;
                continue;
            }

            current = BreakWord(word, maxWidth, measurer, fontSize, weight, lines);
        }

        if (current is not null)
        {
            lines.Add(current);
        }
    }

    private static string? BreakWord(
        string word,
        double maxWidth,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight,
        List<string> lines)
    {
        string remainder = word;
        string? current = null;
        while (remainder.Length > 0)
        {
            int low = 0;
            int high = remainder.Length;
            while (low < high)
            {
                int mid = low + ((high - low + 1) / 2);
                if (MeasureChecked(remainder[..mid], measurer, fontSize, weight) <= maxWidth)
                {
                    low = mid;
                }
                else
                {
                    high = mid - 1;
                }
            }

            int fit = low;
            if (fit == 0)
            {
                fit = 1;
            }

            if (fit < remainder.Length && char.IsHighSurrogate(remainder[fit - 1]) && char.IsLowSurrogate(remainder[fit]))
            {
                fit = fit == 1 ? 2 : fit - 1;
            }

            fit = Math.Min(fit, remainder.Length);
            string chunk = remainder[..fit];
            remainder = remainder[fit..];
            if (remainder.Length == 0)
            {
                current = chunk;
            }
            else
            {
                lines.Add(chunk);
            }
        }

        return current;
    }

    private static double MeasureChecked(
        string text,
        ITextMeasurer measurer,
        double fontSize,
        SceneFontWeight weight)
    {
        if (text.Length == 0)
        {
            return 0;
        }

        double width = measurer.MeasureWidth(text, fontSize, weight);
        if (!double.IsFinite(width) || width < 0)
        {
            throw new InvalidOperationException("Text measurer returned a negative or non-finite width.");
        }

        return width;
    }

    private static void ValidateMaxWidth(double maxWidth)
    {
        if (!double.IsFinite(maxWidth) || maxWidth <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(maxWidth), maxWidth, "Max width must be finite and greater than zero.");
        }
    }

    private static void ValidateFontSize(double fontSize)
    {
        if (!double.IsFinite(fontSize) || fontSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(fontSize), fontSize, "Font size must be finite and greater than zero.");
        }
    }

    private static void ValidateWeight(SceneFontWeight weight)
    {
        if (!Enum.IsDefined(weight))
        {
            throw new ArgumentOutOfRangeException(nameof(weight), weight, "Unknown font weight.");
        }
    }
}
