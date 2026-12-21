using System.Globalization;
using Basalto.Core.Rendering;

namespace Basalto.Core.Tests.Rendering;

public sealed class IconDataTests
{
    [Fact]
    public void Constructor_StoresProperties()
    {
        IconData icon = new("test-icon", "M2 2L20 20", isFilled: true, viewBoxSize: 16);

        Assert.Equal("test-icon", icon.Name);
        Assert.Equal("M2 2L20 20", icon.PathData);
        Assert.True(icon.IsFilled);
        Assert.Equal(16, icon.ViewBoxSize);
    }

    [Fact]
    public void Constructor_DefaultsToOutline24()
    {
        IconData icon = new("dot", "M12 12L12.01 12");

        Assert.False(icon.IsFilled);
        Assert.Equal(24, icon.ViewBoxSize);
    }

    [Theory]
    [InlineData("")]
    [InlineData("Check")]
    [InlineData("1check")]
    [InlineData("check_icon")]
    [InlineData("check--icon")]
    [InlineData("check-")]
    [InlineData("-check")]
    [InlineData("check icon")]
    [InlineData("check.icon")]
    [InlineData("chéck")]
    public void Constructor_InvalidName_ThrowsArgumentException(string name)
    {
        ArgumentException exception = Assert.Throws<ArgumentException>(() => new IconData(name, "M0 0L1 1"));

        Assert.Equal("name", exception.ParamName);
    }

    [Fact]
    public void Constructor_NullName_ThrowsArgumentNullException()
    {
        ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => new IconData(null!, "M0 0L1 1"));

        Assert.Equal("name", exception.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("L1 1")]
    [InlineData("M")]
    [InlineData("M 1 1; L2 2")]
    [InlineData("M1 1<path>")]
    [InlineData("M1 1e3")]
    public void Constructor_InvalidPathData_ThrowsArgumentException(string? pathData)
    {
        if (pathData is null)
        {
            ArgumentNullException exception = Assert.Throws<ArgumentNullException>(() => new IconData("test", null!));
            Assert.Equal("pathData", exception.ParamName);
            return;
        }

        ArgumentException pathException = Assert.Throws<ArgumentException>(() => new IconData("test", pathData));
        Assert.Equal("pathData", pathException.ParamName);
    }

    [Theory]
    [InlineData("M 1 2")]
    [InlineData("m1 1l2 2")]
    [InlineData("M1,1 A2 2 0 0 1 4 4")]
    [InlineData("M0 0Q5 5 10 0T20 0Z")]
    [InlineData("M0 0C0 5 5 5 5 0S10 -5 10 0Z")]
    [InlineData("M4 7h16M4 12h16")]
    public void Constructor_ValidPathData_AcceptsSvgCommands(string pathData)
    {
        IconData icon = new("test", pathData);

        Assert.Equal(pathData, icon.PathData);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void Constructor_InvalidViewBoxSize_ThrowsArgumentOutOfRangeException(double viewBoxSize)
    {
        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(
            () => new IconData("test", "M0 0L1 1", viewBoxSize: viewBoxSize));

        Assert.Equal("viewBoxSize", exception.ParamName);
    }

    [Fact]
    public void ToSvg_OutlineIcon_ProducesDecorativeSvg()
    {
        IconData icon = new("check", "M5 12.5l4.5 4.5L19 7.5");

        string svg = icon.ToSvg(16);

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" width=\"16\" height=\"16\" class=\"bsl-icon\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><path d=\"M5 12.5l4.5 4.5L19 7.5\"/></svg>",
            svg);
    }

    [Fact]
    public void ToSvg_FilledIcon_UsesCurrentColorFillAndLabel()
    {
        IconData icon = new("solid", "M0 0L10 0L5 10Z", isFilled: true, viewBoxSize: 10);

        string svg = icon.ToSvg(32, "Done");

        Assert.Equal(
            "<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 10 10\" width=\"32\" height=\"32\" class=\"bsl-icon\" fill=\"currentColor\" role=\"img\" aria-label=\"Done\"><path d=\"M0 0L10 0L5 10Z\"/></svg>",
            svg);
    }

    [Fact]
    public void ToSvg_EscapesAccessibleLabel()
    {
        IconData icon = new("test", "M0 0L1 1");

        string svg = icon.ToSvg(24, "A & B <\"C\"> 'D'");

        Assert.Contains("role=\"img\" aria-label=\"A &amp; B &lt;&quot;C&quot;&gt; &#39;D&#39;\"", svg);
        Assert.DoesNotContain("aria-hidden", svg);
    }

