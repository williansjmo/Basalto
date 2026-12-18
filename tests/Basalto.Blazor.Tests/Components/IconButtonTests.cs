using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class IconButtonTests
{
    [Fact]
    public void Render_Default_RendersIconOnlyButtonWithAccessibleName()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.IconButton>(p => p
            .Add(x => x.Icon, IconCatalog.Search)
            .Add(x => x.Label, "Buscar"));

        var button = cut.Find("button");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("Buscar", button.GetAttribute("aria-label"));
        Assert.Contains("bsl-icon-button", button.GetAttribute("class"));
        Assert.Contains("bsl-button--ghost", button.GetAttribute("class"));
        Assert.Contains("bsl-button--md", button.GetAttribute("class"));
        Assert.NotNull(button.QuerySelector("svg.bsl-icon[aria-hidden='true']"));
    }

    [Fact]
    public async Task Click_Enabled_InvokesCallback()
    {
        using var context = new BunitContext();
        var clicked = 0;

        var cut = context.Render<Basalto.Blazor.Components.IconButton>(p => p
            .Add(x => x.Icon, IconCatalog.Close)
            .Add(x => x.Label, "Cerrar")
            .Add(x => x.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, _ => clicked++)));

        await cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.Equal(1, clicked);
    }

    [Fact]
    public void Render_Disabled_SetsNativeDisabled()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.IconButton>(p => p
            .Add(x => x.Icon, IconCatalog.Close)
            .Add(x => x.Label, "Cerrar")
            .Add(x => x.Disabled, true));

        Assert.True(cut.Find("button").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_Loading_ShowsSpinnerAndBusy()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.IconButton>(p => p
            .Add(x => x.Icon, IconCatalog.Close)
            .Add(x => x.Label, "Cerrar")
            .Add(x => x.Loading, true));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.NotNull(button.QuerySelector(".bsl-button__spinner"));
        Assert.Null(button.QuerySelector("svg.bsl-icon"));
    }

    [Fact]
    public void Render_MissingLabel_Throws()
    {
        using var context = new BunitContext();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            context.Render<Basalto.Blazor.Components.IconButton>(p => p
                .Add(x => x.Icon, IconCatalog.Search)
                .Add(x => x.Label, " ")));

        Assert.Contains("Label", ex.Message);
    }

    [Fact]
    public void Render_MissingIcon_Throws()
    {
        using var context = new BunitContext();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            context.Render<Basalto.Blazor.Components.IconButton>(p => p
                .Add(x => x.Icon, null!)
                .Add(x => x.Label, "Buscar")));

        Assert.Contains("Icon", ex.Message);
    }
}
