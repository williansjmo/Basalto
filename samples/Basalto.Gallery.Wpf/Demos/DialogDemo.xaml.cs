using System.Windows;
using System.Windows.Controls;

namespace Basalto.Gallery.Wpf.Demos;

/// <summary>
/// Demo del control <see cref="Basalto.Wpf.Controls.Dialog"/>.
/// </summary>
public partial class DialogDemo : UserControl
{
    public DialogDemo()
    {
        InitializeComponent();
    }

    private void OpenBasic_Click(object sender, RoutedEventArgs e)
    {
        BasicDialog.ShowDialog();
    }

    private void OpenClosable_Click(object sender, RoutedEventArgs e)
    {
        ClosableDialog.ShowDialog();
    }
}
