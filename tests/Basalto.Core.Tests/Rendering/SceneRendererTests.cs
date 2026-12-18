using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class SceneRendererTests
{
    [Fact]
    public void Draw_DispatchesEveryNodeTypeInOrder()
    {
        SceneRectangle rectangle = new(new SceneRect(0, 0, 10, 10));
        SceneLine line = new(new ScenePoint(0, 0), new ScenePoint(1, 1), new SceneStroke("color.border.subtle", 1));
        ScenePolyline polyline = new([new ScenePoint(0, 0), new ScenePoint(1, 1)]);
        SceneCircle circle = new(new ScenePoint(2, 2), 1);
        SceneText text = new("Label", new ScenePoint(3, 3), 12, "color.onSurface.primary");
        RenderScene scene = new(new SceneSize(100, 100), [rectangle, line, polyline, circle, text]);
        RecordingCanvas canvas = new();

        SceneRenderer.Draw(scene, canvas);

        Assert.Equal(5, canvas.Count);
        Assert.Collection(
            canvas.Nodes,
            node => Assert.Same(rectangle, node),
            node => Assert.Same(line, node),
            node => Assert.Same(polyline, node),
            node => Assert.Same(circle, node),
            node => Assert.Same(text, node));
    }

    [Fact]
    public void Draw_SingleNode_DispatchesToMatchingMethod()
    {
        RecordingCanvas canvas = new();
        SceneRectangle rectangle = new(new SceneRect(0, 0, 10, 10));
        SceneLine line = new(new ScenePoint(0, 0), new ScenePoint(1, 1), new SceneStroke("color.border.subtle", 1));
        ScenePolyline polyline = new([new ScenePoint(0, 0), new ScenePoint(1, 1)]);
        SceneCircle circle = new(new ScenePoint(2, 2), 1);
        SceneText text = new("Label", new ScenePoint(3, 3), 12, "color.onSurface.primary");

        SceneRenderer.Draw(rectangle, canvas);
        SceneRenderer.Draw(line, canvas);
        SceneRenderer.Draw(polyline, canvas);
        SceneRenderer.Draw(circle, canvas);
        SceneRenderer.Draw(text, canvas);

        Assert.Collection(
            canvas.Nodes,
            node => Assert.Same(rectangle, node),
            node => Assert.Same(line, node),
            node => Assert.Same(polyline, node),
            node => Assert.Same(circle, node),
            node => Assert.Same(text, node));
    }

    [Fact]
    public void RecordingCanvas_NodesView_UpdatesLiveAndClearRemovesNodes()
    {
        RecordingCanvas canvas = new();
        IReadOnlyList<SceneNode> view = canvas.Nodes;
        SceneCircle circle = new(new ScenePoint(2, 2), 1);

        Assert.Empty(view);
        canvas.DrawCircle(circle);
        Assert.Single(view);
        Assert.Same(circle, view[0]);
        Assert.Equal(1, canvas.Count);

        canvas.Clear();

        Assert.Empty(view);
        Assert.Empty(canvas.Nodes);
        Assert.Equal(0, canvas.Count);
    }

    [Fact]
    public void Draw_EmptyScene_DoesNotCallCanvas()
    {
        RecordingCanvas canvas = new();

        SceneRenderer.Draw(new RenderScene(new SceneSize(10, 10), []), canvas);

        Assert.Equal(0, canvas.Count);
    }

    [Fact]
    public void Draw_NullArguments_ThrowArgumentNullException()
    {
        RecordingCanvas canvas = new();
        RenderScene scene = new(new SceneSize(10, 10), []);

        Assert.Equal(
            "scene",
            Assert.Throws<ArgumentNullException>(() => SceneRenderer.Draw((RenderScene)null!, canvas)).ParamName);
        Assert.Equal(
            "canvas",
            Assert.Throws<ArgumentNullException>(() => SceneRenderer.Draw(scene, null!)).ParamName);
        Assert.Equal(
            "node",
            Assert.Throws<ArgumentNullException>(() => SceneRenderer.Draw((SceneNode)null!, canvas)).ParamName);
        Assert.Equal(
            "canvas",
            Assert.Throws<ArgumentNullException>(() => SceneRenderer.Draw(new SceneCircle(new ScenePoint(1, 1), 1), null!)).ParamName);
    }

    [Fact]
    public void Draw_UnknownNodeType_ThrowsNotSupportedException()
    {
        RenderScene scene = new(new SceneSize(10, 10), [new UnknownNode()]);

        NotSupportedException exception = Assert.Throws<NotSupportedException>(() => SceneRenderer.Draw(scene, new RecordingCanvas()));

        Assert.Contains("UnknownNode", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void RecordingCanvas_ThrowsOnNullNodes()
    {
        RecordingCanvas canvas = new();

        Assert.Equal("rectangle", Assert.Throws<ArgumentNullException>(() => canvas.DrawRectangle(null!)).ParamName);
        Assert.Equal("line", Assert.Throws<ArgumentNullException>(() => canvas.DrawLine(null!)).ParamName);
        Assert.Equal("polyline", Assert.Throws<ArgumentNullException>(() => canvas.DrawPolyline(null!)).ParamName);
        Assert.Equal("circle", Assert.Throws<ArgumentNullException>(() => canvas.DrawCircle(null!)).ParamName);
        Assert.Equal("text", Assert.Throws<ArgumentNullException>(() => canvas.DrawText(null!)).ParamName);
        Assert.Equal(0, canvas.Count);
    }

    private sealed class UnknownNode : SceneNode
    {
        public UnknownNode()
            : base(null)
        {
        }
    }
}
