using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class TextBoxTests
{
    [Fact]
    public void Render_Default_RendersTextInputWithMediumSize()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Value, "hola")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { }))
            .Add(x => x.Label, "Nombre"));

        var wrapper = cut.Find(".bsl-textbox-wrapper");
        Assert.Contains("bsl-textbox-wrapper--md", wrapper.GetAttribute("class"));

        var input = cut.Find("input");
        Assert.Equal("text", input.GetAttribute("type"));
        Assert.Equal("hola", input.GetAttribute("value"));
        Assert.Contains("bsl-textbox--md", input.GetAttribute("class"));
        Assert.Equal("Nombre", cut.Find("label").TextContent);
    }

    [Theory]
    [InlineData(TextBoxSize.Small, "bsl-textbox--sm", "bsl-textbox-wrapper--sm")]
    [InlineData(TextBoxSize.Medium, "bsl-textbox--md", "bsl-textbox-wrapper--md")]
    [InlineData(TextBoxSize.Large, "bsl-textbox--lg", "bsl-textbox-wrapper--lg")]
    public void Render_Size_AppliesCorrectClasses(TextBoxSize size, string inputClass, string wrapperClass)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.Contains(wrapperClass, cut.Find(".bsl-textbox-wrapper").GetAttribute("class"));
        Assert.Contains(inputClass, cut.Find("input").GetAttribute("class"));
    }

    [Theory]
    [InlineData("email", "email")]
    [InlineData("password", "password")]
    [InlineData("search", "search")]
    [InlineData("tel", "tel")]
    [InlineData("url", "url")]
    [InlineData("number", "number")]
    public void Render_Type_AppliesCorrectType(string type, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Type, type)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.Equal(expected, cut.Find("input").GetAttribute("type"));
    }

    [Fact]
    public void Render_InvalidType_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentException>(() => context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Type, "color")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { }))));
    }

    [Fact]
    public void Render_Disabled_SetsDisabledAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.True(cut.Find("input").HasAttribute("disabled"));
    }

    [Fact]
    public void Render_ReadOnly_SetsReadOnlyAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.ReadOnly, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.True(cut.Find("input").HasAttribute("readonly"));
    }

    [Fact]
    public void Render_Required_SetsRequiredAndAriaRequired()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Required, true)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        var input = cut.Find("input");
        Assert.True(input.HasAttribute("required"));
        // In Blazor, boolean attributes render as the attribute name when true
        Assert.True(input.HasAttribute("aria-required"));
    }

    [Fact]
    public void Render_WithHelperText_RendersHelperAndAriaDescribedBy()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { }))
            .Add(x => x.HelperText, "Ayuda"));

        Assert.NotNull(cut.Find(".bsl-textbox__helper"));
        // The helper element id follows the pattern {inputId}-helper
        Assert.Contains("-helper", cut.Find("input").GetAttribute("aria-describedby") ?? "");
    }

    [Fact]
    public void Render_WithErrorText_RendersErrorStateAndAriaInvalid()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { }))
            .Add(x => x.ErrorText, "Error"));

        var input = cut.Find("input");
        Assert.Contains("bsl-textbox--error", input.GetAttribute("class"));
        Assert.Equal("true", input.GetAttribute("aria-invalid"));
        Assert.NotNull(cut.Find(".bsl-textbox__error"));
        // The error element id follows the pattern {inputId}-error
        Assert.Contains("-error", input.GetAttribute("aria-describedby") ?? "");
    }

    [Fact]
    public void Render_WithPlaceholder_RendersPlaceholder()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { }))
            .Add(x => x.Placeholder, "Buscar"));

        Assert.Equal("Buscar", cut.Find("input").GetAttribute("placeholder"));
    }

    [Fact]
    public async Task Input_UpdatesValueAndInvokesCallback()
    {
        using var context = new BunitContext();
        string? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Value, "inicial")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, v => captured = v)));

        await cut.Find("input").InputAsync("nuevo");

        Assert.Equal("nuevo", captured);
    }

    [Fact]
    public async Task Input_WhenDisabled_DoesNotUpdateValue()
    {
        using var context = new BunitContext();
        string? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.Value, "inicial")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, v => captured = v)));

        await cut.Find("input").InputAsync("nuevo");

        Assert.Null(captured);
    }

    [Fact]
    public void Render_WithMaxLength_SetsMaxLengthAttribute()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.MaxLength, 10)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.Equal("10", cut.Find("input").GetAttribute("maxlength"));
    }

    [Fact]
    public void Render_WithCustomId_UsesProvidedId()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.InputId, "mi-input")
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.Equal("mi-input", cut.Find("input").GetAttribute("id"));
    }

    [Fact]
    public void Render_WithoutLabel_DoesNotRenderLabel()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TextBox>(p => p
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => { })));

        Assert.Empty(cut.FindAll("label"));
    }
}
