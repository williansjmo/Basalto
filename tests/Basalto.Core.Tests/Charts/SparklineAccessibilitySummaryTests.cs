using System.Globalization;
using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class SparklineAccessibilitySummaryTests
{
    [Fact]
    public void Create_DescribesKindExtremaAndBuildsDataTable()
    {
        var model = new SparklineModel([1, 5, 3], "CPU");
        SparklineLayout layout = SparklineLayout.Create(
            model,
            100,
            30,
            new SparklineLayoutOptions(SparklineKind.Area));

        SparklineAccessibilitySummary summary = SparklineAccessibilitySummary.Create(layout);

        Assert.Equal("CPU", summary.Title);
        Assert.Equal("CPU data", summary.TableCaption);
        Assert.Equal(
            "CPU area chart with 3 points. First 1, last 3, minimum 1, maximum 5.",
            summary.Description);
        Assert.Equal(["Index", "Value"], summary.ColumnHeaders);
        Assert.True(summary.HasRows);
        Assert.Equal(3, summary.Rows.Count);
        Assert.Equal("0", summary.Rows[0].Header);
        Assert.Equal(["1"], summary.Rows[0].Values);
        Assert.Equal("1", summary.Rows[1].Header);
        Assert.Equal(["5"], summary.Rows[1].Values);
        Assert.Equal("2", summary.Rows[2].Header);
        Assert.Equal(["3"], summary.Rows[2].Values);
    }

    [Fact]
    public void Create_UsesKindNamesAndSingularPointWording()
    {
        var single = new SparklineModel([2.5]);
        foreach (SparklineKind kind in Enum.GetValues<SparklineKind>())
        {
            SparklineLayout layout = SparklineLayout.Create(single, 50, 30, new SparklineLayoutOptions(kind));
            SparklineAccessibilitySummary summary = SparklineAccessibilitySummary.Create(layout);

            string kindName = kind switch
            {
                SparklineKind.Line => "line",
                SparklineKind.Area => "area",
                _ => "column",
            };
            Assert.Equal("Sparkline", summary.Title);
            Assert.Equal(
                $"Sparkline {kindName} chart with 1 point. First 2.5, last 2.5, minimum 2.5, maximum 2.5.",
                summary.Description);
            Assert.Single(summary.Rows);
        }

        var pair = new SparklineModel([-1, 2]);
        foreach (SparklineKind kind in Enum.GetValues<SparklineKind>())
        {
            SparklineLayout layout = SparklineLayout.Create(pair, 100, 30, new SparklineLayoutOptions(kind));
            Assert.Contains("with 2 points.", SparklineAccessibilitySummary.Create(layout).Description, StringComparison.Ordinal);
        }
    }

    [Fact]
    public void Create_EmptyModel_ReportsNoDataWithoutRows()
    {
        SparklineLayout untitled = SparklineLayout.Create(new SparklineModel([]), 100, 30);
        SparklineAccessibilitySummary untitledSummary = SparklineAccessibilitySummary.Create(untitled);

        Assert.Equal("Sparkline", untitledSummary.Title);
        Assert.Equal("Sparkline data", untitledSummary.TableCaption);
        Assert.Equal("Sparkline has no data.", untitledSummary.Description);
        Assert.Equal(["Index", "Value"], untitledSummary.ColumnHeaders);
        Assert.Empty(untitledSummary.Rows);
        Assert.False(untitledSummary.HasRows);

        SparklineLayout titled = SparklineLayout.Create(new SparklineModel([], "Vacío"), 100, 30);
        SparklineAccessibilitySummary titledSummary = SparklineAccessibilitySummary.Create(titled);

        Assert.Equal("Vacío", titledSummary.Title);
        Assert.Equal("Vacío data", titledSummary.TableCaption);
        Assert.Equal("Vacío has no data.", titledSummary.Description);
        Assert.Empty(titledSummary.Rows);
    }

    [Fact]
    public void Create_IsCultureIndependentAndValidatesLayout()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            SparklineLayout layout = SparklineLayout.Create(new SparklineModel([1.5, 2.25, -0.5], "Series"), 100, 30);

            SparklineAccessibilitySummary summary = SparklineAccessibilitySummary.Create(layout);

            Assert.Equal(
                "Series line chart with 3 points. First 1.5, last -0.5, minimum -0.5, maximum 2.25.",
                summary.Description);
            Assert.Equal(["1.5"], summary.Rows[0].Values);
            Assert.Equal(["2.25"], summary.Rows[1].Values);
            Assert.Equal(["-0.5"], summary.Rows[2].Values);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }

        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => SparklineAccessibilitySummary.Create(null!)).ParamName);
    }
}
