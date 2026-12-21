using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartHitTesterTests
{
    [Fact]
    public void HitTest_ValidatesArguments()
    {
        ChartLayout layout = ChartLayout.Create(
            new ChartModel([new ChartSeries("S", [new ChartPoint(0, 1)])]),
            400,
            300);

        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => ChartHitTester.HitTest(null!, default)).ParamName);
        Assert.Equal(
            "tolerance",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartHitTester.HitTest(layout, default, -1)).ParamName);
        Assert.Equal(
            "tolerance",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartHitTester.HitTest(layout, default, double.NaN)).ParamName);
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartHitTester.HitTest(layout, double.NaN, 0)).ParamName);
        Assert.Equal(
            "y",
            Assert.Throws<ArgumentOutOfRangeException>(() => ChartHitTester.HitTest(layout, 0, double.PositiveInfinity)).ParamName);
    }

    [Fact]
    public void HitTest_EmptyAndPointlessSeries_ReturnNull()
    {
        ChartLayout empty = ChartLayout.Create(new ChartModel([]), 400, 300);
        Assert.Null(ChartHitTester.HitTest(empty, new(100, 100)));

        ChartLayout pointless = ChartLayout.Create(
            new ChartModel([new ChartSeries("S", [])]),
            400,
            300);
        Assert.Null(ChartHitTester.HitTest(pointless, new(100, 100)));
    }

    [Fact]
    public void HitTest_Line_ReturnsNearestPointWithinTolerance()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 20), new ChartPoint(2, 15)])],
            ChartKind.Line,
            categories: ["A", "B", "C"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        ChartPointLayout middle = layout.Series[0].Points[1];
        ScenePoint origin = middle.Position;

        ChartHitResult? exact = ChartHitTester.HitTest(layout, origin);
        Assert.NotNull(exact);
        Assert.Equal(0, exact.SeriesIndex);
        Assert.Equal(1, exact.PointIndex);
        Assert.Equal(1, exact.CategoryIndex);
        Assert.Equal(middle.DataPoint, exact.DataPoint);
        Assert.Equal(origin, exact.Position);
        Assert.Equal(0, exact.Distance);
        Assert.Null(exact.Bar);

        ChartHitResult? near = ChartHitTester.HitTest(layout, origin.X + 3, origin.Y + 4);
        Assert.NotNull(near);
        Assert.Equal(1, near.PointIndex);
        Assert.Equal(5, near.Distance, 9);

        Assert.Null(ChartHitTester.HitTest(layout, origin.X, origin.Y - 30));
        ChartHitResult? far = ChartHitTester.HitTest(layout, origin.X, origin.Y - 30, tolerance: 31);
        Assert.NotNull(far);
        Assert.Equal(1, far.PointIndex);
        Assert.Equal(30, far.Distance, 9);
    }

    [Fact]
    public void HitTest_Line_TiesPreferLowestSeriesThenLowestPoint()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S1", [new ChartPoint(0, 5), new ChartPoint(1, 5)]),
                new ChartSeries("S2", [new ChartPoint(0, 5), new ChartPoint(1, 5)]),
            ],
            ChartKind.Line,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        ChartPointLayout firstPoint = layout.Series[0].Points[0];
        ChartPointLayout secondPoint = layout.Series[0].Points[1];

        ChartHitResult? atFirst = ChartHitTester.HitTest(layout, firstPoint.Position);
        Assert.NotNull(atFirst);
        Assert.Equal(0, atFirst.SeriesIndex);
        Assert.Equal(0, atFirst.PointIndex);

        ScenePoint midpoint = new(
            (firstPoint.Position.X + secondPoint.Position.X) / 2.0,
            firstPoint.Position.Y);
        Assert.Equal(
            Distance(firstPoint.Position, midpoint),
            Distance(secondPoint.Position, midpoint),
            9);
        ChartHitResult? atMidpoint = ChartHitTester.HitTest(layout, midpoint, tolerance: 200);
        Assert.NotNull(atMidpoint);
        Assert.Equal(0, atMidpoint.SeriesIndex);
        Assert.Equal(0, atMidpoint.PointIndex);
    }

    [Fact]
    public void HitTest_Area_MatchesOuterPointsOnly()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 10)])],
            ChartKind.Area,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        ChartPointLayout first = layout.Series[0].Points[0];

        ChartHitResult? onOuter = ChartHitTester.HitTest(layout, first.Position);
        Assert.NotNull(onOuter);
        Assert.Equal(0, onOuter.PointIndex);

        ScenePoint insideArea = new(first.Position.X, first.BasePosition.Y - 20);
        Assert.Null(ChartHitTester.HitTest(layout, insideArea));

        ChartHitResult? nearBase = ChartHitTester.HitTest(
            layout,
            new ScenePoint(first.Position.X, first.BasePosition.Y),
            tolerance: 300);
        Assert.NotNull(nearBase);
        Assert.Equal(0, nearBase.PointIndex);
        Assert.True(nearBase.Distance > 20);
    }

    [Fact]
    public void HitTest_Column_UsesBarRectangles()
    {
        var model = new ChartModel(
            [
                new ChartSeries("S1", [new ChartPoint(0, 10), new ChartPoint(1, 20)]),
                new ChartSeries("S2", [new ChartPoint(0, 5), new ChartPoint(1, 15)]),
            ],
            ChartKind.Column,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        SceneRect bar = layout.Series[1].Points[0].Bar!.Value;

        ChartHitResult? inside = ChartHitTester.HitTest(layout, bar.CenterX, bar.CenterY);
        Assert.NotNull(inside);
        Assert.Equal(1, inside.SeriesIndex);
        Assert.Equal(0, inside.PointIndex);
        Assert.Equal(0, inside.Distance);
        Assert.Equal(bar, inside.Bar);

        ChartHitResult? edge = ChartHitTester.HitTest(layout, bar.Right + 4, bar.CenterY);
        Assert.NotNull(edge);
        Assert.Equal(1, edge.SeriesIndex);
        Assert.Equal(0, edge.PointIndex);
        Assert.Equal(4, edge.Distance, 9);

        SceneRect firstBar = layout.Series[0].Points[0].Bar!.Value;
        Assert.Null(ChartHitTester.HitTest(layout, firstBar.Left - 30, firstBar.CenterY));
        ChartHitResult? far = ChartHitTester.HitTest(layout, firstBar.Left - 30, firstBar.CenterY, tolerance: 31);
        Assert.NotNull(far);
        Assert.Equal(0, far.SeriesIndex);
        Assert.Equal(0, far.PointIndex);
        Assert.Equal(30, far.Distance, 9);
    }

    [Fact]
    public void HitTest_Bar_HitsHorizontalBarRectangles()
    {
        var model = new ChartModel(
            [new ChartSeries("S", [new ChartPoint(0, 10), new ChartPoint(1, 20)])],
            ChartKind.Bar,
            categories: ["A", "B"]);
        ChartLayout layout = ChartLayout.Create(model, 400, 300);
        SceneRect bar = layout.Series[0].Points[1].Bar!.Value;

        ChartHitResult? hit = ChartHitTester.HitTest(layout, bar.CenterX, bar.CenterY);
        Assert.NotNull(hit);
        Assert.Equal(0, hit.SeriesIndex);
        Assert.Equal(1, hit.PointIndex);
        Assert.Equal(1, hit.CategoryIndex);
        Assert.Equal(bar, hit.Bar);

        ChartHitResult? corner = ChartHitTester.HitTest(layout, bar.Left - 3, bar.Bottom + 4);
        Assert.NotNull(corner);
        Assert.Equal(1, corner.PointIndex);
        Assert.Equal(5, corner.Distance, 9);
    }

    private static double Distance(ScenePoint a, ScenePoint b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return Math.Sqrt((dx * dx) + (dy * dy));
    }
}
