using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class ProgressBarTests
{
    [Fact]
    public void Render_Determinate_SetsProgressbarAttributes()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p.Add(x => x.Value, 42));

        var bar = cut.Find("[role='progressbar']");
        Assert.Contains("bsl-progressbar--md", bar.GetAttribute("class"));
        Assert.Equal("0", bar.GetAttribute("aria-valuemin"));
        Assert.Equal("100", bar.GetAttribute("aria-valuemax"));
        Assert.Equal("42", bar.GetAttribute("aria-valuenow"));
        Assert.Contains("width: 42%", cut.Find(".bsl-progressbar__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_ClampsValueToRange()
    {
        using var context = new BunitContext();

        var high = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Value, 150)
            .Add(x => x.Max, 100));

        Assert.Equal("100", high.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
        Assert.Contains("width: 100%", high.Find(".bsl-progressbar__indicator").GetAttribute("style"));

        var low = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Value, -10)
            .Add(x => x.Min, 0));

        Assert.Equal("0", low.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
        Assert.Contains("width: 0%", low.Find(".bsl-progressbar__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_CustomRange_ComputesPercentage()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Min, -50)
            .Add(x => x.Max, 50)
            .Add(x => x.Value, 0));

        var bar = cut.Find("[role='progressbar']");
        Assert.Equal("-50", bar.GetAttribute("aria-valuemin"));
        Assert.Equal("50", bar.GetAttribute("aria-valuemax"));
        Assert.Equal("0", bar.GetAttribute("aria-valuenow"));
        Assert.Contains("width: 50%", cut.Find(".bsl-progressbar__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_Indeterminate_OmitsValueNowAndSetsClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>();

        var bar = cut.Find("[role='progressbar']");
        Assert.Contains("bsl-progressbar--indeterminate", bar.GetAttribute("class"));
        Assert.False(bar.HasAttribute("aria-valuenow"));
        Assert.Null(cut.Find(".bsl-progressbar__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithLabel_RendersLabelAndAriaLabelledBy()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Label, "Cargando")
            .Add(x => x.Value, 10));

        var label = cut.Find(".bsl-progressbar__label");
        var bar = cut.Find("[role='progressbar']");
        Assert.Equal("Cargando", label.TextContent);
        Assert.Equal(label.GetAttribute("id"), bar.GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void Render_WithLabelId_UsesExplicitLabelId()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Label, "Cargando")
            .Add(x => x.LabelId, "carga-label")
            .Add(x => x.Value, 10));

        Assert.Equal("carga-label", cut.Find(".bsl-progressbar__label").GetAttribute("id"));
        Assert.Equal("carga-label", cut.Find("[role='progressbar']").GetAttribute("aria-labelledby"));
    }

    [Fact]
    public void Render_ValueText_SetsAriaValueText()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Value, 3)
            .Add(x => x.Max, 10)
            .Add(x => x.ValueText, "3 de 10 archivos"));

        Assert.Equal("3 de 10 archivos", cut.Find("[role='progressbar']").GetAttribute("aria-valuetext"));
    }

    [Theory]
    [InlineData(ProgressBarSize.Small, "bsl-progressbar--sm")]
    [InlineData(ProgressBarSize.Medium, "bsl-progressbar--md")]
    [InlineData(ProgressBarSize.Large, "bsl-progressbar--lg")]
    public void Render_Size_AppliesClass(ProgressBarSize size, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.Value, 50));

        Assert.Contains(expected, cut.Find("[role='progressbar']").GetAttribute("class"));
    }

    [Fact]
    public void Render_InvalidRange_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Min, 10)
            .Add(x => x.Max, 10)));
    }

    [Fact]
    public void Render_NonFiniteValue_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Value, double.NaN)));
    }

    [Fact]
    public void Render_AdditionalAttributesAndClass_AreApplied()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressBar>(p => p
            .Add(x => x.Value, 20)
            .AddUnmatched("aria-label", "Progreso de carga")
            .AddUnmatched("class", "mi-clase"));

        var bar = cut.Find("[role='progressbar']");
        Assert.Equal("Progreso de carga", bar.GetAttribute("aria-label"));
        Assert.Contains("mi-clase", bar.GetAttribute("class"));
    }
}
