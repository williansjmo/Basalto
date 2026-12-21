using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class DonutChartHitTesterTests
{
    [Fact]
    public void HitTest_ReturnsSliceUnderPointAndRejectsHoleAndOutside()
    {
        DonutChartLayout layout = CreateQuadrantLayout();

        DonutChartHitResult? topRight = DonutChartHitTester.HitTest(layout, PointAt(layout, 80, -45));
        Assert.NotNull(topRight);
        Assert.Equal(0, topRight.SliceIndex);
        Assert.Equal("A", topRight.Label);
        Assert.Equal(50, topRight.Value);
        Assert.Equal(0.5, topRight.Fraction);
        Assert.Equal("chart.series.1", topRight.ColorToken);
        Assert.Same(layout.Slices[0], topRight.Slice);

        Assert.Equal("B", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 135))!.Label);
        Assert.Equal("C", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 225))!.Label);

        Assert.Null(DonutChartHitTester.HitTest(layout, layout.Center));
        Assert.Null(DonutChartHitTester.HitTest(layout, PointAt(layout, 10, 0)));
        Assert.Null(DonutChartHitTester.HitTest(layout, PointAt(layout, 150, 0)));
    }

    [Fact]
    public void HitTest_BoundaryBetweenSlicesResolvesToLaterSlice()
    {
        DonutChartLayout layout = CreateQuadrantLayout();

        // Angle 90 sits on the shared boundary between slice A and slice B.
        DonutChartHitResult? boundary = DonutChartHitTester.HitTest(layout, layout.Center.X, layout.Center.Y + 80);

        Assert.NotNull(boundary);
        Assert.Equal("B", boundary.Label);
        Assert.Equal(1, boundary.SliceIndex);

        // Radius outer boundary is inclusive; angle -90 starts slice A.
        DonutChartHitResult? outer = DonutChartHitTester.HitTest(
            layout,
            layout.Center.X,
            layout.Center.Y - layout.OuterRadius);
        Assert.NotNull(outer);
        Assert.Equal("A", outer.Label);

        // Inner radius boundary is inclusive too.
        DonutChartHitResult? inner = DonutChartHitTester.HitTest(
            layout,
            layout.Center.X + layout.InnerRadius,
            layout.Center.Y);
        Assert.NotNull(inner);
        Assert.Equal("A", inner.Label);
    }

    [Fact]
    public void HitTest_GapBetweenSlicesReturnsNull()
    {
        var model = new DonutChartModel([new DonutSlice("A", 50), new DonutSlice("B", 50)]);
        var options = new DonutChartLayoutOptions(
            gapDegrees: 30,
            showLegend: false,
            margins: new ChartMargins(10, 10, 10, 10));
        DonutChartLayout layout = DonutChartLayout.Create(model, 220, 220, options);

        // A spans -75..75 and B spans 105..255; angle 90 is centered in the bottom gap.
        Assert.Null(DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 90)));
        Assert.Equal("A", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 0))!.Label);
        Assert.Equal("B", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 180))!.Label);
    }

    [Fact]
    public void HitTest_FullCircleSliceAndZeroValueSlices()
    {
        var model = new DonutChartModel([new DonutSlice("Zero", 0), new DonutSlice("All", 10)]);
        var options = new DonutChartLayoutOptions(
            showLegend: false,
            margins: new ChartMargins(10, 10, 10, 10));
        DonutChartLayout layout = DonutChartLayout.Create(model, 220, 220, options);

        foreach (double angle in new[] { -90.0, 0.0, 90.0, 179.9, 270.0 })
        {
            DonutChartHitResult? hit = DonutChartHitTester.HitTest(layout, PointAt(layout, 80, angle));
            Assert.NotNull(hit);
            Assert.Equal(1, hit.SliceIndex);
            Assert.Equal("All", hit.Label);
            Assert.Equal("chart.series.2", hit.ColorToken);
        }
    }

    [Fact]
    public void HitTest_UsesCustomStartAngle()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("Q1", 25),
                new DonutSlice("Q2", 25),
                new DonutSlice("Q3", 25),
                new DonutSlice("Q4", 25),
            ]);
        var options = new DonutChartLayoutOptions(
            startAngleDegrees: 0,
            showLegend: false,
            margins: new ChartMargins(10, 10, 10, 10));
        DonutChartLayout layout = DonutChartLayout.Create(model, 220, 220, options);

        Assert.Equal("Q1", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 45))!.Label);
        Assert.Equal("Q2", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 135))!.Label);
        Assert.Equal("Q3", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 225))!.Label);
        Assert.Equal("Q4", DonutChartHitTester.HitTest(layout, PointAt(layout, 80, 315))!.Label);
    }

    [Fact]
    public void HitTest_EmptyLayoutReturnsNull()
    {
        DonutChartLayout layout = DonutChartLayout.Create(new DonutChartModel([]), 220, 220);

        Assert.Null(DonutChartHitTester.HitTest(layout, layout.Center));
        Assert.Null(DonutChartHitTester.HitTest(layout, layout.Center.X, layout.Center.Y));
    }

    [Fact]
    public void HitTest_ValidatesArguments()
    {
        DonutChartLayout layout = CreateQuadrantLayout();

        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => DonutChartHitTester.HitTest(null!, new ScenePoint(0, 0))).ParamName);
        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => DonutChartHitTester.HitTest(null!, 0, 0)).ParamName);
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => DonutChartHitTester.HitTest(layout, double.NaN, 0)).ParamName);
        Assert.Equal(
            "y",
            Assert.Throws<ArgumentOutOfRangeException>(() => DonutChartHitTester.HitTest(layout, 0, double.PositiveInfinity)).ParamName);
    }

    private static DonutChartLayout CreateQuadrantLayout()
    {
        var model = new DonutChartModel(
            [
                new DonutSlice("A", 50),
                new DonutSlice("B", 25),
                new DonutSlice("C", 25),
            ]);
        var options = new DonutChartLayoutOptions(
            showLegend: false,
            margins: new ChartMargins(10, 10, 10, 10));
        return DonutChartLayout.Create(model, 220, 220, options);
    }

    private static ScenePoint PointAt(DonutChartLayout layout, double radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180.0;
        return new ScenePoint(
            layout.Center.X + (radius * Math.Cos(radians)),
            layout.Center.Y + (radius * Math.Sin(radians)));
    }
}
