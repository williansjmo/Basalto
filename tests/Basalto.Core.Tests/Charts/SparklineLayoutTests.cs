using Basalto.Core.Charts;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Charts;

public sealed class SparklineLayoutTests
{
    [Fact]
    public void Create_Line_MapsValuesAcrossPlotAreaWithStrokeInset()
    {
        var model = new SparklineModel([10, 20, 30]);
        SparklineLayout layout = SparklineLayout.Create(model, 104, 44);

        Assert.Same(model, layout.Model);
        Assert.True(layout.Options.Kind == SparklineKind.Line);
        Assert.Equal(104, layout.Width);
        Assert.Equal(44, layout.Height);
        Assert.Equal(new SceneRect(2, 2, 100, 40), layout.PlotArea);
        Assert.Equal(10, layout.DomainMin);
        Assert.Equal(30, layout.DomainMax);
        Assert.Equal(3, layout.Points.Count);

        AssertPoint(0, 10, 2, 41, layout.Points[0]);
        AssertPoint(1, 20, 52, 22, layout.Points[1]);
        AssertPoint(2, 30, 102, 3, layout.Points[2]);
        Assert.All(layout.Points, point => Assert.Null(point.Column));
    }

    [Fact]
    public void Create_Area_UsesSameVertexGeometryAsLine()
    {
        var model = new SparklineModel([10, 20, 30]);
        SparklineLayout line = SparklineLayout.Create(model, 104, 44);
        SparklineLayout area = SparklineLayout.Create(
            model,
            104,
            44,
            new SparklineLayoutOptions(SparklineKind.Area));

        Assert.Equal(SparklineKind.Area, area.Options.Kind);
        Assert.Equal(line.DomainMin, area.DomainMin);
        Assert.Equal(line.DomainMax, area.DomainMax);
        Assert.Equal(line.PlotArea, area.PlotArea);
        Assert.Equal(line.Points.Count, area.Points.Count);
        for (int index = 0; index < line.Points.Count; index++)
        {
            Assert.Equal(line.Points[index].Index, area.Points[index].Index);
            Assert.Equal(line.Points[index].Value, area.Points[index].Value);
            Assert.Equal(line.Points[index].Position, area.Points[index].Position);
            Assert.Equal(line.Points[index].Column, area.Points[index].Column);
        }
    }

    [Fact]
    public void Create_LineSingleValue_CentersPointAndExpandsDomain()
    {
        SparklineLayout nonZero = SparklineLayout.Create(new SparklineModel([7]), 50, 30);

        Assert.Equal(6.3, nonZero.DomainMin, 9);
        Assert.Equal(7.7, nonZero.DomainMax, 9);
        SparklinePointLayout point = Assert.Single(nonZero.Points);
        Assert.Equal(0, point.Index);
        Assert.Equal(7, point.Value);
        AssertPoint(25, 15, point.Position.X, point.Position.Y);
        Assert.Null(point.Column);

        SparklineLayout zero = SparklineLayout.Create(new SparklineModel([0, 0]), 52, 32);

        Assert.Equal(-1, zero.DomainMin);
        Assert.Equal(1, zero.DomainMax);
        Assert.Equal(2, zero.Points.Count);
        AssertPoint(2, 16, zero.Points[0].Position.X, zero.Points[0].Position.Y);
        AssertPoint(50, 16, zero.Points[1].Position.X, zero.Points[1].Position.Y);
    }

    [Fact]
    public void Create_LineExtremeFlatValues_KeepsDomainFinite()
    {
        SparklineLayout maximum = SparklineLayout.Create(
            new SparklineModel([double.MaxValue]),
            50,
            30);
        Assert.Equal(double.MaxValue / 2, maximum.DomainMin);
        Assert.Equal(double.MaxValue, maximum.DomainMax);
        AssertPoint(25, 3, maximum.Points[0].Position.X, maximum.Points[0].Position.Y);

        SparklineLayout minimum = SparklineLayout.Create(
            new SparklineModel([double.MinValue]),
            50,
            30);
        Assert.Equal(double.MinValue, minimum.DomainMin);
        Assert.Equal(double.MinValue / 2, minimum.DomainMax);
        AssertPoint(25, 27, minimum.Points[0].Position.X, minimum.Points[0].Position.Y);
    }

    [Fact]
    public void Create_ColumnSingleValue_DrawsBarFromZeroBaseline()
    {
        var options = new SparklineLayoutOptions(SparklineKind.Column);
        SparklineLayout layout = SparklineLayout.Create(new SparklineModel([5]), 52, 32, options);

        Assert.Equal(0, layout.DomainMin);
        Assert.Equal(5, layout.DomainMax);
        SparklinePointLayout point = Assert.Single(layout.Points);
        SceneRect column = point.Column!.Value;
        AssertPoint(26, 2, point.Position.X, point.Position.Y);
        AssertRect(6.8, 2, 38.4, 28, column);
    }