    [Fact]
    public void ToSvg_FormatsSizesInvariantly()
    {
        CultureInfo original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = new CultureInfo("es-ES");
            IconData icon = new("test", "M0 0L1 1", viewBoxSize: 24.5);

            string svg = icon.ToSvg(18.25);

            Assert.Contains("viewBox=\"0 0 24.5 24.5\" width=\"18.25\" height=\"18.25\"", svg);
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    [InlineData(double.NaN)]
    [InlineData(double.PositiveInfinity)]
    public void ToSvg_InvalidPixelSize_ThrowsArgumentOutOfRangeException(double pixelSize)
    {
        IconData icon = new("test", "M0 0L1 1");

        ArgumentOutOfRangeException exception = Assert.Throws<ArgumentOutOfRangeException>(() => icon.ToSvg(pixelSize));

        Assert.Equal("pixelSize", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ToSvg_WhitespaceLabel_ThrowsArgumentException(string label)
    {
        IconData icon = new("test", "M0 0L1 1");

        ArgumentException exception = Assert.Throws<ArgumentException>(() => icon.ToSvg(24, label));

        Assert.Equal("label", exception.ParamName);
    }

    [Fact]
    public void Catalog_ExposesAllIconsByNameWithoutDuplicates()
    {
        Assert.Equal(14, IconCatalog.All.Count);
        Assert.Equal(IconCatalog.All.Count, IconCatalog.All.Select(icon => icon.Name).Distinct(StringComparer.Ordinal).Count());
        Assert.All(IconCatalog.All, icon =>
        {
            Assert.NotEmpty(icon.PathData);
            Assert.StartsWith("M", icon.PathData, StringComparison.Ordinal);
            Assert.False(icon.IsFilled);
            Assert.Equal(24, icon.ViewBoxSize);
            Assert.Same(icon, IconCatalog.Find(icon.Name));
            Assert.True(IconCatalog.TryGet(icon.Name, out IconData? found));
            Assert.Same(icon, found);
        });
    }

    [Fact]
    public void Catalog_StaticProperties_ReturnMatchingNamedIcons()
    {
        (string Name, IconData Icon)[] icons =
        [
            ("check", IconCatalog.Check),
            ("close", IconCatalog.Close),
            ("chevron-down", IconCatalog.ChevronDown),
            ("chevron-up", IconCatalog.ChevronUp),
            ("chevron-left", IconCatalog.ChevronLeft),
            ("chevron-right", IconCatalog.ChevronRight),
            ("search", IconCatalog.Search),
            ("info", IconCatalog.Info),
            ("warning", IconCatalog.Warning),
            ("error", IconCatalog.Error),
            ("menu", IconCatalog.Menu),
            ("plus", IconCatalog.Plus),
            ("minus", IconCatalog.Minus),
            ("more-horizontal", IconCatalog.MoreHorizontal),
        ];

        Assert.Equal(icons.Length, IconCatalog.All.Count);
        foreach ((string name, IconData icon) in icons)
        {
            Assert.Equal(name, icon.Name);
            Assert.Contains(icon, IconCatalog.All);
            Assert.Same(icon, IconCatalog.Find(name));
        }
    }

    [Fact]
    public void Catalog_Find_ReturnsNullForUnknownOrDifferentCaseName()
    {
        Assert.Null(IconCatalog.Find("does-not-exist"));
        Assert.Null(IconCatalog.Find("Check"));
        Assert.False(IconCatalog.TryGet("CHECK", out IconData? icon));
        Assert.Null(icon);
    }

    [Fact]
    public void Catalog_NullName_ThrowsArgumentNullException()
    {
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => IconCatalog.Find(null!)).ParamName);
        Assert.Equal("name", Assert.Throws<ArgumentNullException>(() => IconCatalog.TryGet(null!, out _)).ParamName);
    }

    [Fact]
    public void Catalog_All_IsReadOnly()
    {
        Assert.Throws<NotSupportedException>(() => ((IList<IconData>)IconCatalog.All).Add(new IconData("x", "M0 0L1 1")));
    }

    [Fact]
    public void Catalog_EveryIcon_RendersSvg()
    {
        foreach (IconData icon in IconCatalog.All)
        {
            string svg = icon.ToSvg(20);

            Assert.StartsWith("<svg xmlns=\"http://www.w3.org/2000/svg\"", svg, StringComparison.Ordinal);
            Assert.Contains($"<path d=\"{icon.PathData}\"/>", svg);
            Assert.Contains("aria-hidden=\"true\"", svg);
        }
    }
}
