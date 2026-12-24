using System.Windows;
using System.Windows.Controls;

namespace Basalto.Gallery.Wpf.Demos;

/// <summary>
/// Demo del control <see cref="Basalto.Wpf.Controls.Notification"/>.
/// </summary>
public partial class NotificationDemo : UserControl
{
    public NotificationDemo()
    {
        InitializeComponent();

        Toast.OnConfirm += (_, value) => StatusText.Text = $"Resultado: {value}";
        Toast.OnCancel += (_, value) => StatusText.Text = $"Resultado: {value}";
        Toast.IsOpenChanged += (_, _) => StatusText.Text = Toast.IsOpen ? "Notificación visible" : "Resultado: cerrada";
    }

    private void Show_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Resultado: ninguno";
        Toast.IsOpen = true;
    }
}
