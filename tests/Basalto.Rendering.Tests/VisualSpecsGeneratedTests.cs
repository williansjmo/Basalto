using Basalto.Core.Theming;
using Basalto.Rendering;

namespace Basalto.Rendering.Tests;

public sealed class VisualSpecsGeneratedTests
{
    [Fact]
    public void GeneratedSpecs_AreResolvable_ForEveryComponentInDefaultState()
    {
        var resolver = new StyleResolver(ThemeCatalog.Light);

        foreach (var (name, spec) in VisualSpecs.All)
        {
            var style = resolver.Resolve(spec, VisualState.Default);
            Assert.NotNull(style);
            Assert.True(style.Height >= 0);
        }
    }

    [Fact]
    public void GeneratedSpecs_ContainExpectedPilotComponents()
    {
        Assert.Equal(4, VisualSpecs.All.Count);
        Assert.True(VisualSpecs.All.ContainsKey("button"));
        Assert.True(VisualSpecs.All.ContainsKey("textbox"));
        Assert.True(VisualSpecs.All.ContainsKey("toggleswitch"));
        Assert.True(VisualSpecs.All.ContainsKey("card"));

        Assert.Same(VisualSpecs.Button, VisualSpecs.All["button"]);
        Assert.Same(VisualSpecs.Textbox, VisualSpecs.All["textbox"]);
        Assert.Same(VisualSpecs.Toggleswitch, VisualSpecs.All["toggleswitch"]);
        Assert.Same(VisualSpecs.Card, VisualSpecs.All["card"]);
    }

    [Fact]
    public void GeneratedSpecs_ResolveInAllThreeThemes_WithoutThrowing()
    {
        foreach (var theme in ThemeCatalog.All)
        {
            var resolver = new StyleResolver(theme);
            foreach (var (name, spec) in VisualSpecs.All)
            {
                var style = resolver.Resolve(spec, VisualState.Default);
                Assert.NotNull(style);
            }
        }
    }
}
