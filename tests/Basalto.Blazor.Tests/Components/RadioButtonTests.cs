using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Tests.Components;

public sealed class RadioButtonTests
{
    [Fact]
    public void Render_Default_RendersUnselectedRadioButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion")
            .Add(x => x.Label, "Opción A"));

        var wrapper = cut.Find(".bsl-radio-wrapper");
        Assert.Contains("bsl-radio-wrapper--md", wrapper.GetAttribute("class"));

        var input = cut.Find("input[type=radio]");
        Assert.False(input.HasAttribute("checked"));
        Assert.Equal("Opción A", cut.Find(".bsl-radio__label").TextContent);
        // Dot is only rendered when checked (conditional in Razor)
        Assert.Empty(cut.FindAll(".bsl-radio__dot"));
    }

    [Fact]
    public void Render_Selected_RendersSelectedRadioButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Value, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion")
            .Add(x => x.Label, "Opción A"));

        var input = cut.Find("input[type=radio]");
        Assert.True(input.HasAttribute("checked"));
        Assert.NotNull(cut.Find(".bsl-radio__dot"));
    }

    [Theory]
    [InlineData(RadioButtonSize.Small, "bsl-radio-wrapper--sm", "bsl-radio__circle--sm")]
    [InlineData(RadioButtonSize.Medium, "bsl-radio-wrapper--md", "bsl-radio__circle--md")]
    [InlineData(RadioButtonSize.Large, "bsl-radio-wrapper--lg", "bsl-radio__circle--lg")]
    public void Render_Size_AppliesCorrectClasses(RadioButtonSize size, string expectedWrapperClass, string expectedCircleClass)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion"));

        Assert.Contains(expectedWrapperClass, cut.Find(".bsl-radio-wrapper").GetAttribute("class"));
        Assert.Contains(expectedCircleClass, cut.Find(".bsl-radio__circle").GetAttribute("class"));
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion"));

        Assert.True(cut.Find("input[type=radio]").HasAttribute("disabled"));
    }

    [Fact]
    public async Task Click_SelectsAndInvokesCallback()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v))
            .Add(x => x.Name, "opcion")
            .Add(x => x.Label, "Opción A"));

        await cut.Find("input[type=radio]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.True(captured);
    }

    [Fact]
    public async Task Click_WhenDisabled_DoesNotSelect()
    {
        using var context = new BunitContext();
        bool? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.Value, false)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, v => captured = v))
            .Add(x => x.Name, "opcion"));

        await cut.Find("input[type=radio]").ChangeAsync(new ChangeEventArgs { Value = true });

        Assert.Null(captured);
    }

    [Fact]
    public void Render_WithoutLabel_RendersStandaloneRadioButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion"));

        Assert.Empty(cut.FindAll(".bsl-radio__label"));
        Assert.NotNull(cut.Find(".bsl-radio__circle"));
    }

    [Fact]
    public void Render_WithEmptyName_RendersWithEmptyNameAttribute()
    {
        using var context = new BunitContext();

        // EditorRequired is a design-time attribute; at runtime empty name is allowed
        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, ""));

        Assert.Equal("", cut.Find("input[type=radio]").GetAttribute("name"));
    }

    [Fact]
    public void Render_WithCustomId_UsesProvidedId()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.RadioButton>(p => p
            .Add(x => x.InputId, "mi-radio")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<bool>(this, _ => { }))
            .Add(x => x.Name, "opcion"));

        Assert.Equal("mi-radio", cut.Find("input[type=radio]").GetAttribute("id"));
    }
}
