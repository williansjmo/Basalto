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
        Assert.Equal(26, VisualSpecs.All.Count);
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
        Assert.True(VisualSpecs.All.ContainsKey("datepicker"));
        Assert.True(VisualSpecs.All.ContainsKey("tabs"));
        Assert.True(VisualSpecs.All.ContainsKey("treeview"));
        Assert.True(VisualSpecs.All.ContainsKey("timepicker"));
        Assert.True(VisualSpecs.All.ContainsKey("colorpicker"));
        Assert.True(VisualSpecs.All.ContainsKey("slider"));
        Assert.True(VisualSpecs.All.ContainsKey("rating"));
        Assert.True(VisualSpecs.All.ContainsKey("fileinput"));
        Assert.True(VisualSpecs.All.ContainsKey("dialog"));
        Assert.True(VisualSpecs.All.ContainsKey("notification"));
        Assert.True(VisualSpecs.All.ContainsKey("grid"));
        Assert.True(VisualSpecs.All.ContainsKey("pagination"));
        Assert.True(VisualSpecs.All.ContainsKey("chart"));
        Assert.True(VisualSpecs.All.ContainsKey("donutChart"));
        Assert.True(VisualSpecs.All.ContainsKey("sparkline"));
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
