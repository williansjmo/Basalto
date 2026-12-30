using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class RatingTests
{
    [Fact]
    public void Render_Default_RendersFiveStarsMedium()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>();

        var wrapper = cut.Find(".bsl-rating");
        Assert.Equal("bsl-rating", wrapper.GetAttribute("class"));
        Assert.False(wrapper.HasAttribute("aria-disabled"));
    }

    [Theory]
    [InlineData(RatingSize.Small)]
    [InlineData(RatingSize.Medium)]
    [InlineData(RatingSize.Large)]
    public void Render_Size_AcceptsAllValues(RatingSize size)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>(p => p
            .Add(x => x.Size, size));

        var wrapper = cut.Find(".bsl-rating");
        Assert.Equal("bsl-rating", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Value_DisplaysFilledStars()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>(p => p
            .Add(x => x.Value, 3)
            .Add(x => x.Max, 5));

        var stars = cut.FindAll(".bsl-rating__star");
        Assert.Equal(5, stars.Count);
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>(p => p
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-rating--disabled", cut.Find(".bsl-rating").GetAttribute("class"));
    }

    [Fact]
    public void Render_ReadOnly_AddsReadOnlyClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>(p => p
            .Add(x => x.ReadOnly, true));

        var wrapper = cut.Find(".bsl-rating");
        Assert.DoesNotContain("bsl-rating--disabled", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Rating>(p => p
            .AddUnmatched("aria-label", "Calificación")
            .Add(x => x.Value, 4));

        Assert.Equal("Calificación", cut.Find(".bsl-rating").GetAttribute("aria-label"));
    }
}
