using Basalto.Core.Controls;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class ComboBoxTests
{
    private static readonly IReadOnlyList<ComboBoxOption> PlanOptions =
    [
        new("basico", "Básico"),
        new("estandar", "Estándar"),
        new("premium", "Premium"),
    ];

    [Fact]
    public void Render_Default_RendersMediumSelectWithoutLabelOrSelection()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.InputId, "demo-plan")
            .Add(x => x.Options, PlanOptions));

        var wrapper = cut.Find(".bsl-combobox-wrapper");
        var select = cut.Find("select");
        Assert.Equal("bsl-combobox-wrapper bsl-combobox-wrapper--md", wrapper.GetAttribute("class"));
        Assert.Equal("bsl-combobox bsl-combobox--md", select.GetAttribute("class"));
        Assert.Equal("demo-plan", select.GetAttribute("id"));
        Assert.False(select.HasAttribute("disabled"));
        Assert.False(select.HasAttribute("required"));
        Assert.False(select.HasAttribute("aria-invalid"));
        Assert.False(select.HasAttribute("aria-describedby"));
        Assert.Empty(cut.FindAll("label"));
        Assert.Empty(cut.FindAll(".bsl-combobox__helper"));
        Assert.Empty(cut.FindAll(".bsl-combobox__error"));
        Assert.Equal(3, cut.FindAll("option").Count);
    }

    [Fact]
    public void Render_Options_RendersInOrderWithValuesAndLabels()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, PlanOptions));

        var options = cut.FindAll("option");
        Assert.Equal(["basico", "estandar", "premium"], options.Select(option => option.GetAttribute("value")));
        Assert.Equal(["Básico", "Estándar", "Premium"], options.Select(option => option.TextContent));
        Assert.All(options, option => Assert.False(option.HasAttribute("selected")));
    }

    [Fact]
    public void Render_Value_MarksMatchingOptionSelected()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Value, "estandar")
            .Add(x => x.Options, PlanOptions));

        var options = cut.FindAll("option");
        Assert.False(options[0].HasAttribute("selected"));
        Assert.True(options[1].HasAttribute("selected"));
        Assert.False(options[2].HasAttribute("selected"));
    }

    [Fact]
    public void Render_Placeholder_SelectsDisabledPlaceholderWhenEmpty()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Placeholder, "Selecciona un plan")
            .Add(x => x.Options, PlanOptions));

        var options = cut.FindAll("option");
        Assert.Equal(4, options.Count);
        Assert.Equal(string.Empty, options[0].GetAttribute("value"));
        Assert.Equal("Selecciona un plan", options[0].TextContent);
        Assert.True(options[0].HasAttribute("disabled"));
        Assert.True(options[0].HasAttribute("selected"));
        Assert.False(options[1].HasAttribute("selected"));
    }

    [Fact]
    public void Render_PlaceholderWithValue_DoesNotSelectPlaceholder()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Placeholder, "Selecciona un plan")
            .Add(x => x.Value, "premium")
            .Add(x => x.Options, PlanOptions));

        var options = cut.FindAll("option");
        Assert.False(options[0].HasAttribute("selected"));
        Assert.True(options[3].HasAttribute("selected"));
    }

    [Fact]
    public void Render_WithLabelAndInputId_LinksLabelFor()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Label, "Plan")
            .Add(x => x.InputId, "campo-plan")
            .Add(x => x.Options, PlanOptions));

        var label = cut.Find("label");
        Assert.Equal("Plan", label.TextContent);
        Assert.Equal("campo-plan", label.GetAttribute("for"));
        Assert.Equal("campo-plan", cut.Find("select").GetAttribute("id"));
    }

    [Fact]
    public void Render_WithHelperTextAndError_SetsAriaAndErrorState()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.InputId, "campo-plan")
            .Add(x => x.HelperText, "Puedes cambiarlo después.")
            .Add(x => x.ErrorText, "Selecciona un plan.")
            .Add(x => x.Options, PlanOptions));

        var select = cut.Find("select");
        Assert.Contains("bsl-combobox--error", select.GetAttribute("class"));
        Assert.Equal("true", select.GetAttribute("aria-invalid"));
        Assert.Equal("campo-plan-helper campo-plan-error", select.GetAttribute("aria-describedby"));
        Assert.Equal("campo-plan-helper", cut.Find(".bsl-combobox__helper").GetAttribute("id"));
        var error = cut.Find(".bsl-combobox__error");
        Assert.Equal("campo-plan-error", error.GetAttribute("id"));
        Assert.Equal("alert", error.GetAttribute("role"));
    }

    [Fact]
    public async Task Render_Disabled_SetsAttributeAndIgnoresChanges()
    {
        using var context = new BunitContext();
        string? captured = "sin-cambios";

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Disabled, true)
            .Add(x => x.Options, PlanOptions)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => captured = value)));

        Assert.True(cut.Find("select").HasAttribute("disabled"));
        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = "basico" });
        Assert.Equal("sin-cambios", captured);
    }

    [Fact]
    public void Render_Required_SetsRequiredAndAriaRequired()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Required, true)
            .Add(x => x.Options, PlanOptions));

        var select = cut.Find("select");
        Assert.True(select.HasAttribute("required"));
        Assert.Equal("true", select.GetAttribute("aria-required"));
    }

    [Fact]
    public async Task Render_Change_InvokesValueChangedAndSelectsOption()
    {
        using var context = new BunitContext();
        string? captured = null;

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, PlanOptions)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => captured = value)));

        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = "premium" });

        Assert.Equal("premium", captured);
        var options = cut.FindAll("option");
        Assert.False(options[0].HasAttribute("selected"));
        Assert.False(options[1].HasAttribute("selected"));
        Assert.True(options[2].HasAttribute("selected"));
    }

    [Fact]
    public async Task Render_ChangeToSameValue_DoesNotInvokeCallback()
    {
        using var context = new BunitContext();
        var calls = 0;

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Value, "basico")
            .Add(x => x.Options, PlanOptions)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, _ => calls++)));

        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = "basico" });

        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task Render_ChangeToDisabledOrUnknownValue_IsIgnored()
    {
        using var context = new BunitContext();
        string? captured = "sin-cambios";
        IReadOnlyList<ComboBoxOption> options =
        [
            new("basico", "Básico"),
            new("legacy", "Heredado", Disabled: true),
        ];

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, options)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => captured = value)));

        Assert.True(cut.FindAll("option")[1].HasAttribute("disabled"));

        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = "legacy" });
        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = "desconocido" });

        Assert.Equal("sin-cambios", captured);
        Assert.All(cut.FindAll("option"), option => Assert.False(option.HasAttribute("selected")));
    }

    [Fact]
    public async Task Render_ChangeToEmpty_ClearsValueAndSelectsPlaceholder()
    {
        using var context = new BunitContext();
        string? captured = "sin-cambios";

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Value, "basico")
            .Add(x => x.Placeholder, "Selecciona un plan")
            .Add(x => x.Options, PlanOptions)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<string?>(this, value => captured = value)));

        await cut.Find("select").ChangeAsync(new ChangeEventArgs { Value = string.Empty });

        Assert.Null(captured);
        var options = cut.FindAll("option");
        Assert.True(options[0].HasAttribute("selected"));
        Assert.False(options[1].HasAttribute("selected"));
    }

    [Theory]
    [InlineData(ComboBoxSize.Small, "bsl-combobox-wrapper--sm", "bsl-combobox--sm")]
    [InlineData(ComboBoxSize.Medium, "bsl-combobox-wrapper--md", "bsl-combobox--md")]
    [InlineData(ComboBoxSize.Large, "bsl-combobox-wrapper--lg", "bsl-combobox--lg")]
    public void Render_Size_AppliesWrapperAndSelectModifier(ComboBoxSize size, string wrapperClass, string selectClass)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.Options, PlanOptions));

        Assert.Contains(wrapperClass, cut.Find(".bsl-combobox-wrapper").GetAttribute("class"));
        Assert.Contains(selectClass, cut.Find("select").GetAttribute("class"));
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRenderedOnSelect()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, PlanOptions)
            .AddUnmatched("aria-label", "Plan de suscripción")
            .AddUnmatched("name", "plan"));

        var select = cut.Find("select");
        Assert.Equal("Plan de suscripción", select.GetAttribute("aria-label"));
        Assert.Equal("plan", select.GetAttribute("name"));
    }

    [Fact]
    public void Render_RendersDecorativeChevronIcon()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, PlanOptions));

        var icon = cut.Find(".bsl-combobox__icon");
        Assert.Equal("true", icon.GetAttribute("aria-hidden"));
        Assert.NotNull(icon.QuerySelector("svg.bsl-icon"));
    }

    [Fact]
    public void Render_DuplicateOptionValues_Throws()
    {
        using var context = new BunitContext();
        IReadOnlyList<ComboBoxOption> options =
        [
            new("plan", "Básico"),
            new("plan", "Estándar"),
        ];

        var exception = Assert.Throws<ArgumentException>(() => context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, options)));

        Assert.Contains("Duplicate option value", exception.Message);
    }

    [Fact]
    public void Render_InvalidOptionValueOrLabel_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentException>(() => context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, new[] { new ComboBoxOption(string.Empty, "Vacío") })));

        Assert.Throws<ArgumentException>(() => context.Render<Basalto.Blazor.Components.ComboBox>(p => p
            .Add(x => x.Options, new[] { new ComboBoxOption("plan", string.Empty) })));
    }
}
