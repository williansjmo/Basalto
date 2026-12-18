using System.Globalization;
using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class DonutChartAccessibilitySummaryTests
{
    [Fact]
    public void Create_DescribesSlicesAndBuildsDataTable()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("A", 50),
                new DonutSlice("B", 30),
                new DonutSlice("C", 20),
            ],
            "Mix");
        DonutChartLayout layout = DonutChartLayout.Create(model, 300, 300);

        DonutChartAccessibilitySummary summary = DonutChartAccessibilitySummary.Create(layout);

        Assert.Equal("Mix", summary.Title);
        Assert.Equal("Mix data", summary.TableCaption);
        Assert.Equal(
            "Donut chart with 3 slices and total 100. Slices: A (50, 50%), B (30, 30%), C (20, 20%).",
            summary.Description);
        Assert.Equal(["Slice", "Value", "Share"], summary.ColumnHeaders);
        Assert.True(summary.HasRows);
        Assert.Equal(3, summary.Rows.Count);

        Assert.Equal("A", summary.Rows[0].Header);
        Assert.Equal(["50", "50%"], summary.Rows[0].Values);
        Assert.Equal("B", summary.Rows[1].Header);
        Assert.Equal(["30", "30%"], summary.Rows[1].Values);
        Assert.Equal("C", summary.Rows[2].Header);
        Assert.Equal(["20", "20%"], summary.Rows[2].Values);
    }

    [Fact]
    public void Create_EmptyModel_ReportsNoDataWithoutRows()
    {
        DonutChartLayout untitled = DonutChartLayout.Create(new DonutChartModel([]), 300, 300);
        DonutChartAccessibilitySummary untitledSummary = DonutChartAccessibilitySummary.Create(untitled);

        Assert.Equal("Donut chart", untitledSummary.Title);
        Assert.Equal("Donut chart data", untitledSummary.TableCaption);
        Assert.Equal("Donut chart has no data.", untitledSummary.Description);
        Assert.Equal(["Slice", "Value", "Share"], untitledSummary.ColumnHeaders);
        Assert.Empty(untitledSummary.Rows);
        Assert.False(untitledSummary.HasRows);

        DonutChartLayout titled = DonutChartLayout.Create(new DonutChartModel([], "Vacío"), 300, 300);
        DonutChartAccessibilitySummary titledSummary = DonutChartAccessibilitySummary.Create(titled);

        Assert.Equal("Vacío", titledSummary.Title);
        Assert.Equal("Vacío data", titledSummary.TableCaption);
        Assert.Equal("Vacío has no data.", titledSummary.Description);
        Assert.Empty(titledSummary.Rows);
    }

    [Fact]
    public void Create_SingleSlice_UsesSingularWording()
    {
        DonutChartLayout layout = DonutChartLayout.Create(
            new DonutChartModel([new DonutSlice("Only", 25)]),
            300,
            300);

        DonutChartAccessibilitySummary summary = DonutChartAccessibilitySummary.Create(layout);

        Assert.Equal("Donut chart with 1 slice and total 25. Slices: Only (25, 100%).", summary.Description);
    }

    [Fact]
    public void Create_FormatsRepeatingSharesAndZeroValues()
    {
        DonutChartLayout thirds = DonutChartLayout.Create(
            new DonutChartModel(
                [
                    new DonutSlice("A", 1),
                    new DonutSlice("B", 1),
                    new DonutSlice("C", 1),
                ]),
            300,
            300);
        DonutChartAccessibilitySummary thirdSummary = DonutChartAccessibilitySummary.Create(thirds);

        Assert.All(thirdSummary.Rows, row => Assert.Equal("33.33%", row.Values[1]));

        DonutChartLayout zeroSlice = DonutChartLayout.Create(
            new DonutChartModel([new DonutSlice("Zero", 0), new DonutSlice("Full", 1)]),
            300,
            300);
        DonutChartAccessibilitySummary zeroSummary = DonutChartAccessibilitySummary.Create(zeroSlice);

        Assert.Equal(["0", "0%"], zeroSummary.Rows[0].Values);
        Assert.Equal(["1", "100%"], zeroSummary.Rows[1].Values);
    }

    [Fact]
    public void Create_IsCultureIndependentAndValidatesLayout()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            DonutChartLayout layout = DonutChartLayout.Create(
                new DonutChartModel([new DonutSlice("A", 1.5), new DonutSlice("B", 1.5)]),
                300,
                300);

            DonutChartAccessibilitySummary summary = DonutChartAccessibilitySummary.Create(layout);

            Assert.Equal(
                "Donut chart with 2 slices and total 3. Slices: A (1.5, 50%), B (1.5, 50%).",
                summary.Description);
            Assert.Equal(["1.5", "50%"], summary.Rows[0].Values);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => DonutChartAccessibilitySummary.Create(null!)).ParamName);
    }
}
