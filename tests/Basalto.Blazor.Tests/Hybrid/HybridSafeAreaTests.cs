using System.Globalization;
using Basalto.Blazor.Hybrid;

namespace Basalto.Blazor.Tests.Hybrid;

public sealed class HybridSafeAreaTests
{
    [Fact]
    public void Constructor_StoresInsetsAndComputesTotals()
    {
        var area = new HybridSafeArea(24, 4, 16, 6);

        Assert.Equal(24, area.Top);
        Assert.Equal(4, area.Right);
        Assert.Equal(16, area.Bottom);
        Assert.Equal(6, area.Left);
        Assert.Equal(10, area.Horizontal);
        Assert.Equal(40, area.Vertical);
        Assert.Equal(HybridSafeArea.Zero, default);
    }

    [Fact]
    public void Zero_IsAllZeroWithZeroCssPadding()
    {
        Assert.Equal(0, HybridSafeArea.Zero.Top);
        Assert.Equal(0, HybridSafeArea.Zero.Right);
        Assert.Equal(0, HybridSafeArea.Zero.Bottom);
        Assert.Equal(0, HybridSafeArea.Zero.Left);
        Assert.Equal("0 0 0 0", HybridSafeArea.Zero.ToCssPadding());
    }

    [Fact]
    public void Constructor_ValidatesEachInset()
    {
        double[] invalid = [-0.1, double.NaN, double.PositiveInfinity, double.NegativeInfinity];
        foreach (double value in invalid)
        {
            Assert.Equal(
                "top",
                Assert.Throws<ArgumentOutOfRangeException>(() => new HybridSafeArea(value, 0, 0, 0)).ParamName);
            Assert.Equal(
                "right",
                Assert.Throws<ArgumentOutOfRangeException>(() => new HybridSafeArea(0, value, 0, 0)).ParamName);
            Assert.Equal(
                "bottom",
                Assert.Throws<ArgumentOutOfRangeException>(() => new HybridSafeArea(0, 0, value, 0)).ParamName);
            Assert.Equal(
                "left",
                Assert.Throws<ArgumentOutOfRangeException>(() => new HybridSafeArea(0, 0, 0, value)).ParamName);
        }
    }

    [Fact]
    public void InitAndWith_ValidateInsetValues()
    {
        var area = new HybridSafeArea(1, 2, 3, 4);

        Assert.Equal(
            "Top",
            Assert.Throws<ArgumentOutOfRangeException>(() => new HybridSafeArea { Top = -1 }).ParamName);
        Assert.Equal(
            "Left",
            Assert.Throws<ArgumentOutOfRangeException>(() => area with { Left = double.NaN }).ParamName);

        HybridSafeArea updated = area with { Top = 10, Right = 0 };
        Assert.Equal(new HybridSafeArea(10, 0, 3, 4), updated);
        Assert.Equal(new HybridSafeArea(1, 2, 3, 4), area);
    }

    [Fact]
    public void ToCssPadding_UsesInvariantCultureAndThreeDecimals()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            var area = new HybridSafeArea(12.34567, 0.0004, 8.0004, 1.25);

            Assert.Equal("12.346px 0 8px 1.25px", area.ToCssPadding());
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
