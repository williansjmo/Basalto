namespace Basalto.Core.Charts;

/// <summary>
/// One row of the accessible chart data table: the row header (category or X value) and one formatted
/// value per series in model order. Missing values are empty strings.
/// </summary>
public sealed class ChartTableRow
{
    internal ChartTableRow(string header, IReadOnlyList<string> values)
    {
        Header = header;
        Values = values;
    }

    /// <summary>Gets the row header (category label or formatted X value).</summary>
    public string Header { get; }

    /// <summary>Gets the formatted values, one per series in model order.</summary>
    public IReadOnlyList<string> Values { get; }
}
