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
        Assert.Equal(11, VisualSpecs.All.Count);
        Assert.True(VisualSpecs.All.ContainsKey("button"));
        Assert.True(VisualSpecs.All.ContainsKey("textbox"));
        Assert.True(VisualSpecs.All.ContainsKey("toggleswitch"));
        Assert.True(VisualSpecs.All.ContainsKey("card"));
        Assert.True(VisualSpecs.All.ContainsKey("checkbox"));
        Assert.True(VisualSpecs.All.ContainsKey("radiobutton"));
        Assert.True(VisualSpecs.All.ContainsKey("badge"));
        Assert.True(VisualSpecs.All.ContainsKey("progressbar"));
        Assert.True(VisualSpecs.All.ContainsKey("progressring"));
        Assert.True(VisualSpecs.All.ContainsKey("infobar"));
        Assert.True(VisualSpecs.All.ContainsKey("combobox"));

        Assert.Same(VisualSpecs.Button, VisualSpecs.All["button"]);
        Assert.Same(VisualSpecs.Textbox, VisualSpecs.All["textbox"]);
        Assert.Same(VisualSpecs.Toggleswitch, VisualSpecs.All["toggleswitch"]);
        Assert.Same(VisualSpecs.Card, VisualSpecs.All["card"]);
        Assert.Same(VisualSpecs.Checkbox, VisualSpecs.All["checkbox"]);
        Assert.Same(VisualSpecs.Radiobutton, VisualSpecs.All["radiobutton"]);
        Assert.Same(VisualSpecs.Badge, VisualSpecs.All["badge"]);
        Assert.Same(VisualSpecs.Progressbar, VisualSpecs.All["progressbar"]);
        Assert.Same(VisualSpecs.Progressring, VisualSpecs.All["progressring"]);
        Assert.Same(VisualSpecs.Infobar, VisualSpecs.All["infobar"]);
        Assert.Same(VisualSpecs.Combobox, VisualSpecs.All["combobox"]);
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
