using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class TimePickerTests
{
    [Fact]
    public void Render_Default_RendersWrapper()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>();

        var wrapper = cut.Find(".bsl-timepicker-wrapper");
        Assert.Contains("bsl-timepicker-wrapper", wrapper.GetAttribute("class"));
    }

    [Theory]
    [InlineData(TimePickerSize.Small)]
    [InlineData(TimePickerSize.Medium)]
    [InlineData(TimePickerSize.Large)]
    public void Render_Size_AcceptsAllValues(TimePickerSize size)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .Add(x => x.Size, size));

        var wrapper = cut.Find(".bsl-timepicker-wrapper");
        Assert.Contains("bsl-timepicker-wrapper", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Value_DisplaysHoursAndMinutes()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .Add(x => x.Value, new TimeSpan(14, 30, 0)));

        var values = cut.FindAll(".bsl-timepicker__value");
        Assert.Equal("14", values[0].TextContent);
        Assert.Equal("30", values[1].TextContent);
    }

    [Fact]
    public void Render_Disabled_DisablesSpinButtons()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .Add(x => x.Disabled, true));

        var spinButtons = cut.FindAll(".bsl-timepicker__spin");
        Assert.All(spinButtons, b => Assert.True(b.HasAttribute("disabled")));
    }

    [Fact]
    public void Render_Label_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .Add(x => x.Label, "Hora de inicio"));

        Assert.Contains("Hora de inicio", cut.Markup);
    }

    [Fact]
    public void Render_ErrorText_IsRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .Add(x => x.ErrorText, "Hora inválida"));

        Assert.Contains("Hora inválida", cut.Markup);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TimePicker>(p => p
            .AddUnmatched("aria-label", "Seleccionar hora"));

        Assert.Equal("Seleccionar hora", cut.Find(".bsl-timepicker-wrapper").GetAttribute("aria-label"));
    }
}
