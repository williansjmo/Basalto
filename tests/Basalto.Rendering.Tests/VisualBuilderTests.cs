using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Rendering.Tests;

public sealed class VisualBuilderTests
{
    private static (VisualSpec Spec, ResolvedStyle Style) ButtonDefault() =>
        ButtonSpecWithResolver();

    private static (VisualSpec Spec, ResolvedStyle Style) ButtonSpecWithResolver()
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

    private static (VisualSpec Spec, ResolvedStyle Style) TextboxDefault()
    {
        var spec = new VisualSpec
        {
            Name = "textbox",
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
                    Surface = TokenRef.FromReference("color.surface.raised"),
                    Border = TokenRef.FromReference("color.border.control"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.None
                },
                [VisualState.FocusVisible] = new StateSpec
                {
                    Surface = TokenRef.FromReference("color.surface.raised"),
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

    private static (VisualSpec Spec, ResolvedStyle Style) ToggleSwitchDefault()
    {
        var spec = new VisualSpec
        {
            Name = "toggleswitch",
            Radius = TokenRef.FromReference("radius.full"),
            BorderWidth = 1,
            BorderToken = TokenRef.FromReference("color.border.control"),
            FocusRing = new FocusRingSpec
            {
                Width = TokenRef.FromReference("focus.ringWidth"),
                Offset = TokenRef.FromReference("focus.ringOffset"),
                Token = TokenRef.FromReference("color.focus.ring")
            },
            Sizes = new Dictionary<string, SizeSpec>
            {
                ["md"] = new SizeSpec { Height = 20, TrackHeight = 20, TrackWidth = 36, ThumbSize = 16 }
            },
            States = new Dictionary<VisualState, StateSpec>
            {
                [VisualState.Default] = new StateSpec
                {
                    Surface = TokenRef.FromReference("color.border.control"),
                    Border = TokenRef.FromReference("color.border.control"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.None
                },
                [VisualState.Checked] = new StateSpec
                {
                    Surface = TokenRef.FromReference("color.accent.default"),
                    Border = TokenRef.FromReference("color.accent.default"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.None
                }
            }
        };

        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.Default);
        return (spec, style);
    }

    private static (VisualSpec Spec, ResolvedStyle Style) CardDefault()
    {
        var spec = new VisualSpec
        {
            Name = "card",
            Radius = TokenRef.FromReference("radius.lg"),
            BorderWidth = 1,
            BorderToken = TokenRef.FromReference("color.border.hairline"),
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
                    Surface = TokenRef.FromReference("color.surface.raised"),
                    Border = TokenRef.FromReference("color.border.hairline"),
                    Label = TokenRef.FromReference("color.onSurface.primary"),
                    StateLayer = VisualStateLayer.None,
                    Shadow = TokenRef.FromText("elevation.1")
                }
            }
        };

        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.Default);
        return (spec, style);
    }

    [Fact]
    public void Button_Build_Default_RendersBackgroundBorderAndLabel()
    {
        var (spec, style) = ButtonDefault();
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
    public void Button_Build_FocusVisible_RendersFocusRingFirst()
    {
        var (spec, _) = ButtonDefault();
        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.FocusVisible);
        var scene = ButtonVisualBuilder.Build(spec, style, 120, 40, "Aceptar");

        Assert.Equal(3, scene.Nodes.Count);
        Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.IsType<SceneRectangle>(scene.Nodes[1]);
        Assert.IsType<SceneText>(scene.Nodes[2]);

        var focusRing = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal(DesignTokens.FocusRingWidth, focusRing.Stroke?.Width);
    }

    [Fact]
    public void Textbox_Build_Default_RendersFieldAndValue()
    {
        var (spec, style) = TextboxDefault();
        var scene = TextboxVisualBuilder.Build(spec, style, 200, 40, label: "Nombre", value: "Juan");

        Assert.True(scene.Nodes.Count >= 3); // label + field + value
        Assert.IsType<SceneText>(scene.Nodes[0]); // label
        Assert.IsType<SceneRectangle>(scene.Nodes[1]); // field
        Assert.IsType<SceneText>(scene.Nodes[2]); // value

        var field = Assert.IsType<SceneRectangle>(scene.Nodes[1]);
        Assert.Equal("color.border.control", field.Stroke?.ColorToken);
        Assert.Equal(DesignTokens.RadiusMd, field.CornerRadius);
    }

    [Fact]
    public void Textbox_Build_Error_RendersErrorText()
    {
        var (spec, style) = TextboxDefault();
        var scene = TextboxVisualBuilder.Build(spec, style, 200, 40, error: "Campo requerido");

        Assert.Contains(scene.Nodes, n => n is SceneText t && t.Text == "Campo requerido");
    }

    [Fact]
    public void ToggleSwitch_Build_Unchecked_RendersTrackAndThumb()
    {
        var (spec, style) = ToggleSwitchDefault();
        var scene = ToggleSwitchVisualBuilder.Build(spec, style, 100, 20, isChecked: false, label: "Activar");

        Assert.Equal(new SceneSize(100, 20), scene.Size);
        Assert.True(scene.Nodes.Count >= 3); // track + thumb + label

        var track = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal(36, track.Bounds.Width);
        Assert.Equal(20, track.Bounds.Height);
        var label = Assert.IsType<SceneText>(scene.Nodes[2]);
        Assert.Equal(36 + DesignTokens.Spacing12, label.Position.X);
    }

    [Fact]
    public void ToggleSwitch_Build_Checked_RendersAccentTrackAndShiftedThumb()
    {
        var (spec, _) = ToggleSwitchDefault();
        var style = new StyleResolver(ThemeCatalog.Light).Resolve(spec, VisualState.Checked);
        var scene = ToggleSwitchVisualBuilder.Build(spec, style, 100, 20, isChecked: true);

        var track = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal("color.accent.default", track.FillToken);
        Assert.True(scene.Nodes.Count >= 2);
        Assert.IsType<SceneCircle>(scene.Nodes[1]);
    }

    [Fact]
    public void Card_Build_Default_RendersSurfaceAndTitle()
    {
        var (spec, style) = CardDefault();
        var scene = CardVisualBuilder.Build(spec, style, 300, 160, title: "Tarjeta", body: "Contenido");

        Assert.Equal(new SceneSize(300, 160), scene.Size);
        Assert.True(scene.Nodes.Count >= 3); // surface + title + body

        var surface = Assert.IsType<SceneRectangle>(scene.Nodes[0]);
        Assert.Equal("color.surface.raised", surface.FillToken);
        Assert.Equal(DesignTokens.RadiusLg, surface.CornerRadius);

        var title = Assert.IsType<SceneText>(scene.Nodes[1]);
        Assert.Equal("Tarjeta", title.Text);
    }

    [Fact]
    public void Builders_NullArguments_Throw()
    {
        var (spec, style) = ButtonDefault();
        Assert.Throws<ArgumentNullException>(() => ButtonVisualBuilder.Build(null!, style, 120, 40, "X"));
        Assert.Throws<ArgumentNullException>(() => ButtonVisualBuilder.Build(spec, null!, 120, 40, "X"));
        Assert.Throws<ArgumentOutOfRangeException>(() => ButtonVisualBuilder.Build(spec, style, 0, 40, "X"));

        var (tspec, tstyle) = TextboxDefault();
        Assert.Throws<ArgumentNullException>(() => TextboxVisualBuilder.Build(null!, tstyle, 120, 40));
        Assert.Throws<ArgumentOutOfRangeException>(() => TextboxVisualBuilder.Build(tspec, tstyle, -1, 40));

        var (sspec, sstyle) = ToggleSwitchDefault();
        Assert.Throws<ArgumentNullException>(() => ToggleSwitchVisualBuilder.Build(null!, sstyle, 120, 20));
        Assert.Throws<ArgumentOutOfRangeException>(() => ToggleSwitchVisualBuilder.Build(sspec, sstyle, 120, 0));

        var (cspec, cstyle) = CardDefault();
        Assert.Throws<ArgumentNullException>(() => CardVisualBuilder.Build(null!, cstyle, 120, 160));
        Assert.Throws<ArgumentOutOfRangeException>(() => CardVisualBuilder.Build(cspec, cstyle, 0, 160));
    }
}
