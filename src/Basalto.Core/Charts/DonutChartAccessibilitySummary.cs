using System.Globalization;
using System.Text;

namespace Basalto.Core.Charts;

/// <summary>
/// Plain-language accessibility description of a laid-out donut chart plus a slice/value/share data
/// table suitable for screen-reader navigation and static SSR output. The title, description and table
/// are deterministic and use invariant formatting.
/// </summary>
public sealed class DonutChartAccessibilitySummary
{
    private DonutChartAccessibilitySummary(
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

    /// <summary>Gets the accessible title (the model title or <c>Donut chart</c>).</summary>
    public string Title { get; }

    /// <summary>Gets the accessible description covering slice count, total, labels, values and shares.</summary>
    public string Description { get; }

    /// <summary>Gets the accessible data table caption.</summary>
    public string TableCaption { get; }

    /// <summary>Gets the data table column headers: <c>Slice</c>, <c>Value</c> and <c>Share</c>.</summary>
    public IReadOnlyList<string> ColumnHeaders { get; }

    /// <summary>Gets the data table rows in slice order, or an empty list for an empty model.</summary>
    public IReadOnlyList<ChartTableRow> Rows { get; }

    /// <summary>Gets a value indicating whether the table has data rows.</summary>
    public bool HasRows => Rows.Count > 0;

    /// <summary>
    /// Creates the accessibility summary of a donut chart layout.
    /// </summary>
    /// <param name="layout">Donut layout to describe.</param>
    /// <returns>The immutable summary.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static DonutChartAccessibilitySummary Create(DonutChartLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        DonutChartModel model = layout.Model;
        string title = model.Title ?? "Donut chart";
        string tableCaption = $"{title} data";
        string description = model.IsEmpty
            ? $"{title} has no data."
            : BuildDescription(layout);

        List<ChartTableRow> rows = new(layout.Slices.Count);
        foreach (DonutSliceLayout slice in layout.Slices)
        {
            string[] values =
            [
                ChartLayout.FormatNumber(slice.Value),
                DonutChartLayout.FormatPercent(slice.Fraction),
            ];
            rows.Add(new ChartTableRow(slice.Label, Array.AsReadOnly(values)));
        }

        string[] headers = ["Slice", "Value", "Share"];
        return new DonutChartAccessibilitySummary(
            title,
            description,
            tableCaption,
            Array.AsReadOnly(headers),
            rows.AsReadOnly());
    }

    private static string BuildDescription(DonutChartLayout layout)
    {
        StringBuilder builder = new();
        builder.Append("Donut chart with ")
            .Append(layout.Slices.Count.ToString(CultureInfo.InvariantCulture))
            .Append(layout.Slices.Count == 1 ? " slice and total " : " slices and total ")
            .Append(ChartLayout.FormatNumber(layout.Model.Total))
            .Append(". Slices: ");
        for (int i = 0; i < layout.Slices.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(", ");
            }

            DonutSliceLayout slice = layout.Slices[i];
            builder.Append(slice.Label)
                .Append(" (")
                .Append(ChartLayout.FormatNumber(slice.Value))
                .Append(", ")
                .Append(DonutChartLayout.FormatPercent(slice.Fraction))
                .Append(')');
        }

        builder.Append('.');
        return builder.ToString();
    }
}
