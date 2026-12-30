using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class SliderTests
{
    [Fact]
    public void Render_Default_RendersHorizontalSlider()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>();

        var wrapper = cut.Find(".bsl-slider");
        Assert.Equal("bsl-slider bsl-slider--horizontal", wrapper.GetAttribute("class"));
        Assert.False(wrapper.HasAttribute("disabled"));
    }

    [Fact]
    public void Render_Vertical_AddsVerticalClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .Add(x => x.Vertical, true));

        Assert.Contains("bsl-slider--vertical", cut.Find(".bsl-slider").GetAttribute("class"));
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-slider--disabled", cut.Find(".bsl-slider").GetAttribute("class"));
    }

    [Fact]
    public void Render_MinMax_AreApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .Add(x => x.Min, 10)
            .Add(x => x.Max, 200)
            .Add(x => x.Value, 55));

        var input = cut.Find("input[type=range]");
        Assert.Equal("10", input.GetAttribute("min"));
        Assert.Equal("200", input.GetAttribute("max"));
        Assert.Equal("55", input.GetAttribute("value"));
    }

    [Fact]
    public void Render_Step_IsApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .Add(x => x.Step, 5));

        var input = cut.Find("input[type=range]");
        Assert.Equal("5", input.GetAttribute("step"));
    }

    [Fact]
    public void Render_AriaLabel_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .Add(x => x.AriaLabel, "Volumen"));

        var input = cut.Find("input[type=range]");
        Assert.Equal("Volumen", input.GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Slider>(p => p
            .AddUnmatched("aria-labelledby", "slider-label"));

        var wrapper = cut.Find(".bsl-slider");
        Assert.Equal("slider-label", wrapper.GetAttribute("aria-labelledby"));
    }
}
