using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class ColorPickerTests
{
    [Fact]
    public void Render_Default_RendersWrapper()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>();

        var wrapper = cut.Find(".bsl-colorpicker-wrapper");
        Assert.Equal("bsl-colorpicker-wrapper", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Value_RendersHexInput()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.Value, "#2D5BFF"));

        var input = cut.Find("input[type=text]");
        Assert.Equal("#2D5BFF", input.GetAttribute("value"));
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-colorpicker--disabled", cut.Find(".bsl-colorpicker-wrapper").GetAttribute("class"));
    }

    [Fact]
    public void Render_ReadOnly_AddsReadOnlyClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.ReadOnly, true));

        Assert.Contains("bsl-colorpicker--readonly", cut.Find(".bsl-colorpicker-wrapper").GetAttribute("class"));
    }

    [Fact]
    public void Render_Required_AddsAriaRequiredOnInput()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.Required, true));

        var input = cut.Find("input");
        Assert.Equal("true", input.GetAttribute("aria-required"));
    }

    [Fact]
    public void Render_Label_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.Label, "Color primario"));

        Assert.Contains("Color primario", cut.Markup);
    }

    [Fact]
    public void Render_ErrorText_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .Add(x => x.ErrorText, "Color inválido"));

        Assert.Contains("Color inválido", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ColorPicker>(p => p
            .AddUnmatched("aria-label", "Seleccionar color"));

        Assert.Equal("Seleccionar color", cut.Find(".bsl-colorpicker-wrapper").GetAttribute("aria-label"));
    }
}
