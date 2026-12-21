using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class ProgressRingTests
{
    [Fact]
    public void Render_Determinate_SetsAttributesAndDashOffset()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p.Add(x => x.Value, 25));

        var ring = cut.Find("[role='progressbar']");
        Assert.Contains("bsl-progressring--md", ring.GetAttribute("class"));
        Assert.Equal("0", ring.GetAttribute("aria-valuemin"));
        Assert.Equal("100", ring.GetAttribute("aria-valuemax"));
        Assert.Equal("25", ring.GetAttribute("aria-valuenow"));
        Assert.Contains("stroke-dashoffset: 75", cut.Find(".bsl-progressring__indicator").GetAttribute("style"));
        Assert.Equal("true", cut.Find("svg.bsl-progressring__svg").GetAttribute("aria-hidden"));
        Assert.NotNull(cut.Find(".bsl-progressring__track"));
    }

    [Fact]
    public void Render_ClampsValueToRange()
    {
        using var context = new BunitContext();

        var high = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Value, 200)
            .Add(x => x.Max, 100));

        Assert.Equal("100", high.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
        Assert.Contains("stroke-dashoffset: 0", high.Find(".bsl-progressring__indicator").GetAttribute("style"));

        var low = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Value, -5)
            .Add(x => x.Min, 0));

        Assert.Equal("0", low.Find("[role='progressbar']").GetAttribute("aria-valuenow"));
        Assert.Contains("stroke-dashoffset: 100", low.Find(".bsl-progressring__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_CustomRange_ComputesDashOffset()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Min, 0)
            .Add(x => x.Max, 50)
            .Add(x => x.Value, 25));

        var ring = cut.Find("[role='progressbar']");
        Assert.Equal("50", ring.GetAttribute("aria-valuemax"));
        Assert.Equal("25", ring.GetAttribute("aria-valuenow"));
        Assert.Contains("stroke-dashoffset: 50", cut.Find(".bsl-progressring__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_Indeterminate_OmitsValueNowAndSetsClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>();

        var ring = cut.Find("[role='progressbar']");
        Assert.Contains("bsl-progressring--indeterminate", ring.GetAttribute("class"));
        Assert.False(ring.HasAttribute("aria-valuenow"));
        Assert.Null(cut.Find(".bsl-progressring__indicator").GetAttribute("style"));
    }

    [Fact]
    public void Render_WithLabelAndValueText_SetsAriaAttributes()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Value, 75)
            .Add(x => x.Label, "Subiendo archivo")
            .Add(x => x.ValueText, "75 %"));

        var ring = cut.Find("[role='progressbar']");
        Assert.Equal("Subiendo archivo", ring.GetAttribute("aria-label"));
        Assert.Equal("75 %", ring.GetAttribute("aria-valuetext"));
    }

    [Theory]
    [InlineData(ProgressRingSize.Small, "bsl-progressring--sm")]
    [InlineData(ProgressRingSize.Medium, "bsl-progressring--md")]
    [InlineData(ProgressRingSize.Large, "bsl-progressring--lg")]
    public void Render_Size_AppliesClass(ProgressRingSize size, string expected)
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Size, size)
            .Add(x => x.Value, 50));

        Assert.Contains(expected, cut.Find("[role='progressbar']").GetAttribute("class"));
    }

    [Fact]
    public void Render_InvalidRange_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Min, 5)
            .Add(x => x.Max, 1)));
    }

    [Fact]
    public void Render_NonFiniteValue_Throws()
    {
        using var context = new BunitContext();

        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Value, double.PositiveInfinity)));
    }

    [Fact]
    public void Render_AdditionalClass_IsMerged()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.ProgressRing>(p => p
            .Add(x => x.Value, 50)
            .AddUnmatched("class", "mi-clase"));

        Assert.Contains("mi-clase", cut.Find("[role='progressbar']").GetAttribute("class"));
    }
}
