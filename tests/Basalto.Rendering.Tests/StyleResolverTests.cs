using Basalto.Core.Rendering;
using Basalto.Core.Theming;
using Basalto.Rendering;
using Basalto.Rendering.VisualBuilders;

namespace Basalto.Rendering.Tests;

public sealed class StyleResolverTests
{
    private static VisualSpec ButtonSpec() =>
        new()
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
                [VisualState.Hover] = new StateSpec
                {
                    Surface = TokenRef.FromText("transparent"),
                    Border = TokenRef.FromReference("color.border.strong"),
                    StateLayer = VisualStateLayer.Hover
                },
                [VisualState.FocusVisible] = new StateSpec
                {
                    Surface = TokenRef.FromText("transparent"),
                    Border = TokenRef.FromReference("color.focus.ring"),
                    StateLayer = VisualStateLayer.Focus,
                    StateContent = TokenRef.FromReference("color.focus.ring")
                },
                [VisualState.Disabled] = new StateSpec
                {
                    Surface = TokenRef.FromReference("color.surface.sunken"),
                    Border = TokenRef.FromReference("color.border.hairline"),
                    Label = TokenRef.FromReference("color.onSurface.disabled"),
                    StateLayer = VisualStateLayer.None
                }
            },
            Motion = new MotionSpec { Duration = TokenRef.FromReference("motion.duration.fast") }
        };

    [Fact]
    public void Resolve_ButtonDefault_Light_ReturnsTransparentSurfaceAndControlBorder()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(ButtonSpec(), VisualState.Default);

        Assert.Null(style.Surface);
        Assert.Equal("color.border.control", style.BorderToken);
        Assert.Equal(1, style.BorderWidth);
        Assert.Equal(DesignTokens.RadiusMd, style.Radius);
        Assert.Equal(ThemeCatalog.Light.Palette.OnSurfacePrimary, style.Label);
        Assert.Equal(VisualStateLayer.None, style.StateLayer);
    }

    [Fact]
    public void Resolve_ButtonPrimaryDefault_ReturnsAccentSurface()
    {
        var spec = ButtonSpec();
        spec.Variants = new Dictionary<string, VariantSpec>
        {
            ["primary"] = new VariantSpec
            {
                States = new Dictionary<VisualState, StateSpec>
                {
                    [VisualState.Default] = new StateSpec
                    {
                        Surface = TokenRef.FromReference("color.accent.default"),
                        Border = TokenRef.FromReference("color.accent.default"),
                        Label = TokenRef.FromReference("color.onAccent")
                    }
                }
            }
        };

        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(spec, VisualState.Default, variant: "primary");

        Assert.Equal(ThemeCatalog.Light.Palette.AccentDefault, style.Surface);
        Assert.Equal("color.accent.default", style.SurfaceToken);
        Assert.Equal(ThemeCatalog.Light.Palette.OnAccent, style.Label);
    }

    [Fact]
    public void Resolve_ButtonPrimaryHover_ReturnsAccentHoverAndHoverLayer()
    {
        var spec = ButtonSpec();
        spec.Variants = new Dictionary<string, VariantSpec>
        {
            ["primary"] = new VariantSpec
            {
                States = new Dictionary<VisualState, StateSpec>
                {
                    [VisualState.Default] = new StateSpec
                    {
                        Surface = TokenRef.FromReference("color.accent.default"),
                        Label = TokenRef.FromReference("color.onAccent")
                    },
                    [VisualState.Hover] = new StateSpec
                    {
                        Surface = TokenRef.FromReference("color.accent.hover"),
                        StateLayer = VisualStateLayer.Hover
                    }
                }
            }
        };

        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(spec, VisualState.Hover, variant: "primary");

        Assert.Equal(ThemeCatalog.Light.Palette.AccentHover, style.Surface);
        Assert.Equal(VisualStateLayer.Hover, style.StateLayer);
    }

    [Fact]
    public void Resolve_ButtonDisabled_ReturnsSunkenSurfaceAndDisabledLabel()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(ButtonSpec(), VisualState.Disabled);

        Assert.Equal(ThemeCatalog.Light.Palette.SurfaceSunken, style.Surface);
        Assert.Equal(ThemeCatalog.Light.Palette.OnSurfaceDisabled, style.Label);
        Assert.Equal(VisualStateLayer.None, style.StateLayer);
    }

    [Fact]
    public void Resolve_UnknownVariant_FallsBackToDefault()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(ButtonSpec(), VisualState.Default, variant: "does-not-exist");

        Assert.Null(style.Surface);
        Assert.Equal("color.border.control", style.BorderToken);
    }

    [Fact]
    public void Resolve_UnknownState_FallsBackToDefault()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var style = resolver.Resolve(ButtonSpec(), VisualState.Checked);

        Assert.Null(style.Surface);
        Assert.Equal("color.border.control", style.BorderToken);
    }

    [Fact]
    public void ResolveColor_KnownColorToken_ReturnsThemeColor()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var color = resolver.ResolveColor(TokenRef.FromReference("color.accent.default"));

        Assert.Equal(ThemeCatalog.Light.Palette.AccentDefault, color);
    }

    [Fact]
    public void ResolveColor_Transparent_ReturnsNull()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        Assert.Null(resolver.ResolveColor(TokenRef.FromText("transparent")));
    }

    [Fact]
    public void ResolveColor_UnknownReference_ThrowsInvalidDataException()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        Assert.Throws<InvalidDataException>(() => resolver.ResolveColor(TokenRef.FromReference("color.unknown.token")));
    }

    [Fact]
    public void ResolveNumber_KnownNumberToken_ReturnsDesignToken()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        Assert.Equal(DesignTokens.RadiusMd, resolver.ResolveNumber(TokenRef.FromReference("radius.md")));
        Assert.Equal(DesignTokens.FocusRingWidth, resolver.ResolveNumber(TokenRef.FromReference("focus.ringWidth")));
    }

    [Fact]
    public void ResolveNumber_UnknownReference_ThrowsInvalidDataException()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        Assert.Throws<InvalidDataException>(() => resolver.ResolveNumber(TokenRef.FromReference("space.unknown")));
    }

    [Fact]
    public void ResolveNumber_NumberLiteral_ReturnsLiteral()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        Assert.Equal(42.5, resolver.ResolveNumber(TokenRef.FromNumber(42.5)));
    }
}
