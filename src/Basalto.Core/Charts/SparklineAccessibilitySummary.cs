using System.Globalization;

namespace Basalto.Core.Charts;

/// <summary>
/// Plain-language accessibility description of a laid-out sparkline plus a point/value data table
/// suitable for screen-reader navigation and static SSR output. The title, description and table are
/// deterministic and use invariant formatting.
/// </summary>
public sealed class SparklineAccessibilitySummary
{
    private SparklineAccessibilitySummary(
        string title,
        string description,
        string tableCaption,
        IReadOnlyList<string> columnHeaders,
        IReadOnlyList<ChartTableRow> rows)
    {
        Title = title;
        Description = description;
        TableCaption = tableCaption;
        ColumnHeaders = columnHeaders;
        Rows = rows;
    }

    /// <summary>Gets the accessible title (the model title or <c>Sparkline</c>).</summary>
    public string Title { get; }

    /// <summary>Gets the accessible description covering sparkline kind, count, first/last values and extrema.</summary>
    public string Description { get; }

    /// <summary>Gets the accessible data table caption.</summary>
    public string TableCaption { get; }

    /// <summary>Gets the data table column headers: <c>Index</c> and <c>Value</c>.</summary>
    public IReadOnlyList<string> ColumnHeaders { get; }

    /// <summary>Gets the data table rows in value order, or an empty list for an empty model.</summary>
    public IReadOnlyList<ChartTableRow> Rows { get; }

    /// <summary>Gets a value indicating whether the table has data rows.</summary>
    public bool HasRows => Rows.Count > 0;

    /// <summary>
    /// Creates the accessibility summary of a sparkline layout.
    /// </summary>
    /// <param name="layout">Sparkline layout to describe.</param>
    /// <returns>The immutable summary.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static SparklineAccessibilitySummary Create(SparklineLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        SparklineModel model = layout.Model;
        string title = model.Title ?? "Sparkline";
        string tableCaption = $"{title} data";
        IReadOnlyList<double> values = model.Values;
        string description;
        if (model.IsEmpty)
        {
            description = $"{title} has no data.";
        }
        else
        {
            double min = double.PositiveInfinity;
            double max = double.NegativeInfinity;
            foreach (double value in values)
            {
                min = Math.Min(min, value);
                max = Math.Max(max, value);
            }

            string kindName = layout.Options.Kind switch
            {
                SparklineKind.Line => "line",
                SparklineKind.Area => "area",
                _ => "column",
            };
            description = $"{title} {kindName} chart with {model.Count.ToString(CultureInfo.InvariantCulture)} {(model.Count == 1 ? "point" : "points")}. First {ChartLayout.FormatNumber(values[0])}, last {ChartLayout.FormatNumber(values[model.Count - 1])}, minimum {ChartLayout.FormatNumber(min)}, maximum {ChartLayout.FormatNumber(max)}.";
        }

        string[] headers = ["Index", "Value"];
        List<ChartTableRow> rows = new(model.Count);
        for (int index = 0; index < model.Count; index++)
        {
            string[] cells = [ChartLayout.FormatNumber(values[index])];
            rows.Add(new ChartTableRow(index.ToString(CultureInfo.InvariantCulture), Array.AsReadOnly(cells)));
        }

        return new SparklineAccessibilitySummary(
            title,
            description,
            tableCaption,
            Array.AsReadOnly(headers),
            rows.AsReadOnly());
    }
}
