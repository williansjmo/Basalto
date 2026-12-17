using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Theming;

public sealed class ThemeCatalogTests
{
    [Fact]
    public void All_ReturnsThreeConcreteThemesInOrder()
    {
        Assert.Collection(
            ThemeCatalog.All,
            theme => Assert.Equal(ThemeVariant.Light, theme.Variant),
            theme => Assert.Equal(ThemeVariant.Dark, theme.Variant),
            theme => Assert.Equal(ThemeVariant.HighContrast, theme.Variant));
    }

    [Fact]
    public void All_ReturnsSameInstancesAsGeneratedProperties()
    {
        Assert.Same(ThemeCatalog.Light, ThemeCatalog.All[0]);
        Assert.Same(ThemeCatalog.Dark, ThemeCatalog.All[1]);
        Assert.Same(ThemeCatalog.HighContrast, ThemeCatalog.All[2]);
    }

    [Fact]
    public void Resolve_SystemWithDefaultPreferences_ReturnsLight()
    {
        var theme = ThemeCatalog.Resolve(ThemeVariant.System, systemPrefersDark: false);

        Assert.Same(ThemeCatalog.Light, theme);
    }

    [Fact]
    public void Resolve_SystemWithDarkPreference_ReturnsDark()
    {
        var theme = ThemeCatalog.Resolve(ThemeVariant.System, systemPrefersDark: true);

        Assert.Same(ThemeCatalog.Dark, theme);
    }

    [Fact]
    public void Resolve_SystemWithHighContrastPreference_WinsOverDark()
    {
        var theme = ThemeCatalog.Resolve(ThemeVariant.System, systemPrefersDark: true, systemPrefersHighContrast: true);

        Assert.Same(ThemeCatalog.HighContrast, theme);
    }

    [Theory]
    [InlineData(ThemeVariant.Light)]
    [InlineData(ThemeVariant.Dark)]
    [InlineData(ThemeVariant.HighContrast)]
    public void Resolve_ExplicitVariant_IgnoresSystemPreferences(ThemeVariant variant)
    {
        var theme = ThemeCatalog.Resolve(variant, systemPrefersDark: true, systemPrefersHighContrast: true);

        Assert.Equal(variant, theme.Variant);
    }

    [Fact]
    public void Resolve_UndefinedVariant_ThrowsArgumentOutOfRangeException()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => ThemeCatalog.Resolve((ThemeVariant)99, systemPrefersDark: false));
    }

    [Fact]
    public void Theme_SystemVariant_ThrowsArgumentException()
    {
        var palette = ThemeCatalog.Light.Palette;

        Assert.Throws<ArgumentException>(() => new Theme(ThemeVariant.System, palette));
    }

    [Fact]
    public void Theme_ExposesNameAndHighContrastFlag()
    {
        Assert.Equal("light", ThemeCatalog.Light.Name);
        Assert.Equal("dark", ThemeCatalog.Dark.Name);
        Assert.Equal("high-contrast", ThemeCatalog.HighContrast.Name);
        Assert.False(ThemeCatalog.Light.IsHighContrast);
        Assert.True(ThemeCatalog.HighContrast.IsHighContrast);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(9)]
    public void GetDataSeries_IndexOutOfRange_ThrowsArgumentOutOfRangeException(int index)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => ThemeCatalog.Light.Palette.GetDataSeries(index));
    }
}
