using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Theming;

public sealed class DesignTokensTests
{
    [Fact]
    public void GeneratedPrimitives_MatchDocumentedScale()
    {
        Assert.Equal(0, DesignTokens.Spacing0);
        Assert.Equal(4, DesignTokens.Spacing4);
        Assert.Equal(16, DesignTokens.Spacing16);
        Assert.Equal(64, DesignTokens.Spacing64);
        Assert.Equal(10, DesignTokens.RadiusMd);
        Assert.Equal(16, DesignTokens.RadiusXl);
        Assert.Equal(999, DesignTokens.RadiusFull);
        Assert.Equal(14, DesignTokens.FontSizeBody);
        Assert.Equal(32, DesignTokens.FontSizeDisplay);
        Assert.Equal(600, DesignTokens.FontWeightSemibold);
        Assert.Equal(180, DesignTokens.DurationNormal);
        Assert.Equal(2, DesignTokens.FocusRingWidth);
        Assert.Equal(2, DesignTokens.FocusRingOffset);
        Assert.Equal(0.08, DesignTokens.StateHover);
        Assert.Equal(0.38, DesignTokens.StateDisabledContent);
    }

    [Fact]
    public void ApplyHover_BlackContentAtEightPercentOverWhite_CompositesToExpectedGray()
    {
        var result = DesignTokens.ApplyHover(BasaltoColor.FromHex("#FFFFFF"), BasaltoColor.FromHex("#000000"));

        // 8% of 255 rounds to alpha 20; white behind a black overlay at 20/255 yields 235.
        Assert.Equal(new BasaltoColor(235, 235, 235, 255), result);
    }

    [Fact]
    public void ApplyStateLayer_ZeroOpacity_ReturnsContainerColor()
    {
        var container = BasaltoColor.FromHex("#2753D6");
        var content = BasaltoColor.FromHex("#FFFFFF");

        var result = DesignTokens.ApplyStateLayer(container, content, 0);

        Assert.Equal(container, result);
    }

    [Fact]
    public void ApplyStateLayer_FullOpacity_ReturnsOpaqueContentColor()
    {
        var container = BasaltoColor.FromHex("#2753D6");
        var content = BasaltoColor.FromHex("#FFFFFF");

        var result = DesignTokens.ApplyStateLayer(container, content, 1);

        Assert.Equal(content, result);
    }

    [Theory]
    [InlineData(-0.01)]
    [InlineData(1.01)]
    public void ApplyStateLayer_OpacityOutOfRange_ThrowsArgumentOutOfRangeException(double opacity)
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => DesignTokens.ApplyStateLayer(BasaltoColor.FromRgb(0, 0, 0), BasaltoColor.FromRgb(255, 255, 255), opacity));
    }

    [Fact]
    public void ApplyDisabledContent_UsesThirtyEightPercentLayer()
    {
        var container = BasaltoColor.FromHex("#FFFFFF");
        var content = BasaltoColor.FromHex("#000000");

        var result = DesignTokens.ApplyDisabledContent(container, content);

        // 0.38 * 255 = 96.9 -> alpha 97; 255 - 97 = 158.
        Assert.Equal(158, result.R);
    }
}
