using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class DatePickerTests
{
    [Fact]
    public void Render_Default_RendersWrapper()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>();

        var wrapper = cut.Find(".bsl-datepicker-wrapper");
        Assert.Contains("bsl-datepicker-wrapper", wrapper.GetAttribute("class"));
    }

    [Theory]
    [InlineData(DatePickerSize.Small)]
    [InlineData(DatePickerSize.Medium)]
    [InlineData(DatePickerSize.Large)]
    public void Render_Size_AcceptsAllValues(DatePickerSize size)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .Add(x => x.Size, size));

        var wrapper = cut.Find(".bsl-datepicker-wrapper");
        Assert.Contains("bsl-datepicker-wrapper", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Value_DisplaysFormattedDate()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .Add(x => x.Value, new DateTime(2026, 12, 28)));

        var valueSpan = cut.Find(".bsl-datepicker__value");
        Assert.Contains("2026", valueSpan.TextContent);
    }

    [Fact]
    public void Render_Disabled_AddsDisabledAttributeToButton()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .Add(x => x.Disabled, true));

        var button = cut.Find(".bsl-datepicker__button");
        Assert.True(button.HasAttribute("disabled"));
    }

    [Fact]
    public void Render_Label_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .Add(x => x.Label, "Fecha de nacimiento"));

        Assert.Contains("Fecha de nacimiento", cut.Markup);
    }

    [Fact]
    public void Render_ErrorText_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .Add(x => x.ErrorText, "Fecha inválida"));

        Assert.Contains("Fecha inválida", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.DatePicker>(p => p
            .AddUnmatched("aria-label", "Seleccionar fecha"));

        Assert.Equal("Seleccionar fecha", cut.Find(".bsl-datepicker-wrapper").GetAttribute("aria-label"));
    }
}
