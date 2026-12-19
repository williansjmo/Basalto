using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Tests.Components;

public sealed class ToggleSwitchTests
{
    [Fact]
    public void Render_Default_RendersOffSwitch()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Label, "Activar"));

        var wrapper = cut.Find(".bsl-toggle-wrapper");
        Assert.Contains("bsl-toggle-wrapper--md", wrapper.GetAttribute("class"));

        var input = cut.Find("input[type=checkbox]");
        Assert.False(input.HasAttribute("checked"));
        Assert.Equal("false", input.GetAttribute("aria-checked"));
        Assert.Equal("switch", input.GetAttribute("role"));
        Assert.Equal("Activar", cut.Find(".bsl-toggle__label").TextContent);
    }

    [Fact]
    public void Render_On_RendersOnSwitch()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Value, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Label, "Activar"));

        var input = cut.Find("input[type=checkbox]");
        Assert.True(input.HasAttribute("checked"));
        Assert.Equal("true", input.GetAttribute("aria-checked"));
    }

    [Theory]
    [InlineData(ToggleSwitchSize.Small, "bsl-toggle-wrapper--sm", "bsl-toggle__track--sm")]
    [InlineData(ToggleSwitchSize.Medium, "bsl-toggle-wrapper--md", "bsl-toggle__track--md")]
    [InlineData(ToggleSwitchSize.Large, "bsl-toggle-wrapper--lg", "bsl-toggle__track--lg")]
    public void Render_Size_AppliesCorrectClasses(ToggleSwitchSize size, string expectedWrapperClass, string expectedTrackClass)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Contains(expectedWrapperClass, cut.Find(".bsl-toggle-wrapper").GetAttribute("class"));
        Assert.Contains(expectedTrackClass, cut.Find(".bsl-toggle__track").GetAttribute("class"));
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.True(cut.Find("input[type=checkbox]").HasAttribute("disabled"));
    }

    [Fact]
    public async Task Click_TogglesValueAndInvokesCallback()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v))
            .Add(x => x.Label, "Activar"));

        await cut.Find("input[type=checkbox]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.True(captured);
    }

    [Fact]
    public async Task Click_WhenDisabled_DoesNotToggle()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v)));

        await cut.Find("input[type=checkbox]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.Null(captured);
    }

    [Fact]
    public void Render_WithoutLabel_RendersStandaloneSwitch()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Empty(cut.FindAll(".bsl-toggle__label"));
        Assert.NotNull(cut.Find(".bsl-toggle__track"));
        Assert.NotNull(cut.Find(".bsl-toggle__thumb"));
    }

    [Fact]
    public void Render_WithCustomId_UsesProvidedId()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ToggleSwitch>(p => p
            .Add(x => x.InputId, "mi-toggle")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Equal("mi-toggle", cut.Find("input[type=checkbox]").GetAttribute("id"));
    }
}
