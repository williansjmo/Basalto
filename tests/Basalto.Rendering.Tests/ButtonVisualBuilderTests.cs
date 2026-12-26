using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Rendering.Tests;

public sealed class ButtonVisualBuilderTests
{
    private static (VisualSpec Spec, ResolvedStyle Style) DefaultButton()
    {
        var spec = new VisualSpec
        {
            Name = "button",
            Radius = TokenRef.FromReference("radius.md"),
            BorderWidth = 1,
            BorderToken = TokenRef.FromReference("color.border.control"),
            FocusRing = new FocusRingSpec
            {
                Width = TokenRef.FromReference("focus.ringWidth"),
                Offset = TokenRef.FromReference("focus.ringOffset"),
                Token = TokenRef.FromReference("color.focus.ring")
            },
            States = new Dictionary<VisualState, StateSpec>
            {
                [VisualState.Default] = new StateSpec
                {
                    Surface = TokenRef.FromText("transparent"),
                    Border = TokenRef.FromReference("color.border.control"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.None
                },
                [VisualState.FocusVisible] = new StateSpec
                {
                    Surface = TokenRef.FromText("transparent"),
                    Border = TokenRef.FromReference("color.focus.ring"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.Focus,
                    StateContent = TokenRef.FromReference("color.focus.ring")
                }
            }
        };

        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.Default);
        return (spec, style);
    }

    [Fact]
    public void Build_Default_RendersBackgroundBorderAndLabel()
    {
        var (spec, style) = DefaultButton();
        var scene = ButtonVisualBuilder.Build(spec, style, 120, 40, "Aceptar");

        Assert.Equal(new SceneSize(120, 40), scene.Size);
        Assert.Equal(2, scene.Nodes.Count);
        Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.IsType<SceneText>(scene.Nodes[1]);

        var rectangle = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal(new SceneRect(0, 0, 120, 40), rectangle.Bounds);
        Assert.Equal("color.border.control", rectangle.Stroke?.ColorToken);
        Assert.Equal(1, rectangle.Stroke?.Width);

        var text = Assert.IsType<SceneText>(scene.Nodes[1]);
        Assert.Equal("Aceptar", text.Text);
        Assert.Equal(SceneTextAnchor.Middle, text.Anchor);
        Assert.Equal(DesignTokens.FontSizeBody, text.FontSize);
    }

    [Fact]
    public void Build_FocusVisible_RendersFocusRingFirst()
    {
        var (spec, _) = DefaultButton();
        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.FocusVisible);
        var scene = ButtonVisualBuilder.Build(spec, style, 120, 40, "Aceptar");

        Assert.Equal(3, scene.Nodes.Count);
        Assert.IsType<SceneRectangle>(scene.Nodes[0]); // focus ring behind
        Assert.IsType<SceneRectangle>(scene.Nodes[1]); // background/border
        Assert.IsType<SceneText>(scene.Nodes[2]); // label

        var focusRing = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal(DesignTokens.FocusRingWidth, focusRing.Stroke?.Width);
    }

    [Fact]
    public void Build_EmptyLabel_OmitsTextNode()
    {
        var (spec, style) = DefaultButton();
        var scene = ButtonVisualBuilder.Build(spec, style, 120, 40, string.Empty);

        Assert.Single(scene.Nodes);
        Assert.IsType<SceneRectangle>(scene.Nodes[0]);
    }

    [Fact]
    public void Build_NullArguments_Throw()
    {
        var (spec, style) = DefaultButton();
        Assert.Throws<ArgumentNullException>(() => ButtonVisualBuilder.Build(null!, style, 120, 40, "X"));
        Assert.Throws<ArgumentNullException>(() => ButtonVisualBuilder.Build(spec, null!, 120, 40, "X"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ButtonVisualBuilder.Build(spec, style, 0, 40, "X"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ButtonVisualBuilder.Build(spec, style, 120, -1, "X"));
    }
}
