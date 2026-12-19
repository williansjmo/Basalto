using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Tests.Components;

public sealed class CheckBoxTests
{
    [Fact]
    public void Render_Default_RendersUncheckedCheckbox()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Label, "Aceptar"));

        var wrapper = cut.Find(".bsl-checkbox-wrapper");
        Assert.Contains("bsl-checkbox-wrapper--md", wrapper.GetAttribute("class"));

        var input = cut.Find("input[type=checkbox]");
        Assert.False(input.HasAttribute("checked"));
        Assert.Equal("false", input.GetAttribute("aria-checked"));
        Assert.Equal("Aceptar", cut.Find(".bsl-checkbox__label").TextContent);
    }

    [Fact]
    public void Render_Checked_RendersCheckedCheckbox()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Value, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Label, "Aceptar"));

        var input = cut.Find("input[type=checkbox]");
        Assert.True(input.HasAttribute("checked"));
        Assert.Equal("true", input.GetAttribute("aria-checked"));
        Assert.NotNull(cut.Find(".bsl-checkbox__checkmark"));
    }

    [Fact]
    public void Render_Indeterminate_RendersIndeterminateState()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.Indeterminate, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        var input = cut.Find("input[type=checkbox]");
        Assert.Equal("mixed", input.GetAttribute("aria-checked"));
        Assert.Contains("bsl-checkbox--indeterminate", cut.Find(".bsl-checkbox").GetAttribute("class"));
        Assert.NotNull(cut.Find(".bsl-checkbox__indeterminate"));
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, "bsl-checkbox-wrapper--sm", "bsl-checkbox__box--sm")]
    [InlineData(CheckBoxSize.Medium, "bsl-checkbox-wrapper--md", "bsl-checkbox__box--md")]
    [InlineData(CheckBoxSize.Large, "bsl-checkbox-wrapper--lg", "bsl-checkbox__box--lg")]
    public void Render_Size_AppliesCorrectClasses(CheckBoxSize size, string expectedWrapperClass, string expectedBoxClass)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Contains(expectedWrapperClass, cut.Find(".bsl-checkbox-wrapper").GetAttribute("class"));
        Assert.Contains(expectedBoxClass, cut.Find(".bsl-checkbox__box").GetAttribute("class"));
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.True(cut.Find("input[type=checkbox]").HasAttribute("disabled"));
    }

    [Fact]
    public async Task Click_TogglesValueAndInvokesCallback()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v))
            .Add(x => x.Label, "Aceptar"));

        await cut.Find("input[type=checkbox]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.True(captured);
    }

    [Fact]
    public async Task Click_WhenDisabled_DoesNotToggle()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v)));

        await cut.Find("input[type=checkbox]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.Null(captured);
    }

    [Fact]
    public void Render_WithoutLabel_RendersStandaloneCheckbox()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Empty(cut.FindAll(".bsl-checkbox__label"));
        Assert.NotNull(cut.Find(".bsl-checkbox__box"));
    }

    [Fact]
    public void Render_WithCustomId_UsesProvidedId()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.CheckBox>(p => p
            .Add(x => x.InputId, "mi-check")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { })));

        Assert.Equal("mi-check", cut.Find("input[type=checkbox]").GetAttribute("id"));
    }
}
