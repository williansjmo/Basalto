using System.Globalization;
using System.Text;

namespace Basalto.Core.Charts;

/// <summary>
/// Plain-language accessibility description of a laid-out chart plus a data table suitable for
/// screen-reader navigation and static SSR output. The title, description and table are deterministic
/// and use invariant formatting.
/// </summary>
public sealed class ChartAccessibilitySummary
{
    private ChartAccessibilitySummary(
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

    /// <summary>Gets the accessible chart title (the model title or a kind-based fallback).</summary>
    public string Title { get; }

    /// <summary>Gets the accessible chart description covering kind, stacking, series and axis ranges.</summary>
    public string Description { get; }

    /// <summary>Gets the accessible data table caption.</summary>
    public string TableCaption { get; }

    /// <summary>
    /// Gets the table column headers: the horizontal-key header (<c>Category</c>, <c>Time</c> or <c>X</c>)
    /// followed by the series names in model order.
    /// </summary>
    public IReadOnlyList<string> ColumnHeaders { get; }

    /// <summary>Gets the data table rows in ascending category/X order, or an empty list for an empty chart.</summary>
    public IReadOnlyList<ChartTableRow> Rows { get; }

    /// <summary>Gets a value indicating whether the table has data rows.</summary>
    public bool HasRows => Rows.Count > 0;

    /// <summary>
    /// Creates the accessibility summary of a chart layout.
    /// </summary>
    /// <param name="layout">Layout to describe.</param>
    /// <returns>The immutable summary.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="layout"/> is null.</exception>
    public static ChartAccessibilitySummary Create(ChartLayout layout)
    {
        ArgumentNullException.ThrowIfNull(layout);
        ChartModel model = layout.Model;
        string kindName = model.Kind switch
        {
            ChartKind.Line => "Line chart",
            ChartKind.Area => "Area chart",
            ChartKind.Column => "Column chart",
            _ => "Bar chart",
        };
        string title = model.Title ?? kindName;
        string tableCaption = model.Title is null ? $"{kindName} data" : $"{model.Title} data";
        bool categoryAxis = layout.XAxisKind == ChartAxisKind.Category || layout.YAxisKind == ChartAxisKind.Category;
        string keyHeader = categoryAxis
            ? "Category"
            : layout.XAxisKind == ChartAxisKind.Time ? "Time" : "X";
        List<string> headers = new(model.Series.Count + 1) { keyHeader };
        foreach (ChartSeries series in model.Series)
        {
            headers.Add(series.Name);
        }

        List<ChartTableRow> rows = new();
        if (!model.IsEmpty)
        {
            if (categoryAxis)
            {
                for (int categoryIndex = 0; categoryIndex < layout.Categories.Count; categoryIndex++)
                {
                    List<string> cells = new(model.Series.Count);
                    foreach (ChartSeriesLayout series in layout.Series)
                    {
                        cells.Add(FindCategoryCell(series, categoryIndex));
                    }

                    rows.Add(new ChartTableRow(layout.Categories[categoryIndex], cells.AsReadOnly()));
                }
            }
            else
            {
                SortedSet<double> keys = new();
                foreach (ChartSeries series in model.Series)
                {
                    foreach (ChartPoint point in series.Points)
                    {
                        keys.Add(point.X);
                    }
                }

                foreach (double key in keys)
                {
                    List<string> cells = new(model.Series.Count);
                    foreach (ChartSeriesLayout series in layout.Series)
                    {
                        cells.Add(FindXCell(series, key));
                    }

                    rows.Add(new ChartTableRow(ChartLayout.FormatTableHeader(key, layout.XAxisKind), cells.AsReadOnly()));
                }
            }
        }

        string description = model.IsEmpty
            ? $"{title} has no data."
            : BuildDescription(kindName, model, layout);
        return new ChartAccessibilitySummary(
            title,
            description,
            tableCaption,
            headers.AsReadOnly(),
            rows.AsReadOnly());
    }

    private static string BuildDescription(string kindName, ChartModel model, ChartLayout layout)
    {
        StringBuilder builder = new();
        builder.Append(kindName);
        if (model.IsStacked)
        {
            builder.Append(" (stacked)");
        }

        builder.Append(" with ")
            .Append(model.SeriesCount.ToString(CultureInfo.InvariantCulture))
            .Append(" series and ")
            .Append(model.PointCount.ToString(CultureInfo.InvariantCulture))
            .Append(model.PointCount == 1 ? " point." : " points.");
        builder.Append(" Series: ");
        for (int i = 0; i < model.Series.Count; i++)
        {
            if (i > 0)
            {
                builder.Append(", ");
            }

            builder.Append(model.Series[i].Name);
        }

        builder.Append(". Horizontal axis: ")
            .Append(DescribeAxis(layout.XScale, layout.XAxisKind, layout.Categories.Count))
            .Append("; vertical axis: ")
            .Append(DescribeAxis(layout.YScale, layout.YAxisKind, layout.Categories.Count))
            .Append('.');
        return builder.ToString();
    }

    private static string DescribeAxis(Scale scale, ChartAxisKind kind, int categoryCount)
    {
        if (kind == ChartAxisKind.Category)
        {
            return $"category axis with {categoryCount.ToString(CultureInfo.InvariantCulture)} categories";
        }

        if (kind == ChartAxisKind.Time)
        {
            return $"time from {FormatTimeValue(scale.DomainMin)} to {FormatTimeValue(scale.DomainMax)}";
        }

        string family = kind == ChartAxisKind.Log ? "logarithmic" : "linear";
        return $"{family} from {ChartLayout.FormatNumber(scale.DomainMin)} to {ChartLayout.FormatNumber(scale.DomainMax)}";
    }

    private static string FormatTimeValue(double value)
    {
        long min = DateTimeOffset.MinValue.ToUnixTimeMilliseconds();
        long max = DateTimeOffset.MaxValue.ToUnixTimeMilliseconds();
        if (value < min || value > max)
        {
            return ChartLayout.FormatNumber(value);
        }

        return DateTimeOffset.FromUnixTimeMilliseconds((long)Math.Round(value)).UtcDateTime
            .ToString("yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture);
    }

    private static string FindCategoryCell(ChartSeriesLayout series, int categoryIndex)
    {
        foreach (ChartPointLayout point in series.Points)
        {
            if (point.CategoryIndex == categoryIndex)
            {
                return ChartLayout.FormatNumber(point.DataPoint.Y);
            }
        }

        return string.Empty;
    }

    private static string FindXCell(ChartSeriesLayout series, double x)
    {
        foreach (ChartPointLayout point in series.Points)
        {
            if (point.DataPoint.X == x)
            {
                return ChartLayout.FormatNumber(point.DataPoint.Y);
            }
        }

        return string.Empty;
    }
}
