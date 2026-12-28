using Basalto.Core.Theming;
using Basalto.Rendering;
using Xunit;

namespace Basalto.Maui.Tests;

public sealed class MauiRenderingTests
{
    [Fact]
    public void StyleResolver_ResolvesButtonDefault_LightTheme()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);
        var spec = VisualSpecs.Button;

        var style = resolver.Resolve(spec, Basalto.Rendering.VisualState.Default);

        Assert.NotNull(style);
        Assert.Equal(40, style.Height);
        Assert.Equal(16, style.PaddingInline);
        Assert.Equal(ThemeCatalog.Light.Palette.BorderControl, style.Border);
    }

    [Fact]
    public void StyleResolver_ResolvesButtonDefault_DarkTheme()
    {
        var resolver = new StyleResolver(ThemeCatalog.Dark);
        var spec = VisualSpecs.Button;

        var style = resolver.Resolve(spec, Basalto.Rendering.VisualState.Default);

        Assert.NotNull(style);
        Assert.Equal(40, style.Height);
        Assert.Equal(ThemeCatalog.Dark.Palette.BorderControl, style.Border);
    }

    [Fact]
    public void StyleResolver_ResolvesTextBoxDefault_HighContrastTheme()
    {
        var resolver = new StyleResolver(ThemeCatalog.HighContrast);
        var spec = VisualSpecs.Textbox;

        var style = resolver.Resolve(spec, Basalto.Rendering.VisualState.Default);

        Assert.NotNull(style);
        Assert.Equal(ThemeCatalog.HighContrast.Palette.BorderControl, style.Border);
        Assert.Equal(ThemeCatalog.HighContrast.Palette.SurfaceRaised, style.Surface);
    }

    [Fact]
    public void StyleResolver_ResolvesAllSpecs_LightTheme()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);

        foreach (var (name, spec) in VisualSpecs.All)
        {
            var style = resolver.Resolve(spec, Basalto.Rendering.VisualState.Default);
            Assert.True(style != null, $"Style for spec '{name}' should not be null.");
        }
    }
}