    [Fact]
    public void Create_Column_IncludesZeroBaselineAndBuildsBarsForSignedValues()
    {
        var options = new SparklineLayoutOptions(SparklineKind.Column);
        SparklineLayout layout = SparklineLayout.Create(
            new SparklineModel([10, -5, 0, 15]),
            104,
            44,
            options);

        Assert.Equal(-5, layout.DomainMin);
        Assert.Equal(15, layout.DomainMax);
        Assert.Equal(4, layout.Points.Count);

        AssertPoint(14.5, 12, layout.Points[0].Position.X, layout.Points[0].Position.Y);
        AssertRect(4.5, 12, 20, 20, layout.Points[0].Column);

        AssertPoint(39.5, 42, layout.Points[1].Position.X, layout.Points[1].Position.Y);
        AssertRect(29.5, 32, 20, 10, layout.Points[1].Column);

        AssertPoint(64.5, 32, layout.Points[2].Position.X, layout.Points[2].Position.Y);
        AssertRect(54.5, 32, 20, 0, layout.Points[2].Column);

        AssertPoint(89.5, 2, layout.Points[3].Position.X, layout.Points[3].Position.Y);
        AssertRect(79.5, 2, 20, 30, layout.Points[3].Column);
    }

    [Fact]
    public void Create_ColumnAllZero_KeepsZeroHeightBarsAtBottom()
    {
        var options = new SparklineLayoutOptions(SparklineKind.Column);
        SparklineLayout layout = SparklineLayout.Create(new SparklineModel([0, 0]), 52, 32, options);

        Assert.Equal(0, layout.DomainMin);
        Assert.Equal(1, layout.DomainMax);
        Assert.Equal(2, layout.Points.Count);
        AssertRect(4.4, 30, 19.2, 0, layout.Points[0].Column);
        AssertRect(28.4, 30, 19.2, 0, layout.Points[1].Column);
        AssertPoint(14, 30, layout.Points[0].Position.X, layout.Points[0].Position.Y);
        AssertPoint(38, 30, layout.Points[1].Position.X, layout.Points[1].Position.Y);
    }

    [Fact]
    public void Create_ColumnWithoutGapOrMargins_UsesFullSlotsAndPlotArea()
    {
        var options = new SparklineLayoutOptions(
            SparklineKind.Column,
            barGapRatio: 0,
            margins: new ChartMargins(0, 0, 0, 0));
        SparklineLayout layout = SparklineLayout.Create(new SparklineModel([1, 2]), 20, 10, options);

        Assert.Equal(new SceneRect(0, 0, 20, 10), layout.PlotArea);
        Assert.Equal(0, layout.DomainMin);
        Assert.Equal(2, layout.DomainMax);
        AssertRect(0, 5, 10, 5, layout.Points[0].Column);
        AssertRect(10, 0, 10, 10, layout.Points[1].Column);
    }

    [Fact]
    public void Create_EmptyModel_ProducesNoPointsForEveryKind()
    {
        var model = new SparklineModel([]);
        foreach (SparklineKind kind in Enum.GetValues<SparklineKind>())
        {
            SparklineLayout layout = SparklineLayout.Create(
                model,
                100,
                30,
                new SparklineLayoutOptions(kind));

            Assert.Empty(layout.Points);
            Assert.Equal(0, layout.DomainMin);
            Assert.Equal(1, layout.DomainMax);
            Assert.Equal(new SceneRect(2, 2, 96, 26), layout.PlotArea);
        }
    }

    [Fact]
    public void Create_ColumnAllowsZeroExtraHeightWhileLineAndAreaRequireStrokeRoom()
    {
        var model = new SparklineModel([1]);

        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(
                () => SparklineLayout.Create(model, 100, 5, new SparklineLayoutOptions(SparklineKind.Line))).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(
                () => SparklineLayout.Create(model, 100, 5, new SparklineLayoutOptions(SparklineKind.Area))).ParamName);

        SparklineLayout column = SparklineLayout.Create(
            model,
            100,
            5,
            new SparklineLayoutOptions(SparklineKind.Column));
        Assert.Equal(new SceneRect(2, 2, 96, 1), column.PlotArea);
        Assert.Single(column.Points);
    }

    [Fact]
    public void Create_ValidatesArgumentsAndMarginFit()
    {
        var model = new SparklineModel([1]);

        Assert.Equal(
            "model",
            Assert.Throws<ArgumentNullException>(() => SparklineLayout.Create(null!, 100, 30)).ParamName);

        foreach (double width in new[] { 0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.Equal(
                "width",
                Assert.Throws<ArgumentOutOfRangeException>(() => SparklineLayout.Create(model, width, 30)).ParamName);
        }

        foreach (double height in new[] { 0, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity })
        {
            Assert.Equal(
                "height",
                Assert.Throws<ArgumentOutOfRangeException>(() => SparklineLayout.Create(model, 100, height)).ParamName);
        }

        Assert.Equal(
            "width",
            Assert.Throws<ArgumentException>(() => SparklineLayout.Create(model, 4, 30)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentException>(() => SparklineLayout.Create(model, 100, 4)).ParamName);
    }

    private static void AssertPoint(
        double expectedX,
        double expectedY,
        double actualX,
        double actualY)
    {
        Assert.Equal(expectedX, actualX, 9);
        Assert.Equal(expectedY, actualY, 9);
    }

    private static void AssertPoint(int expectedIndex, double expectedValue, double expectedX, double expectedY, SparklinePointLayout point)
    {
        Assert.Equal(expectedIndex, point.Index);
        Assert.Equal(expectedValue, point.Value);
        AssertPoint(expectedX, expectedY, point.Position.X, point.Position.Y);
    }

    private static void AssertRect(double x, double y, double width, double height, SceneRect? rect)
    {
        Assert.NotNull(rect);
        Assert.Equal(x, rect.Value.X, 9);
        Assert.Equal(y, rect.Value.Y, 9);
        Assert.Equal(width, rect.Value.Width, 9);
        Assert.Equal(height, rect.Value.Height, 9);
    }
}
