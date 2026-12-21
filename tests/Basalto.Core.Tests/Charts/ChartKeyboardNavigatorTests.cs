using Basalto.Core.Charts;

namespace Basalto.Core.Tests.Charts;

public sealed class ChartKeyboardNavigatorTests
{
    [Fact]
    public void Move_ValidatesArgumentsAndReference()
    {
        ChartLayout layout = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", [new ChartPoint(0, 1)])]),
            400,
            300);

        Assert.Equal(
            "layout",
            Assert.Throws<ArgumentNullException>(() => ChartKeyboardNavigator.Move(null!, null, ChartKey.Right)).ParamName);
        Assert.Equal(
            "key",
            Assert.Throws<ArgumentOutOfRangeException>(
                () => ChartKeyboardNavigator.Move(layout, null, (ChartKey)99)).ParamName);

        Assert.Equal(
            "seriesIndex",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartPointReference(-1, 0)).ParamName);
        Assert.Equal(
            "pointIndex",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ChartPointReference(0, -1)).ParamName);

        var reference = new ChartPointReference(2, 3);
        var (seriesIndex, pointIndex) = reference;
        Assert.Equal(2, seriesIndex);
        Assert.Equal(3, pointIndex);
        Assert.Equal(2, reference.SeriesIndex);
        Assert.Equal(3, reference.PointIndex);
        Assert.Equal(new ChartPointReference(2, 3), reference);
        Assert.Equal(new ChartPointReference(0, 0), default);
    }

    [Fact]
    public void Move_EmptyCharts_ReturnUnhandled()
    {
        ChartLayout noSeries = ChartLayout.Create(new ChartModel([]), 400, 300);
        Assert.Equal(new ChartNavigationResult(null, false), ChartKeyboardNavigator.Move(noSeries, null, ChartKey.Right));
        Assert.Equal(
            new ChartNavigationResult(null, false),
            ChartKeyboardNavigator.Move(noSeries, new ChartPointReference(0, 0), ChartKey.Left));

        ChartLayout emptySeries = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", []), new ChartSeries("B", [])]),
            400,
            300);
        Assert.Equal(new ChartNavigationResult(null, false), ChartKeyboardNavigator.Move(emptySeries, null, ChartKey.Home));
        Assert.Equal(
            new ChartNavigationResult(null, false),
            ChartKeyboardNavigator.Move(emptySeries, new ChartPointReference(1, 0), ChartKey.End));

        ChartLayout onlyEmpty = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", []), new ChartSeries("B", [new ChartPoint(0, 1)])]),
            400,
            300);
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(1, 0), true),
            ChartKeyboardNavigator.Move(onlyEmpty, null, ChartKey.Left));
    }

    [Fact]
    public void Move_ClampsHorizontalNavigationAtEdgesWithoutWrapping()
    {
        ChartLayout layout = CreateLayout();
        ChartPointReference start = new(0, 0);

        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 0), true),
            ChartKeyboardNavigator.Move(layout, start, ChartKey.Left));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 1), true),
            ChartKeyboardNavigator.Move(layout, start, ChartKey.Right));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 2), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(0, 1), ChartKey.Right));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 2), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(0, 2), ChartKey.Right));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(0, 1), ChartKey.Home));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 2), true),
            ChartKeyboardNavigator.Move(layout, start, ChartKey.End));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 0), true),
            ChartKeyboardNavigator.Move(layout, null, ChartKey.Left));
    }

    [Fact]
    public void Move_VerticalNavigationSkipsEmptySeriesAndClampsPointIndex()
    {
        ChartLayout layout = CreateLayout();

        // A (3 points) -> C (1 point), clamping the point index.
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(2, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(0, 2), ChartKey.Down));

        // C -> D (2 points).
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(3, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(2, 0), ChartKey.Down));

        // D -> stays at the bottom series.
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(3, 1), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(3, 1), ChartKey.Down));

        // D -> C, then C -> A.
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(2, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(3, 1), ChartKey.Up));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(2, 0), ChartKey.Up));

        // A -> stays at the top series.
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(0, 0), ChartKey.Up));

        // Up/Down keep the current point index when the target series is long enough.
        ChartLayout uniform = ChartLayout.Create(
            new ChartModel(
                [
                    new ChartSeries("A", [new ChartPoint(0, 1), new ChartPoint(1, 2), new ChartPoint(2, 3)]),
                    new ChartSeries("B", [new ChartPoint(0, 4), new ChartPoint(1, 5), new ChartPoint(2, 6)]),
                ],
                ChartKind.Line),
            500,
            300);
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(1, 2), true),
            ChartKeyboardNavigator.Move(uniform, new ChartPointReference(0, 2), ChartKey.Down));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(0, 2), true),
            ChartKeyboardNavigator.Move(uniform, new ChartPointReference(1, 2), ChartKey.Up));
    }

    [Fact]
    public void Move_ClampsOutOfRangeReferenceAndSkipsPointlessSeries()
    {
        ChartLayout layout = CreateLayout();

        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(3, 1), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(99, 99), ChartKey.Right));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(2, 0), true),
            ChartKeyboardNavigator.Move(layout, new ChartPointReference(1, 5), ChartKey.Left));

        ChartLayout onlyEmpty = ChartLayout.Create(
            new ChartModel([new ChartSeries("A", []), new ChartSeries("B", []), new ChartSeries("C", [new ChartPoint(0, 1), new ChartPoint(1, 2)])]),
            400,
            300);
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(2, 0), true),
            ChartKeyboardNavigator.Move(onlyEmpty, new ChartPointReference(0, 0), ChartKey.Left));
        Assert.Equal(
            new ChartNavigationResult(new ChartPointReference(2, 0), true),
            ChartKeyboardNavigator.Move(onlyEmpty, null, ChartKey.Down));
    }

    private static ChartLayout CreateLayout()
    {
        var model = new ChartModel(
            [
                new ChartSeries("A", [new ChartPoint(0, 1), new ChartPoint(1, 2), new ChartPoint(2, 3)]),
                new ChartSeries("B", []),
                new ChartSeries("C", [new ChartPoint(0, 4)]),
                new ChartSeries("D", [new ChartPoint(0, 5), new ChartPoint(1, 6)]),
            ],
            ChartKind.Line,
            categories: ["X0", "X1", "X2"]);
        return ChartLayout.Create(model, 500, 300);
    }
}
