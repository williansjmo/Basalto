using System.Text;

namespace Basalto.Core.Selection;

/// <summary>
/// Formats selected grid rows or cells as tab-separated values (TSV) suitable for spreadsheets and plain-text
/// editors. Fields containing tabs, line breaks or quotes are quoted with doubled quotes; null fields are empty.
/// </summary>
public static class ClipboardFormatter
{
    /// <summary>Field delimiter used between cells (<c>'\t'</c>).</summary>
    public const char Delimiter = '\t';

    /// <summary>Line separator used between rows (<c>"\r\n"</c>).</summary>
    public const string LineSeparator = "\r\n";

    /// <summary>
    /// Formats multiple rows as TSV with a trailing-free <see cref="LineSeparator"/> between rows.
    /// </summary>
    /// <param name="rows">Rows of cell values in visual order. A null cell is written as an empty field.</param>
    /// <returns>The TSV text, or an empty string when <paramref name="rows"/> contains no rows.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="rows"/> or any row is null.</exception>
    public static string Format(IEnumerable<IEnumerable<string?>> rows)
    {
        ArgumentNullException.ThrowIfNull(rows);
        var builder = new StringBuilder();
        bool firstRow = true;
        foreach (IEnumerable<string?>? row in rows)
        {
            if (row is null)
            {
                throw new ArgumentNullException(nameof(rows), "Rows cannot contain null entries.");
            }

            if (!firstRow)
            {
                builder.Append(LineSeparator);
            }

            firstRow = false;
            AppendRow(builder, row);
        }

        return builder.ToString();
    }

    /// <summary>
    /// Formats a single row of cell values as TSV without line breaks.
    /// </summary>
    /// <param name="fields">Cell values in visual order. A null cell is written as an empty field.</param>
    /// <returns>The formatted row.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="fields"/> is null.</exception>
    public static string FormatRow(IEnumerable<string?> fields)
    {
        ArgumentNullException.ThrowIfNull(fields);
        var builder = new StringBuilder();
        AppendRow(builder, fields);
        return builder.ToString();
    }

    /// <summary>
    /// Escapes a single cell value for <see cref="Delimiter"/>-separated output.
    /// </summary>
    /// <param name="value">Cell value, or <see langword="null"/> for an empty field.</param>
    /// <returns>The escaped field text.</returns>
    public static string FormatField(string? value)
    {
        if (string.IsNullOrEmpty(value))
        {
            return string.Empty;
        }

        bool needsQuotes = value.Contains(Delimiter)
            || value.Contains('\r')
            || value.Contains('\n')
            || value.Contains('"');
        if (!needsQuotes)
        {
            return value;
        }

        return string.Concat("\"", value.Replace("\"", "\"\"", StringComparison.Ordinal), "\"");
    }

    private static void AppendRow(StringBuilder builder, IEnumerable<string?> fields)
    {
        bool firstField = true;
        foreach (string? field in fields)
        {
            if (!firstField)
            {
                builder.Append(Delimiter);
            }

            firstField = false;
            builder.Append(FormatField(field));
        }
    }
}
