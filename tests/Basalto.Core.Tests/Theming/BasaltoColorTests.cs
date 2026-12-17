using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Theming;

public sealed class BasaltoColorTests
{
    [Fact]
    public void FromHex_SixDigit_ReturnsOpaqueColor()
    {
        var color = BasaltoColor.FromHex("#2753D6");

        Assert.Equal(0x27, color.R);
        Assert.Equal(0x53, color.G);
        Assert.Equal(0xD6, color.B);
        Assert.Equal(255, color.A);
        Assert.True(color.IsOpaque);
    }

    [Fact]
    public void FromHex_EightDigitAndMissingHash_ReturnsColorWithAlpha()
    {
        var color = BasaltoColor.FromHex("0206177A");

        Assert.Equal(0x02, color.R);
        Assert.Equal(0x06, color.G);
        Assert.Equal(0x17, color.B);
        Assert.Equal(0x7A, color.A);
        Assert.False(color.IsOpaque);
    }

    [Theory]
    [InlineData("")]
    [InlineData("#FFF")]
    [InlineData("#GGGGGG")]
    [InlineData("#12345")]
    [InlineData("not-a-color")]
    public void FromHex_InvalidInput_ThrowsFormatException(string input)
    {
        Assert.Throws<FormatException>(() => BasaltoColor.FromHex(input));
    }

    [Fact]
    public void ContrastRatio_BlackAgainstWhite_IsTwentyOne()
    {
        var ratio = BasaltoColor.FromHex("#000000").ContrastRatio(BasaltoColor.FromHex("#FFFFFF"));

        Assert.Equal(21.0, ratio, 10);
    }

    [Fact]
    public void ContrastRatio_IdenticalColors_IsOne()
    {
        var color = BasaltoColor.FromHex("#2753D6");

        Assert.Equal(1.0, color.ContrastRatio(color), 10);
    }

    [Fact]
    public void ContrastRatio_IsSymmetric()
    {
        var dark = BasaltoColor.FromHex("#0F172A");
        var light = BasaltoColor.FromHex("#F8FAFC");

        Assert.Equal(dark.ContrastRatio(light), light.ContrastRatio(dark), 10);
    }

    [Fact]
    public void ContrastRatio_KnownPair_MatchesWcagValue()
    {
        var ratio = Contrast.Ratio(BasaltoColor.FromHex("#0F172A"), BasaltoColor.FromHex("#F8FAFC"));

        Assert.InRange(ratio, 17.0, 17.1);
    }

    [Fact]
    public void CompositeOver_HalfTransparentBlackOnWhite_BlendsToMidGray()
    {
        var overlay = BasaltoColor.FromArgb(128, 0, 0, 0);
        var result = overlay.CompositeOver(BasaltoColor.FromHex("#FFFFFF"));

        Assert.Equal(127, result.R);
        Assert.Equal(127, result.G);
        Assert.Equal(127, result.B);
        Assert.Equal(255, result.A);
    }

    [Fact]
    public void CompositeOver_OpaqueSource_ReturnsSourceColor()
    {
        var source = BasaltoColor.FromHex("#2753D6");

        var result = source.CompositeOver(BasaltoColor.FromHex("#FFFFFF"));

        Assert.Equal(source, result);
    }

    [Fact]
    public void WithAlpha_PreservesRgbAndReplacesAlpha()
    {
        var color = BasaltoColor.FromRgb(10, 20, 30).WithAlpha(64);

        Assert.Equal(BasaltoColor.FromArgb(64, 10, 20, 30), color);
    }

    [Fact]
    public void HexFormatting_UsesCssAndArgbOrders()
    {
        var opaque = BasaltoColor.FromRgb(0x0F, 0x17, 0x2A);
        var translucent = BasaltoColor.FromArgb(0x7A, 0x02, 0x06, 0x17);

        Assert.Equal("#0F172A", opaque.ToCssHex());
        Assert.Equal("#FF0F172A", opaque.ToArgbHex());
        Assert.Equal("#0206177A", translucent.ToCssHex());
        Assert.Equal("#7A020617", translucent.ToArgbHex());
    }

    [Theory]
    [InlineData(4.5, 4.5, true)]
    [InlineData(4.49, 4.5, false)]
    [InlineData(3.0, 3.0, true)]
    public void Meets_ComparesAgainstThreshold(double ratio, double minimum, bool expected)
    {
        Assert.Equal(expected, Contrast.Meets(ratio, minimum));
    }

    [Theory]
    [InlineData("text", 4.5)]
    [InlineData("largeText", 3.0)]
    [InlineData("nonText", 3.0)]
    public void MinimumFor_KnownCategory_ReturnsThreshold(string category, double expected)
    {
        Assert.Equal(expected, Contrast.MinimumFor(category));
    }

    [Fact]
    public void MinimumFor_UnknownCategory_ThrowsArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Contrast.MinimumFor("unknown"));
    }
}
