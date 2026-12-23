using System.Globalization;
using Basalto.Core.Theming;

namespace Basalto.Core.Tests.Theming;

public sealed class ContrastAuditTests
{
    [Fact]
    public void AllBuiltInThemes_PassContrastAudit()
    {
        var violations = ContrastAudit.AuditAll();

        var details = string.Join(
            Environment.NewLine,
            violations.Select(violation => string.Create(
                CultureInfo.InvariantCulture,
                $"{violation.ThemeName}: {violation.Foreground} on {violation.Background} = {violation.Ratio:0.00}:1 < {violation.Required:0.0}:1")));

        Assert.True(violations.Count == 0, "Contrast violations:" + Environment.NewLine + details);
    }

    [Fact]
    public void AuditedPairCount_MatchesDocumentedMatrix()
    {
        // 6 text-on-surface + 3 on-accent + 1 accent container + 3 selection + 3 focus + 3 subtle border
        // + 3 control border + 2 strong border + 8 status + 16 data series + 7 grid editing/validation
        // = 55 audited pairs per theme.
        Assert.Equal(55, ContrastAudit.PairCount);
        Assert.Equal(3, ThemeCatalog.All.Count);
    }

    [Fact]
    public void LightTheme_PrimaryTextOnBaseSurface_MatchesExpectedRatio()
    {
        var palette = ThemeCatalog.Light.Palette;

        var ratio = Contrast.Ratio(palette.OnSurfacePrimary, palette.SurfaceBase);

        Assert.Equal(15.82, ratio, 2);
    }

    [Fact]
    public void HighContrastTheme_TextPair_ReachesAtLeastSevenToOne()
    {
        var palette = ThemeCatalog.HighContrast.Palette;

        var primary = Contrast.Ratio(palette.OnSurfacePrimary, palette.SurfaceBase);
        var secondary = Contrast.Ratio(palette.OnSurfaceSecondary, palette.SurfaceRaised);
        var onAccent = Contrast.Ratio(palette.OnAccent, palette.AccentDefault);

        Assert.True(primary >= 7.0, $"Expected >= 7:1, got {primary:0.00}:1");
        Assert.True(secondary >= 7.0, $"Expected >= 7:1, got {secondary:0.00}:1");
        Assert.True(onAccent >= 7.0, $"Expected >= 7:1, got {onAccent:0.00}:1");
    }

    [Fact]
    public void DarkTheme_DataSeries_AreDistinctColors()
    {
        var palette = ThemeCatalog.Dark.Palette;
        var series = Enumerable.Range(1, 8).Select(palette.GetDataSeries).ToArray();

        Assert.Equal(8, series.Distinct().Count());
    }
}
