using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class TabsTests
{
    [Fact]
    public void Render_Default_RendersHorizontalTabs()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno"), ("b", "Dos") }));

        var wrapper = cut.Find(".bsl-tabs");
        Assert.Equal("bsl-tabs bsl-tabs--horizontal", wrapper.GetAttribute("class"));
        Assert.Equal(2, cut.FindAll(".bsl-tabs__tab").Count);
    }

    [Fact]
    public void Render_Vertical_AddsVerticalClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno") })
            .Add(x => x.Vertical, true));

        Assert.Contains("bsl-tabs--vertical", cut.Find(".bsl-tabs").GetAttribute("class"));
    }

    [Fact]
    public void Render_ActiveTab_HasActiveClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno"), ("b", "Dos") })
            .Add(x => x.Value, "b"));

        var tabs = cut.FindAll(".bsl-tabs__tab");
        Assert.Contains("bsl-tabs__tab--active", tabs[1].GetAttribute("class"));
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno") })
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-tabs--disabled", cut.Find(".bsl-tabs").GetAttribute("class"));
    }

    [Fact]
    public void Render_WithoutContent_DoesNotRenderContentArea()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno"), ("b", "Dos") }));

        Assert.DoesNotContain("bsl-tabs__content", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Tabs>(p => p
            .Add(x => x.Items, new[] { ("a", "Uno") })
            .AddUnmatched("aria-label", "Pestañas"));

        Assert.Equal("Pestañas", cut.Find(".bsl-tabs").GetAttribute("aria-label"));
    }
}
