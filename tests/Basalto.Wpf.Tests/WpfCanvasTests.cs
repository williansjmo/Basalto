using System.Linq;
using System.Windows;
using System.Windows.Media;
using Basalto.Core.Rendering;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;
using Basalto.Wpf.Rendering;

namespace Basalto.Wpf.Tests;

public sealed class WpfCanvasTests
{
    [Fact]
    public void Draw_RectangleScene_ProducesGeometryDrawing()
    {
        var visual = new DrawingVisual();
        using var context = visual.RenderOpen();
        var canvas = new WpfCanvas(context, new StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light));

        var scene = new RenderScene(
            new SceneSize(100, 40),
            [
                new SceneRectangle(
                    new SceneRect(0, 0, 100, 40),
                    "color.accent.default",
                    1.0,
                    10,
                    new SceneStroke("color.border.control", 1),
                    "button background")
            ]);

        SceneRenderer.Draw(scene, canvas);
        context.Close();

        var drawing = visual.Drawing;
        var group = Assert.IsType<DrawingGroup>(drawing);
        var geometryDrawing = Assert.Single(group.Children.OfType<GeometryDrawing>());
        Assert.NotNull(geometryDrawing.Geometry);
        Assert.NotNull(geometryDrawing.Brush);
    }

    [Fact]
    public void Draw_TextScene_ProducesGlyphRunDrawing()
    {
        var visual = new DrawingVisual();
        using var context = visual.RenderOpen();
        var canvas = new WpfCanvas(context, new StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light));

        var scene = new RenderScene(
            new SceneSize(100, 40),
            [
                new SceneText("Hola", new ScenePoint(10, 10), 14, "color.onSurface.primary")
            ]);

        SceneRenderer.Draw(scene, canvas);
        context.Close();

        var drawing = visual.Drawing;
        var group = Assert.IsType<DrawingGroup>(drawing);
        Assert.True(group.Children.Count > 0, "Expected at least one drawn child for text.");
    }

    [Fact]
    public void Draw_EmptyScene_DoesNotThrow()
    {
        var visual = new DrawingVisual();
        using var context = visual.RenderOpen();
        var canvas = new WpfCanvas(context, new StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light));

        var scene = new RenderScene(new SceneSize(10, 10), []);

        SceneRenderer.Draw(scene, canvas);
        context.Close();

        // An empty scene produces a null or empty drawing; the important part is no exception.
        Assert.True(visual.Drawing is null || visual.Drawing is DrawingGroup);
    }

    [Fact]
    public void ButtonVisualBuilder_ProducesExpectedNodes()
    {
        var style = new Basalto.Rendering.StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light)
            .Resolve(VisualSpecs.Button, Basalto.Rendering.VisualState.Default);

        var scene = ButtonVisualBuilder.Build(
            VisualSpecs.Button,
            style,
            120,
            40,
            "Aceptar");

        Assert.Equal(new SceneSize(120, 40), scene.Size);
        Assert.Equal(2, scene.Nodes.Count);
        Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.IsType<SceneText>(scene.Nodes[1]);
    }

    [Fact]
    public void WpfCanvas_RendersButtonScene_WithoutThrowing()
    {
        var style = new Basalto.Rendering.StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light)
            .Resolve(VisualSpecs.Button, Basalto.Rendering.VisualState.Pressed);

        var scene = ButtonVisualBuilder.Build(
            VisualSpecs.Button,
            style,
            120,
            40,
            "Presionado");

        var visual = new DrawingVisual();
        using var context = visual.RenderOpen();
        var canvas = new WpfCanvas(context, new StyleResolver(Basalto.Core.Theming.ThemeCatalog.Light));

        SceneRenderer.Draw(scene, canvas);
        context.Close();

        Assert.NotNull(visual.Drawing);
    }
}
