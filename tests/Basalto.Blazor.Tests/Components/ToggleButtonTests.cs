using Basalto.Core.Controls;
using Basalto.Core.Rendering;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class ToggleButtonTests
{
    [Fact]
    public void Render_Default_RendersUnpressedSecondaryButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p.AddChildContent("Silenciar"));

        var button = cut.Find("button");
        Assert.Equal("button", button.GetAttribute("type"));
        Assert.Equal("false", button.GetAttribute("aria-pressed"));
        Assert.Contains("bsl-toggle-button", button.GetAttribute("class"));
        Assert.Contains("bsl-button--secondary", button.GetAttribute("class"));
    }

    [Fact]
    public async Task Click_Unpressed_InvokesValueChangedWithTrue()
    {
        using var context = new BunitContext();
        bool? changed = null;

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, value => changed = value))
            .AddChildContent("Silenciar"));

        await cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.True(changed);
    }

    [Fact]
    public async Task Click_Pressed_InvokesValueChangedWithFalse()
    {
        using var context = new BunitContext();
        bool? changed = null;

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p
            .Add(x => x.Value, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, value => changed = value))
            .AddChildContent("Silenciar"));

        var button = cut.Find("button");
        Assert.Equal("true", button.GetAttribute("aria-pressed"));
        await button.ClickAsync(new MouseEventArgs());

        Assert.False(changed);
    }

    [Fact]
    public async Task Click_Disabled_DoesNotInvokeValueChanged()
    {
        using var context = new BunitContext();
        var called = false;

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => called = true))
            .AddChildContent("Silenciar"));

        await cut.Find("button").ClickAsync(new MouseEventArgs());

        Assert.False(called);
    }

    [Fact]
    public void Render_WithIcon_RendersIcon()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p
            .Add(x => x.Icon, IconCatalog.Check)
            .AddChildContent("Activo"));

        Assert.NotNull(cut.Find("button").QuerySelector("svg.bsl-icon"));
    }

    [Fact]
    public void Render_Loading_IsDisabledBusyAndShowsSpinner()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleButton>(p => p
            .Add(x => x.Loading, true)
            .AddChildContent("Cargando"));

        var button = cut.Find("button");
        Assert.True(button.HasAttribute("disabled"));
        Assert.Equal("true", button.GetAttribute("aria-busy"));
        Assert.NotNull(button.QuerySelector(".bsl-button__spinner"));
    }
}
