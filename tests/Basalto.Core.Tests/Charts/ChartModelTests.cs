using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartModelTests
{
    [Fact]
    public void ChartPoint_StoresFiniteCoordinates()
    {
        var point = new ChartPoint(-1.5, 42.25);

        Assert.Equal(-1.5, point.X);
        Assert.Equal(42.25, point.Y);
        Assert.Equal(new ChartPoint(-1.5, 42.25), point);
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartPoint(double.NaN, 0)).ParamName);
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartPoint(double.PositiveInfinity, 0)).ParamName);
        Assert.Equal(
            "y",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartPoint(0, double.NegativeInfinity)).ParamName);
    }

    [Fact]
    public void ChartSeries_CopiesPointsAndValidatesName()
    {
        List<ChartPoint> points = [new(1, 2), new(3, 4)];
        var series = new ChartSeries("Ventas", points);

        points.Add(new ChartPoint(5, 6));
        points[0] = new ChartPoint(9, 9);

        Assert.Equal("Ventas", series.Name);
        Assert.Equal([new ChartPoint(1, 2), new ChartPoint(3, 4)], series.Points);
        Assert.Throws<NotSupportedException>(
            () => ((IList<ChartPoint>)series.Points)[0] = new ChartPoint(0, 0));

        Assert.Equal(
            "name",
            Assert.Throws<ArgumentNullException>(() => new ChartSeries(null!, [])).ParamName);
        Assert.Equal(
            "name",
            Assert.Throws<ArgumentException>(() => new ChartSeries(" ", [])).ParamName);
        Assert.Equal(
            "points",
            Assert.Throws<ArgumentNullException>(() => new ChartSeries("Serie", null!)).ParamName);
        Assert.Empty(new ChartSeries("Vacía", []).Points);
    }

    [Fact]
    public void ChartModel_DefaultsAndCounts()
    {
        ChartSeries first = new("A", [new ChartPoint(0, 1), new ChartPoint(1, 2)]);
        ChartSeries second = new("B", [new ChartPoint(0, 3)]);
        var model = new ChartModel([first, second]);

        Assert.Equal(ChartKind.Line, model.Kind);
        Assert.False(model.IsStacked);
        Assert.Null(model.Title);
        Assert.Empty(model.Categories);
        Assert.Equal(2, model.SeriesCount);
        Assert.Equal(3, model.PointCount);
        Assert.False(model.IsEmpty);
        Assert.Same(first, model.Series[0]);
        Assert.Same(second, model.Series[1]);
    }

    [Fact]
    public void ChartModel_AllowsEmptySeriesAndZeroLengthSeries()
    {
        var empty = new ChartModel([]);
        var withEmptySeries = new ChartModel([new ChartSeries("A", [])]);

        Assert.True(empty.IsEmpty);
        Assert.Equal(0, empty.SeriesCount);
        Assert.Equal(0, empty.PointCount);
        Assert.True(withEmptySeries.IsEmpty);
        Assert.Equal(1, withEmptySeries.SeriesCount);
        Assert.Equal(0, withEmptySeries.PointCount);
    }

    [Fact]
    public void ChartModel_StackedKinds()
    {
        ChartSeries series = new("A", [new ChartPoint(0, 1)]);

        Assert.True(new ChartModel([series], ChartKind.Area, stacked: true).IsStacked);
        Assert.True(new ChartModel([series], ChartKind.Column, stacked: true).IsStacked);
        Assert.True(new ChartModel([series], ChartKind.Bar, stacked: true).IsStacked);
        Assert.False(new ChartModel([series], ChartKind.Column).IsStacked);

        var exception = Assert.Throws<ArgumentException>(
            () => new ChartModel([series], ChartKind.Line, stacked: true));
        Assert.Equal("stacked", exception.ParamName);
    }

    [Fact]
    public void ChartModel_TitleAndCategories_AreValidatedAndCopied()
    {
        ChartSeries series = new("A", [new ChartPoint(0, 1)]);
        List<string> categories = ["Ene", "Feb"];
        var model = new ChartModel(
            [series],
            ChartKind.Column,
            title: "Ventas",
            categories: categories);

        categories[0] = "Cambiado";
        categories.Add("Mar");

        Assert.Equal("Ventas", model.Title);
        Assert.Equal(["Ene", "Feb"], model.Categories);
        Assert.Throws<NotSupportedException>(() => ((IList<string>)model.Categories)[0] = "X");

        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(
                () => new ChartModel([series], title: " ")).ParamName);
        Assert.Equal(
            "categories",
            Assert.Throws<ArgumentException>(
                () => new ChartModel([series], categories: ["Ene", null!])).ParamName);
        Assert.Equal(
            "categories",
            Assert.Throws<ArgumentException>(
                () => new ChartModel([series], categories: [""])).ParamName);
        Assert.Null(new ChartModel([series], title: null).Title);
    }

    [Fact]
    public void ChartModel_SeriesAreValidatedAndSnapshotted()
    {
        ChartSeries first = new("A", [new ChartPoint(0, 1)]);
        ChartSeries lowerCase = new("a", [new ChartPoint(0, 2)]);
        List<ChartSeries> series = [first, lowerCase];
        var model = new ChartModel(series);

        series.Clear();

        Assert.Equal(2, model.SeriesCount);
        Assert.Throws<NotSupportedException>(() => ((IList<ChartSeries>)model.Series)[0] = first);

        Assert.Equal(
            "series",
            Assert.Throws<ArgumentNullException>(() => new ChartModel(null!)).ParamName);
        Assert.Equal(
            "series",
            Assert.Throws<ArgumentException>(() => new ChartModel([first, null!])).ParamName);
        Assert.Equal(
            "series",
            Assert.Throws<ArgumentException>(
                () => new ChartModel([first, new ChartSeries("A", [])])).ParamName);
        Assert.Equal(
            "kind",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => new ChartModel([first], (ChartKind)99)).ParamName);
    }
}
