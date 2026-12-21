using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class BadgeTests
{
    [Fact]
    public void Render_Default_RendersNeutralMediumBadge()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Badge>(p => p.AddChildContent("Nuevo"));

        var badge = cut.Find("span");
        Assert.Equal("bsl-badge bsl-badge--neutral bsl-badge--md", badge.GetAttribute("class"));
        Assert.Equal("Nuevo", badge.TextContent);
    }

    [Theory]
    [InlineData(BadgeTone.Neutral, "bsl-badge--neutral")]
    [InlineData(BadgeTone.Accent, "bsl-badge--accent")]
    [InlineData(BadgeTone.Success, "bsl-badge--success")]
    [InlineData(BadgeTone.Warning, "bsl-badge--warning")]
    [InlineData(BadgeTone.Danger, "bsl-badge--danger")]
    [InlineData(BadgeTone.Info, "bsl-badge--info")]
    public void Render_Tone_AppliesClass(BadgeTone tone, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Badge>(p => p
            .Add(x => x.Tone, tone)
            .AddChildContent("Etiqueta"));

        Assert.Contains(expected, cut.Find("span").GetAttribute("class"));
    }

    [Theory]
    [InlineData(BadgeSize.Small, "bsl-badge--sm")]
    [InlineData(BadgeSize.Medium, "bsl-badge--md")]
    [InlineData(BadgeSize.Large, "bsl-badge--lg")]
    public void Render_Size_AppliesClass(BadgeSize size, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Badge>(p => p
            .Add(x => x.Size, size)
            .AddChildContent("Etiqueta"));

        Assert.Contains(expected, cut.Find("span").GetAttribute("class"));
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Badge>(p => p
            .AddUnmatched("aria-label", "3 pendientes")
            .AddChildContent("3"));

        var badge = cut.Find("span");
        Assert.Equal("3 pendientes", badge.GetAttribute("aria-label"));
        Assert.Equal("3", badge.TextContent);
    }

    [Fact]
    public void Render_AdditionalClass_IsMerged()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Badge>(p => p
            .AddUnmatched("class", "mi-clase")
            .AddChildContent("Etiqueta"));

        var classes = cut.Find("span").GetAttribute("class");
        Assert.Contains("bsl-badge", classes);
        Assert.Contains("mi-clase", classes);
    }
}
