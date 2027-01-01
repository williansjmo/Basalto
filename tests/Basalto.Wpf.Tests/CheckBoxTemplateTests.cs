using System;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Windows;
using System.Windows.Media;
using Basalto.Core.Controls;
using BslCheckBox = Basalto.Wpf.Controls.CheckBox;

namespace Basalto.Wpf.Tests;

/// <summary>
/// Verifica que el icono del CheckBox de WPF tenga el trazo visible que manda el CSS
/// (8 / 10.7 / 13.3 para sm / md / lg). El CSS escala el svg del icono al area de
/// contenido del box (box - 4) y dibuja un polyline de 16 unidades sobre un viewBox
/// de 24, asi que el trazo visible es 16 * (box - 4) / 24.
/// </summary>
[Collection("WpfApplication")]
public sealed class CheckBoxTemplateTests
{
    private static void RunSta(Action action)
    {
        Exception? error = null;
        var thread = new Thread(() =>
        {
            try
            {
                action();
            }
            catch (Exception ex)
            {
                error = ex;
            }
        });
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        thread.Join();
        if (error is not null)
        {
            ExceptionDispatchInfo.Capture(error).Throw();
        }
    }

    private static FrameworkElement ApplyTemplate(CheckBoxSize size, bool? isChecked)
    {
        // Sin Application no hay diccionario de tema activo, y sin el diccionario
        // el control no encuentra su plantilla (DefaultStyleKey no resuelve).
        if (Application.Current is null)
        {
            _ = new Application();
        }

        var resources = Application.Current!.Resources;
        if (resources.MergedDictionaries.Count == 0)
        {
            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Generated/Light.xaml", UriKind.Relative),
            });
            resources.MergedDictionaries.Add(new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Controls.xaml", UriKind.Relative),
            });
        }

        var checkBox = new BslCheckBox { Size = size, IsChecked = isChecked };
        checkBox.ApplyTemplate();
        if (VisualTreeHelper.GetChildrenCount(checkBox) == 0)
        {
            // Sin un Application con su diccionario el control no tiene plantilla
            // (DefaultStyleKey no resuelve sin el tema cargado). Construimos la
            // plantilla desde Controls.xaml directamente.
            var dict = new ResourceDictionary
            {
                Source = new Uri("/Basalto.Wpf;component/Themes/Controls.xaml", UriKind.Relative),
            };
            if (dict[typeof(BslCheckBox)] is Style style)
            {
                checkBox.Style = style;
                checkBox.ApplyTemplate();
            }
        }

        return (FrameworkElement)VisualTreeHelper.GetChild(checkBox, 0);
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, 8.0)]
    [InlineData(CheckBoxSize.Medium, 10.7)]
    [InlineData(CheckBoxSize.Large, 13.3)]
    public void Checkmark_Width_MatchesCssVisibleStroke(CheckBoxSize size, double expected)
    {
        RunSta(() =>
        {
            var root = ApplyTemplate(size, true);
            var checkmark = root.FindName("Checkmark") as System.Windows.Shapes.Path;

            Assert.NotNull(checkmark);
            Assert.Equal(expected, checkmark!.Width, 3);
            Assert.Equal(expected, checkmark.Height, 3);
        });
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, 8.0)]
    [InlineData(CheckBoxSize.Medium, 10.7)]
    [InlineData(CheckBoxSize.Large, 13.3)]
    public void IndeterminateMark_Width_MatchesCssVisibleStroke(CheckBoxSize size, double expected)
    {
        RunSta(() =>
        {
            var root = ApplyTemplate(size, null);
            var mark = root.FindName("IndeterminateMark") as System.Windows.Shapes.Path;

            Assert.NotNull(mark);
            Assert.Equal(expected, mark!.Width, 3);
            Assert.Equal(expected, mark.Height, 3);
        });
    }

    [Theory]
    [InlineData(CheckBoxSize.Small, 16.0)]
    [InlineData(CheckBoxSize.Medium, 20.0)]
    [InlineData(CheckBoxSize.Large, 24.0)]
    public void BoxHost_Size_MatchesCheckboxToken(CheckBoxSize size, double expected)
    {
        RunSta(() =>
        {
            var root = ApplyTemplate(size, false);
            var boxHost = root.FindName("BoxHost") as FrameworkElement;

            Assert.NotNull(boxHost);
            Assert.Equal(expected, boxHost!.Width, 3);
            Assert.Equal(expected, boxHost.Height, 3);
        });
    }

    [Fact]
    public void IndeterminateMark_UsesFillStretch_SoTheHorizontalLineScales()
    {
        // El dash es una linea horizontal (bbox de alto 0): con Stretch=Uniform su
        // ancho no escalaba y se quedaba en 8 px. Tiene que ser Fill.
        RunSta(() =>
        {
            var root = ApplyTemplate(CheckBoxSize.Medium, null);
            var mark = root.FindName("IndeterminateMark") as System.Windows.Shapes.Path;

            Assert.NotNull(mark);
            Assert.Equal(Stretch.Fill, mark!.Stretch);
        });
    }
}
