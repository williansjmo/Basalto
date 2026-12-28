using Basalto.Core.Controls;
using Xunit;

namespace Basalto.Maui.Tests;

/// <summary>
/// Verifica la geometría del icono del CheckBox de MAUI sin instanciar el control
/// (el proyecto de pruebas corre en net10.0 y no referencia Microsoft.Maui.Controls).
/// La regla es la del CSS: icono = área de contenido del box (box - 4) y el polyline
/// del svg (20 6, 9 17, 4 12) sobre un viewBox de 24, escalado por iconSize / 24.
/// </summary>
public sealed class CheckBoxGeometryTests
{
    private static (double Box, double Icon) Sizes(CheckBoxSize size) => size switch
    {
        CheckBoxSize.Small => (16d, 12d),
        CheckBoxSize.Large => (24d, 20d),
        _ => (20d, 16d),
    };

    [Theory]
    [InlineData(CheckBoxSize.Small, 16.0, 12.0)]
    [InlineData(CheckBoxSize.Medium, 20.0, 16.0)]
    [InlineData(CheckBoxSize.Large, 24.0, 20.0)]
    public void IconSize_IsBoxMinusBorder(CheckBoxSize size, double boxSize, double iconSize)
    {
        var (box, icon) = Sizes(size);

        Assert.Equal(boxSize, box);
        Assert.Equal(iconSize, icon);
        Assert.Equal(box - 4, icon);
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, 8.0, 5.5)]
    [InlineData(CheckBoxSize.Medium, 10.67, 7.33)]
    [InlineData(CheckBoxSize.Large, 13.33, 9.17)]
    public void Checkmark_VisibleStroke_MatchesCss(CheckBoxSize size, double expectedWidth, double expectedHeight)
    {
        var (_, icon) = Sizes(size);
        double k = icon / 24d;

        double[] xs = [20 * k, 9 * k, 4 * k];
        double[] ys = [6 * k, 17 * k, 12 * k];

        Assert.Equal(expectedWidth, xs.Max() - xs.Min(), 2);
        Assert.Equal(expectedHeight, ys.Max() - ys.Min(), 2);
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, 7.0)]
    [InlineData(CheckBoxSize.Medium, 9.33)]
    [InlineData(CheckBoxSize.Large, 11.67)]
    public void IndeterminateMark_VisibleStroke_MatchesCss(CheckBoxSize size, double expectedWidth)
    {
        var (_, icon) = Sizes(size);

        double width = icon * 19 / 24 - icon * 5 / 24;

        Assert.Equal(expectedWidth, width, 2);
    }
}
