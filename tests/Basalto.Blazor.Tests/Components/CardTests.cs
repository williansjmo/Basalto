using Bunit;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Tests.Components;

public sealed class CardTests
{
    [Fact]
    public void Render_WithTitleBodyAndFooter_RendersAllSlots()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Card>(p => p
            .Add(x => x.Title, "Resumen")
            .AddChildContent("Contenido principal")
            .Add(x => x.Footer, (RenderFragment)(builder => builder.AddContent(0, "Pie"))));

        var card = cut.Find(".bsl-card");
        Assert.Equal("Resumen", cut.Find(".bsl-card__title").TextContent);
        Assert.Equal("Contenido principal", cut.Find(".bsl-card__body").TextContent);
        Assert.Equal("Pie", cut.Find(".bsl-card__footer").TextContent);
    }

    [Fact]
    public void Render_WithoutTitleOrFooter_OmitsOptionalSlots()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Card>(p => p.AddChildContent("Solo cuerpo"));

        Assert.Empty(cut.FindAll(".bsl-card__header"));
        Assert.Empty(cut.FindAll(".bsl-card__footer"));
        Assert.Equal("Solo cuerpo", cut.Find(".bsl-card__body").TextContent);
    }

    [Fact]
    public void Render_Flat_AddsFlatModifier()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Card>(p => p
            .Add(x => x.Elevated, false)
            .AddChildContent("Plana"));

        Assert.Contains("bsl-card--flat", cut.Find(".bsl-card").GetAttribute("class"));
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Card>(p => p
            .AddUnmatched("id", "tarjeta")
            .AddUnmatched("aria-label", "Tarjeta de resumen")
            .AddChildContent("Contenido"));

        var card = cut.Find(".bsl-card");
        Assert.Equal("tarjeta", card.GetAttribute("id"));
        Assert.Equal("Tarjeta de resumen", card.GetAttribute("aria-label"));
    }

    [Fact]
    public void Render_AdditionalClass_IsMerged()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Card>(p => p
            .AddUnmatched("class", "mi-clase")
            .AddChildContent("Contenido"));

        var classes = cut.Find(".bsl-card").GetAttribute("class");
        Assert.Contains("bsl-card", classes);
        Assert.Contains("mi-clase", classes);
    }
}
