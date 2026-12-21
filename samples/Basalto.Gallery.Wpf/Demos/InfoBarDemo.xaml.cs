using System.Windows;
using System.Windows.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

public partial class InfoBarDemo : UserControl
{
    public InfoBarDemo()
    {
        InitializeComponent();
    }

    private void InfoBar_Dismissed(object sender, RoutedEventArgs e)
    {
        if (sender is InfoBar infoBar)
        {
            infoBar.IsOpen = false;
        }
    }
}
