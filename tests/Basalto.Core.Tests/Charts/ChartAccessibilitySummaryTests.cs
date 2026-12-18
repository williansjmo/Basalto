using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartAccessibilitySummaryTests
{
    [Fact]
    public void Create_ValidatesLayout()
    {
        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => ChartAccessibilitySummary.Create(null!)).ParamName);
    }

    [Fact]
    public void Create_UsesModelTitleOrKindFallbackAndTableCaption()
    {
        (ChartKind Kind, string Name, bool Categorical)[] cases =
        [
            (ChartKind.Line, "Line chart", false),
            (ChartKind.Area, "Area chart", false),
            (ChartKind.Column, "Column chart", true),
            (ChartKind.Bar, "Bar chart", true),
        ];

        foreach ((ChartKind kind, string name, bool categorical) in cases)
        {
            var model = new ChartModel(
                [new ChartSeries("S", [new ChartPoint(0, 1)])],
                kind,
                categories: categorical ? ["A"] : null);
            ChartLayout layout = ChartLayout.Create(model, 400, 300);
            ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(layout);

            Assert.Equal(name, summary.Title);
            Assert.Equal($"{name} data", summary.TableCaption);
            Assert.StartsWith($"{name} with 1 series and 1 point.", summary.Description, StringComparison.Ordinal);
            Assert.True(summary.HasRows);
        }

        var titled = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 1)])],
            ChartKind.Line,
            title: "Ventas");
        ChartAccessibilitySummary titledSummary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(titled, 400, 300));
        Assert.Equal("Ventas", titledSummary.Title);
        Assert.Equal("Ventas data", titledSummary.TableCaption);
        Assert.StartsWith("Line chart with 1 series and 1 point.", titledSummary.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_EmptyChart_HasNoRowsAndNoDataDescription()
    {
        ChartAccessibilitySummary line = ChartAccessibilitySummary.Create(
            ChartLayout.Create(new ChartModel([]), 400, 300));

        Assert.Equal("Line chart", line.Title);
        Assert.Equal("Line chart has no data.", line.Description);
        Assert.Equal("Line chart data", line.TableCaption);
        Assert.Equal(["X"], line.ColumnHeaders);
        Assert.Empty(line.Rows);
        Assert.False(line.HasRows);

        ChartAccessibilitySummary titledColumn = ChartAccessibilitySummary.Create(
            ChartLayout.Create(new ChartModel([], ChartKind.Column, title: "Vacío"), 400, 300));

        Assert.Equal("Vacío", titledColumn.Title);
        Assert.Equal("Vacío has no data.", titledColumn.Description);
        Assert.Equal("Vacío data", titledColumn.TableCaption);
        Assert.Equal(["Category"], titledColumn.ColumnHeaders);
        Assert.Empty(titledColumn.Rows);

        ChartAccessibilitySummary pointlessSeries = ChartAccessibilitySummary.Create(
            ChartLayout.Create(new ChartModel([new ChartSeries("A", [])]), 400, 300));

        Assert.Equal(["X", "A"], pointlessSeries.ColumnHeaders);
        Assert.Equal("Line chart has no data.", pointlessSeries.Description);
        Assert.Empty(pointlessSeries.Rows);
        Assert.False(pointlessSeries.HasRows);
    }

    [Fact]
    public void Create_CategoryChart_AlignsRowsByCategoryAndLeavesMissingCellsEmpty()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 1), new ChartPoint(2, 3)]),
                new ChartSeries("B", [new ChartPoint(1, 2)]),
            ],
            ChartKind.Column,
            title: "Ventas",
            categories: ["Ene", "Feb", "Mar"]);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300));

        Assert.Equal(["Category", "A", "B"], summary.ColumnHeaders);
        Assert.Equal(3, summary.Rows.Count);
        Assert.Equal("Ene", summary.Rows[0].Header);
        Assert.Equal(["1", ""], summary.Rows[0].Values);
        Assert.Equal("Feb", summary.Rows[1].Header);
        Assert.Equal(["", "2"], summary.Rows[1].Values);
        Assert.Equal("Mar", summary.Rows[2].Header);
        Assert.Equal(["3", ""], summary.Rows[2].Values);
        Assert.True(summary.HasRows);
        Assert.Equal(
            "Column chart with 2 series and 3 points. Series: A, B. Horizontal axis: category axis with 3 categories; vertical axis: linear from 0 to 3.",
            summary.Description);
    }

    [Fact]
    public void Create_ColumnChart_DerivesCategoriesFromSortedDistinctX()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S", [new ChartPoint(5, 1), new ChartPoint(1, 2)]),
            ],
            ChartKind.Column);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300));

        Assert.Equal(["Category", "S"], summary.ColumnHeaders);
        Assert.Equal(2, summary.Rows.Count);
        Assert.Equal("1", summary.Rows[0].Header);
        Assert.Equal(["2"], summary.Rows[0].Values);
        Assert.Equal("5", summary.Rows[1].Header);
        Assert.Equal(["1"], summary.Rows[1].Values);
        Assert.Contains("category axis with 2 categories", summary.Description, StringComparison.Ordinal);
    }

    [Fact]
    public void Create_ContinuousChart_AlignsRowsBySortedXAndUsesXHeader()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 1), new ChartPoint(1, 2)]),
                new ChartSeries("B", [new ChartPoint(1, 5), new ChartPoint(3, 4)]),
            ],
            ChartKind.Line);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300));

        Assert.Equal(["X", "A", "B"], summary.ColumnHeaders);
        Assert.Equal(3, summary.Rows.Count);
        Assert.Equal("0", summary.Rows[0].Header);
        Assert.Equal(["1", ""], summary.Rows[0].Values);
        Assert.Equal("1", summary.Rows[1].Header);
        Assert.Equal(["2", "5"], summary.Rows[1].Values);
        Assert.Equal("3", summary.Rows[2].Header);
        Assert.Equal(["", "4"], summary.Rows[2].Values);
        Assert.Equal(
            "Line chart with 2 series and 4 points. Series: A, B. Horizontal axis: linear from 0 to 3; vertical axis: linear from 1 to 5.",
            summary.Description);
    }

    [Fact]
    public void Create_TimeChart_UsesTimeHeaderAndUtcTimestamps()
    {
        DateTimeOffset start = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);
        double first = start.ToUnixTimeMilliseconds();
        double second = start.AddHours(3).ToUnixTimeMilliseconds();
        var model = new ChartModel(
            [
                new ChartSeries(
                    "S",
                    [new ChartPoint(second, 2), new ChartPoint(first, 1)]),
            ],
            ChartKind.Line);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300, new ChartLayoutOptions(xAxisKind: ChartAxisKind.Time)));

        Assert.Equal(["Time", "S"], summary.ColumnHeaders);
        Assert.Equal(2, summary.Rows.Count);
        Assert.Equal("2026-01-01 00:00:00", summary.Rows[0].Header);
        Assert.Equal(["1"], summary.Rows[0].Values);
        Assert.Equal("2026-01-01 03:00:00", summary.Rows[1].Header);
        Assert.Equal(["2"], summary.Rows[1].Values);
        Assert.Contains(
            "Horizontal axis: time from 2026-01-01 00:00:00 to 2026-01-01 03:00:00;",
            summary.Description,
            StringComparison.Ordinal);
    }

    [Fact]
    public void Create_BarChart_UsesCategoryRowsAndLinearValueAxisDescription()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 20)])],
            ChartKind.Bar,
            categories: ["A", "B"]);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300));

        Assert.Equal(["Category", "S"], summary.ColumnHeaders);
        Assert.Equal(2, summary.Rows.Count);
        Assert.Equal("A", summary.Rows[0].Header);
        Assert.Equal(["10"], summary.Rows[0].Values);
        Assert.Equal("B", summary.Rows[1].Header);
        Assert.Equal(["20"], summary.Rows[1].Values);
        Assert.Equal(
            "Bar chart with 1 series and 2 points. Series: S. Horizontal axis: linear from 0 to 20; vertical axis: category axis with 2 categories.",
            summary.Description);
    }

    [Fact]
    public void Create_StackedChart_ReportsStacking()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 2), new ChartPoint(1, 1)]),
                new ChartSeries("B", [new ChartPoint(0, 3), new ChartPoint(1, 4)]),
            ],
            ChartKind.Column,
            stacked: true,
            title: "Stack",
            categories: ["X1", "X2"]);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300));

        Assert.Equal(
            "Column chart (stacked) with 2 series and 4 points. Series: A, B. Horizontal axis: category axis with 2 categories; vertical axis: linear from 0 to 5.",
            summary.Description);
        Assert.Equal("Stack", summary.Title);
        Assert.Equal(["X1", "X2"], summary.Rows.Select(row => row.Header));
    }

    [Fact]
    public void Create_LogChart_ReportsLogarithmicAxisAndInvariantValues()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(1, 10), new ChartPoint(2, 1000)])],
            ChartKind.Line);
        ChartAccessibilitySummary summary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(model, 400, 300, new ChartLayoutOptions(yAxisKind: ChartAxisKind.Log)));

        Assert.Equal(
            "Line chart with 1 series and 2 points. Series: S. Horizontal axis: linear from 1 to 2; vertical axis: logarithmic from 10 to 1000.",
            summary.Description);
        Assert.Equal(["10"], summary.Rows[0].Values);
        Assert.Equal(["1000"], summary.Rows[1].Values);

        var precise = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(1.5, 0.30000000000000004)])],
            ChartKind.Line);
        ChartAccessibilitySummary preciseSummary = ChartAccessibilitySummary.Create(
            ChartLayout.Create(precise, 400, 300));
        Assert.Equal(["0.3"], preciseSummary.Rows[0].Values);
        Assert.Equal("1.5", preciseSummary.Rows[0].Header);
    }
}
