using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class ScenePrimitiveTests
{
    [Fact]
    public void ScenePoint_ValidatesFiniteCoordinates()
    {
        var point = new ScenePoint(1.5, -2.5);

        Assert.Equal(1.5, point.X);
        Assert.Equal(-2.5, point.Y);
        Assert.Equal(new ScenePoint(1.5, -2.5), point);
        Assert.Equal(new ScenePoint(0, 0), default(ScenePoint));
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ScenePoint(double.NaN, 0)).ParamName);
        Assert.Equal(
            "y",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ScenePoint(0, double.PositiveInfinity)).ParamName);
    }

    [Fact]
    public void SceneSize_ValidatesNonNegativeDimensions()
    {
        var size = new SceneSize(320, 240);

        Assert.Equal(320, size.Width);
        Assert.Equal(240, size.Height);
        var (width, height) = size;
        Assert.Equal(320, width);
        Assert.Equal(240, height);
        Assert.Equal(new SceneSize(0, 0), default(SceneSize));
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneSize(-1, 10)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneSize(double.NaN, 10)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneSize(10, double.PositiveInfinity)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneSize(10, -0.5)).ParamName);
    }

    [Fact]
    public void SceneRect_ComputesEdgesContainsAndDistance()
    {
        var rect = new SceneRect(10, 20, 100, 50);

        Assert.Equal(10, rect.Left);
        Assert.Equal(20, rect.Top);
        Assert.Equal(110, rect.Right);
        Assert.Equal(70, rect.Bottom);
        Assert.Equal(60, rect.CenterX);
        Assert.Equal(45, rect.CenterY);
        Assert.False(rect.IsEmpty);
        Assert.True(rect.Contains(new ScenePoint(10, 20)));
        Assert.True(rect.Contains(new ScenePoint(110, 70)));
        Assert.True(rect.Contains(new ScenePoint(50, 40)));
        Assert.False(rect.Contains(new ScenePoint(9.9, 40)));
        Assert.False(rect.Contains(new ScenePoint(50, 70.1)));

        Assert.Equal(0, rect.DistanceTo(new ScenePoint(50, 40)));
        Assert.Equal(0, rect.DistanceTo(new ScenePoint(10, 70)));
        Assert.Equal(3, rect.DistanceTo(new ScenePoint(7, 45)));
        Assert.Equal(4, rect.DistanceTo(new ScenePoint(60, 74)));
        Assert.Equal(4, rect.DistanceTo(new ScenePoint(114, 23)));

        Assert.True(new SceneRect(0, 0, 0, 10).IsEmpty);
        Assert.True(new SceneRect(0, 0, 10, 0).IsEmpty);
    }

    [Fact]
    public void SceneRect_ValidatesCoordinatesAndDimensions()
    {
        Assert.Equal(
            "x",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRect(double.NaN, 0, 1, 1)).ParamName);
        Assert.Equal(
            "y",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRect(0, double.NegativeInfinity, 1, 1)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRect(0, 0, -1, 1)).ParamName);
        Assert.Equal(
            "height",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRect(0, 0, 1, double.NaN)).ParamName);
    }

    [Fact]
    public void SceneStroke_ValidatesAndSnapshotsDashes()
    {
        double[] dashes = [2, 3];
        var stroke = new SceneStroke("color.border.subtle", 1.5, 0.5, dashes);

        dashes[0] = 99;

        Assert.Equal("color.border.subtle", stroke.ColorToken);
        Assert.Equal(1.5, stroke.Width);
        Assert.Equal(0.5, stroke.Opacity);
        Assert.True(stroke.IsDashed);
        Assert.Equal([2.0, 3.0], stroke.DashPattern);
        Assert.False(new SceneStroke("color.border.subtle", 1).IsDashed);
        Assert.Empty(new SceneStroke("color.border.subtle", 1).DashPattern);

        Assert.Equal(
            "colorToken",
            Assert.Throws<ArgumentNullException>(() => new SceneStroke(null!, 1)).ParamName);
        Assert.Equal(
            "colorToken",
            Assert.Throws<ArgumentException>(() => new SceneStroke(" ", 1)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneStroke("t", 0)).ParamName);
        Assert.Equal(
            "width",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneStroke("t", double.NaN)).ParamName);
        Assert.Equal(
            "opacity",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneStroke("t", 1, 1.1)).ParamName);
        Assert.Equal(
            "dashPattern",
            Assert.Throws<ArgumentException>(() => new SceneStroke("t", 1, 1, [1, 0])).ParamName);
    }

    [Fact]
    public void SceneRectangle_ValidatesAndExposesProperties()
    {
        var bounds = new SceneRect(1, 2, 3, 4);
        var stroke = new SceneStroke("color.border.strong", 1);
        var node = new SceneRectangle(bounds, "color.data.series.1", 0.5, 2, stroke, "Bar");

        Assert.Equal(bounds, node.Bounds);
        Assert.Equal("color.data.series.1", node.FillToken);
        Assert.Equal(0.5, node.FillOpacity);
        Assert.Equal(2, node.CornerRadius);
        Assert.Same(stroke, node.Stroke);
        Assert.Equal("Bar", node.Title);
        Assert.Null(new SceneRectangle(bounds).Title);

        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(() => new SceneRectangle(bounds, title: " ")).ParamName);
        Assert.Equal(
            "fillToken",
            Assert.Throws<ArgumentException>(() => new SceneRectangle(bounds, " ")).ParamName);
        Assert.Equal(
            "fillOpacity",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRectangle(bounds, fillOpacity: -0.1)).ParamName);
        Assert.Equal(
            "cornerRadius",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneRectangle(bounds, cornerRadius: double.NaN)).ParamName);
    }

    [Fact]
    public void SceneLine_ValidatesStrokeAndStoresPoints()
    {
        var stroke = new SceneStroke("color.border.subtle", 1);
        var line = new SceneLine(new ScenePoint(0, 1), new ScenePoint(2, 3), stroke, "tick");

        Assert.Equal(new ScenePoint(0, 1), line.Start);
        Assert.Equal(new ScenePoint(2, 3), line.End);
        Assert.Same(stroke, line.Stroke);
        Assert.Equal("tick", line.Title);
        Assert.Equal(
            "stroke",
            Assert.Throws<ArgumentNullException>(() => new SceneLine(default, default, null!)).ParamName);
    }

    [Fact]
    public void ScenePolyline_ValidatesAndSnapshotsPoints()
    {
        List<ScenePoint> points = [new(0, 0), new(1, 2)];
        var stroke = new SceneStroke("chart.series.1", 2);
        var polyline = new ScenePolyline(points, stroke, "chart.series.1", 0.2, isClosed: true, title: "Area");

        points.Add(new ScenePoint(9, 9));

        Assert.Equal([new ScenePoint(0, 0), new ScenePoint(1, 2)], polyline.Points);
        Assert.Same(stroke, polyline.Stroke);
        Assert.Equal("chart.series.1", polyline.FillToken);
        Assert.Equal(0.2, polyline.FillOpacity);
        Assert.True(polyline.IsClosed);
        Assert.Equal("Area", polyline.Title);
        Assert.Throws<NotSupportedException>(
            () => ((IList<ScenePoint>)polyline.Points)[0] = new ScenePoint(7, 7));

        Assert.Equal(
            "points",
            Assert.Throws<ArgumentNullException>(() => new ScenePolyline(null!)).ParamName);
        Assert.Equal(
            "points",
            Assert.Throws<ArgumentException>(() => new ScenePolyline([new ScenePoint(0, 0)])).ParamName);
        Assert.Equal(
            "fillToken",
            Assert.Throws<ArgumentException>(() => new ScenePolyline(points, fillToken: " ")).ParamName);
        Assert.Equal(
            "fillOpacity",
            Assert.Throws<ArgumentOutOfRangeException>(() => new ScenePolyline(points, fillOpacity: 2)).ParamName);
    }

    [Fact]
    public void SceneCircle_ValidatesRadiusAndFill()
    {
        var circle = new SceneCircle(new ScenePoint(4, 5), 3, "chart.series.2", 0.5, title: "Point");

        Assert.Equal(new ScenePoint(4, 5), circle.Center);
        Assert.Equal(3, circle.Radius);
        Assert.Equal("chart.series.2", circle.FillToken);
        Assert.Equal(0.5, circle.FillOpacity);
        Assert.Equal("Point", circle.Title);
        Assert.Null(circle.Stroke);

        Assert.Equal(
            "radius",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneCircle(default, 0)).ParamName);
        Assert.Equal(
            "radius",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneCircle(default, double.NaN)).ParamName);
        Assert.Equal(
            "fillOpacity",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneCircle(default, 1, fillOpacity: -1)).ParamName);
        Assert.Equal(
            "fillToken",
            Assert.Throws<ArgumentException>(() => new SceneCircle(default, 1, " ")).ParamName);
    }

    [Fact]
    public void SceneText_ValidatesAndExposesFormatting()
    {
        var text = new SceneText(
            "Value",
            new ScenePoint(5, 6),
            12,
            "color.onSurface.secondary",
            SceneTextAnchor.End,
            SceneTextBaseline.Middle,
            SceneFontWeight.Bold,
            "Title");

        Assert.Equal("Value", text.Text);
        Assert.Equal(new ScenePoint(5, 6), text.Position);
        Assert.Equal(12, text.FontSize);
        Assert.Equal("color.onSurface.secondary", text.ColorToken);
        Assert.Equal(SceneTextAnchor.End, text.Anchor);
        Assert.Equal(SceneTextBaseline.Middle, text.Baseline);
        Assert.Equal(SceneFontWeight.Bold, text.Weight);
        Assert.Equal("Title", text.Title);

        Assert.Equal(
            "text",
            Assert.Throws<ArgumentNullException>(() => new SceneText(null!, default, 12, "t")).ParamName);
        Assert.Equal(
            "fontSize",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneText("x", default, 0, "t")).ParamName);
        Assert.Equal(
            "colorToken",
            Assert.Throws<ArgumentException>(() => new SceneText("x", default, 12, " ")).ParamName);
        Assert.Equal(
            "anchor",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneText("x", default, 12, "t", (SceneTextAnchor)99)).ParamName);
        Assert.Equal(
            "baseline",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneText("x", default, 12, "t", baseline: (SceneTextBaseline)99)).ParamName);
        Assert.Equal(
            "weight",
            Assert.Throws<ArgumentOutOfRangeException>(() => new SceneText("x", default, 12, "t", weight: (SceneFontWeight)99)).ParamName);
    }

    [Fact]
    public void RenderScene_ValidatesSizeNodesAndSnapshots()
    {
        var line = new SceneLine(default, new ScenePoint(10, 10), new SceneStroke("t", 1));
        SceneNode[] nodes = [line];
        var scene = new RenderScene(new SceneSize(100, 50), nodes, "Title", "Description");

        nodes[0] = new SceneCircle(default, 1);

        Assert.Equal(new SceneSize(100, 50), scene.Size);
        Assert.Same(line, Assert.Single(scene.Nodes));
        Assert.Equal("Title", scene.Title);
        Assert.Equal("Description", scene.Description);
        Assert.Throws<NotSupportedException>(
            () => ((IList<SceneNode>)scene.Nodes)[0] = line);

        Assert.Equal(
            "nodes",
            Assert.Throws<ArgumentNullException>(() => new RenderScene(new SceneSize(1, 1), null!)).ParamName);
        Assert.Equal(
            "size",
            Assert.Throws<ArgumentOutOfRangeException>(() => new RenderScene(new SceneSize(0, 1), [])).ParamName);
        Assert.Equal(
            "size",
            Assert.Throws<ArgumentOutOfRangeException>(() => new RenderScene(new SceneSize(1, 0), [])).ParamName);
        Assert.Equal(
            "title",
            Assert.Throws<ArgumentException>(() => new RenderScene(new SceneSize(1, 1), [], " ")).ParamName);
        Assert.Equal(
            "description",
            Assert.Throws<ArgumentException>(() => new RenderScene(new SceneSize(1, 1), [], description: "\t")).ParamName);
        Assert.Equal(
            "nodes",
            Assert.Throws<ArgumentException>(() => new RenderScene(new SceneSize(1, 1), [null!])).ParamName);
    }
}
