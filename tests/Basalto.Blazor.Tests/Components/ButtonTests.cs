using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class ButtonTests
{
    [Fact]
    public void Render_Default_RendersPrimaryMediumButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p.AddChildContent("Guardar"));

        var button = cut.Find("button");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("bsl-button bsl-button--primary bsl-button--md", button.GetAttribute("class"));
        Assert.False(button.HasAttribute("disabled"));
        Assert.False(button.HasAttribute("aria-busy"));
        Assert.Equal("Guardar", button.TextContent.Trim());
    }

    [Theory]
    [InlineData(ButtonVariant.Primary, "bsl-button--primary")]
    [InlineData(ButtonVariant.Secondary, "bsl-button--secondary")]
    [InlineData(ButtonVariant.Outline, "bsl-button--outline")]
    [InlineData(ButtonVariant.Ghost, "bsl-button--ghost")]
    [InlineData(ButtonVariant.Danger, "bsl-button--danger")]
    public void Render_Variant_AppliesClass(ButtonVariant variant, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Variant, variant)
            .AddChildContent("Acción"));

        Assert.Contains(expected, cut.Find("button").GetAttribute("class"));
    }

    [Theory]
    [InlineData(ButtonSize.Small, "bsl-button--sm")]
    [InlineData(ButtonSize.Medium, "bsl-button--md")]
    [InlineData(ButtonSize.Large, "bsl-button--lg")]
    public void Render_Size_AppliesClass(ButtonSize size, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Size, size)
            .AddChildContent("Acción"));

        Assert.Contains(expected, cut.Find("button").GetAttribute("class"));
    }

    [Fact]
    public async Task Click_Enabled_InvokesCallback()
    {
        using var context = new BunitContext();
        var clicked = 0;

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, _ => clicked++))
            .AddChildContent("Guardar"));

        await cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.Equal(1, clicked);
    }

    [Fact]
    public async Task Click_Disabled_DoesNotInvokeCallback()
    {
        using var context = new BunitContext();
        var clicked = 0;

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, _ => clicked++))
            .AddChildContent("Guardar"));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        await button.ClickAsync(new MouseEventArgs());

        Assert.Equal(0, clicked);
    }

    [Fact]
    public async Task Click_Loading_DoesNotInvokeCallbackAndExposesBusy()
    {
        using var context = new BunitContext();
        var clicked = 0;

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Loading, true)
            .Add(x => x.OnClick, EventCallback.Factory.Create<MouseEventArgs>(this, _ => clicked++))
            .AddChildContent("Guardar"));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.NotNull(button.QuerySelector(".bsl-button__spinner"));
        await button.ClickAsync(new MouseEventArgs());

        Assert.Equal(0, clicked);
    }

    [Fact]
    public void Render_WithStartIcon_RendersDecorativeSvgBeforeContent()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Icon, IconCatalog.Check)
            .AddChildContent("Guardar"));

        var button = cut.Find("button");
        var svg = button.QuerySelector("svg.bsl-icon");
        Assert.NotNull(svg);
        Assert.Equal("true", svg!.GetAttribute("aria-hidden"));
        Assert.Null(button.QuerySelector("svg[role='img']"));
    }

    [Fact]
    public void Render_WithEndIcon_RendersSvg()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Icon, IconCatalog.ChevronRight)
            .Add(x => x.IconPlacement, ButtonIconPlacement.End)
            .AddChildContent("Siguiente"));

        Assert.NotNull(cut.Find("button").QuerySelector("svg.bsl-icon"));
    }

    [Fact]
    public void Render_SubmitType_UsesNativeSubmit()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Type, "submit")
            .AddChildContent("Enviar"));

        Assert.Equal("submit", cut.Find("button").GetAttribute("type"));
    }

    [Fact]
    public void Render_InvalidType_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentException>(() => context.Render<Basalto.Blazor.Components.Button>(p => p
            .Add(x => x.Type, "banana")
            .AddChildContent("No")));
    }

    [Fact]
    public void Render_AdditionalClass_IsMerged()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.Button>(p => p
            .AddUnmatched("class", "mi-clase")
            .AddChildContent("Guardar"));

        var classes = cut.Find("button").GetAttribute("class");
        Assert.Contains("bsl-button", classes);
        Assert.Contains("mi-clase", classes);
    }
}
