using Basalto.Blazor.Components;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class PaginationTests
{
    [Fact]
    public void Render_Default_ShowsSummaryPagesAndSizeSelector()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 0)
            .Add(x => x.PageSize, 25)
            .Add(x => x.TotalCount, 100));

        Assert.Equal("Mostrando 1–25 de 100", cut.Find(".bsl-pagination__summary").TextContent);
        var current = cut.Find(".bsl-pagination__page--current");
        Assert.Equal("1", current.TextContent);
        Assert.Equal("page", current.GetAttribute("aria-current"));
        Assert.Equal("bsl-pagination__page bsl-pagination__page--current", current.GetAttribute("class"));

        var pageButtons = cut.FindAll("button.bsl-pagination__page");
        Assert.Equal(["2", "3", "4"], pageButtons.Select(button => button.TextContent));

        var select = cut.Find("select.bsl-pagination__select");
        Assert.Equal(["10", "25", "50", "100"], select.QuerySelectorAll("option").Select(option => option.GetAttribute("value")));
        Assert.True(select.QuerySelectorAll("option")[1].HasAttribute("selected"));

        Assert.True(cut.Find("button[aria-label='Primera página']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Página anterior']").HasAttribute("disabled"));
        Assert.False(cut.Find("button[aria-label='Página siguiente']").HasAttribute("disabled"));
        Assert.False(cut.Find("button[aria-label='Última página']").HasAttribute("disabled"));
    }

    [Fact]
    public async Task ClickPageAndNavigationButtons_InvokePageChangedWithZeroBasedIndex()
    {
        using var context = new BunitContext();
        var changes = new List<int>();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 0)
            .Add(x => x.PageSize, 10)
            .Add(x => x.TotalCount, 50)
            .Add(x => x.PageChanged, EventCallback.Factory.Create<int>(this, index => changes.Add(index))));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 3']").ClickAsync(new MouseEventArgs());
        Assert.Equal([2], changes);
        Assert.Equal("3", cut.Find(".bsl-pagination__page--current").TextContent);
        Assert.Equal("Mostrando 21–30 de 50", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.False(cut.Find("button[aria-label='Primera página']").HasAttribute("disabled"));
        Assert.False(cut.Find("button[aria-label='Página anterior']").HasAttribute("disabled"));

        await cut.Find("button[aria-label='Página anterior']").ClickAsync(new MouseEventArgs());
        Assert.Equal(1, changes[^1]);
        Assert.Equal("2", cut.Find(".bsl-pagination__page--current").TextContent);

        await cut.Find("button[aria-label='Última página']").ClickAsync(new MouseEventArgs());
        Assert.Equal(4, changes[^1]);
        Assert.Equal("5", cut.Find(".bsl-pagination__page--current").TextContent);
        Assert.Equal("Mostrando 41–50 de 50", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.True(cut.Find("button[aria-label='Página siguiente']").HasAttribute("disabled"));

        await cut.Find("button[aria-label='Primera página']").ClickAsync(new MouseEventArgs());
        Assert.Equal(0, changes[^1]);
        Assert.Equal("1", cut.Find(".bsl-pagination__page--current").TextContent);
        Assert.Equal(4, changes.Count);
    }

    [Fact]
    public void Render_ManyPages_RendersEllipsisAndKeepsVisibleWindowBounded()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 0)
            .Add(x => x.PageSize, 10)
            .Add(x => x.TotalCount, 200));

        Assert.Single(cut.FindAll(".bsl-pagination__ellipsis"));
        var pageButtons = cut.FindAll("button.bsl-pagination__page");
        Assert.Equal(["2", "3", "4", "5", "20"], pageButtons.Select(button => button.TextContent));
        Assert.Equal("1", cut.Find(".bsl-pagination__page--current").TextContent);

        var middle = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 9)
            .Add(x => x.PageSize, 10)
            .Add(x => x.TotalCount, 200));

        Assert.Equal(2, middle.FindAll(".bsl-pagination__ellipsis").Count);
        Assert.Equal("10", middle.Find(".bsl-pagination__page--current").TextContent);
        Assert.Equal("Mostrando 91–100 de 200", middle.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal(7, middle.FindAll(".bsl-pagination__page, .bsl-pagination__ellipsis").Count);
    }

    [Fact]
    public async Task ChangePageSize_ResetsToFirstPageAndInvokesCallback()
    {
        using var context = new BunitContext();
        var sizes = new List<int>();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 2)
            .Add(x => x.PageSize, 10)
            .Add(x => x.TotalCount, 120)
            .Add(x => x.PageSizeChanged, EventCallback.Factory.Create<int>(this, size => sizes.Add(size))));

        Assert.Equal("21–30", cut.Find(".bsl-pagination__summary").TextContent[10..15]);

        await cut.Find("select.bsl-pagination__select").ChangeAsync(new ChangeEventArgs { Value = "50" });

        Assert.Equal([50], sizes);
        Assert.Equal("Mostrando 1–50 de 120", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal("1", cut.Find(".bsl-pagination__page--current").TextContent);
        Assert.True(cut.Find("select.bsl-pagination__select option[value='50']").HasAttribute("selected"));
    }

    [Fact]
    public void Render_UnknownTotal_HidesSummaryAndNumberedPages()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, 2)
            .Add(x => x.PageSize, 25));

        Assert.Empty(cut.FindAll(".bsl-pagination__summary"));
        Assert.Empty(cut.FindAll(".bsl-pagination__page"));
        Assert.False(cut.Find("button[aria-label='Página anterior']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Página siguiente']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Última página']").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_EmptyTotal_ShowsZeroSummaryAndDisablesNavigation()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.TotalCount, 0));

        Assert.Equal("Mostrando 0–0 de 0", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal("1", cut.Find(".bsl-pagination__page--current").TextContent);
        Assert.True(cut.Find("button[aria-label='Primera página']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Página anterior']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Página siguiente']").HasAttribute("disabled"));
        Assert.True(cut.Find("button[aria-label='Última página']").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_CustomOptionsAndHiddenChrome_AppliesConfiguration()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .Add(x => x.TotalCount, 60)
            .Add(x => x.PageSize, 25)
            .Add(x => x.PageSizeOptions, new[] { 20, 5, 20 })
            .Add(x => x.ShowPageSizeSelector, false)
            .Add(x => x.ShowSummary, false));

        Assert.Empty(cut.FindAll(".bsl-pagination__summary"));
        Assert.Empty(cut.FindAll("select"));
        Assert.Equal(3, cut.FindAll(".bsl-pagination__page").Count);

        var withSize = context.Render<BasaltoPagination>(p => p
            .Add(x => x.TotalCount, 60)
            .Add(x => x.PageSize, 25)
            .Add(x => x.PageSizeOptions, new[] { 20, 5, 20 }));

        Assert.Equal(["5", "20", "25"], withSize.Find("select").QuerySelectorAll("option").Select(option => option.GetAttribute("value")));
    }

    [Fact]
    public void Render_AdditionalAttributesAndClass_AreApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<BasaltoPagination>(p => p
            .AddUnmatched("id", "pie-1")
            .AddUnmatched("class", "mi-clase")
            .Add(x => x.TotalCount, 10));

        var root = cut.Find(".bsl-pagination");
        Assert.Equal("pie-1", root.GetAttribute("id"));
        Assert.Contains("mi-clase", root.GetAttribute("class"));
    }

    [Fact]
    public void Render_InvalidParameters_Throw()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageIndex, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageSize, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<BasaltoPagination>(p => p
            .Add(x => x.TotalCount, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<BasaltoPagination>(p => p
            .Add(x => x.MaxVisiblePages, 4)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<BasaltoPagination>(p => p
            .Add(x => x.PageSizeOptions, new[] { 0, 10 })));
    }
}
