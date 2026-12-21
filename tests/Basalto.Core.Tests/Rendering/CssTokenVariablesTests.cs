using System.Globalization;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class CssTokenVariablesTests
{
    [Theory]
    [InlineData("color.onSurface.primary", "--bsl-color-on-surface-primary")]
    [InlineData("color.onSurface.secondary", "--bsl-color-on-surface-secondary")]
    [InlineData("color.border.subtle", "--bsl-color-border-subtle")]
    [InlineData("color.data.series.8", "--bsl-color-data-series-8")]
    [InlineData("chart.series.1", "--bsl-chart-series-1")]
    [InlineData("chart.series.8", "--bsl-chart-series-8")]
    [InlineData("button.primary.container", "--bsl-button-primary-container")]
    [InlineData("grid.row.height", "--bsl-grid-row-height")]
    [InlineData("space.16", "--bsl-space-16")]
    public void Name_ConvertsTokenPathToCustomProperty(string token, string expected)
    {
        Assert.Equal(expected, CssTokenVariables.Name(token));
    }

    [Fact]
    public void Reference_WrapsNameInVar()
    {
        Assert.Equal("var(--bsl-color-border-subtle)", CssTokenVariables.Reference("color.border.subtle"));
        Assert.Equal("var(--bsl-chart-series-2)", CssTokenVariables.Reference("chart.series.2"));
    }

    [Fact]
    public void Name_ThrowsOnNullToken()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => CssTokenVariables.Name(null!));
        Assert.Equal("token", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(".")]
    [InlineData(".color")]
    [InlineData("color.")]
    [InlineData("color..primary")]
    [InlineData("color.border-subtle")]
    [InlineData("color.on Surface")]
    [InlineData("color.border.é")]
    [InlineData("color/border")]
    public void Name_RejectsInvalidTokenPaths(string token)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => CssTokenVariables.Name(token));
        Assert.Equal("token", exception.ParamName);
    }

    [Fact]
    public void Reference_RejectsInvalidToken()
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => CssTokenVariables.Reference("chart..series"));
        Assert.Equal("token", exception.ParamName);
    }

    [Fact]
    public void Name_IsCultureIndependent()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("tr-TR");
            Assert.Equal("--bsl-color-on-surface-primary", CssTokenVariables.Name("color.onSurface.primary"));
            Assert.Equal("--bsl-icon", CssTokenVariables.Name("icon"));
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}
