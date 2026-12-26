using System.Windows;
using System.Windows.Controls;
using Basalto.Wpf.Controls;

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
        var dialog = new Dialog
        {
            Title = "Confirmar acción",
            ConfirmText = "Aceptar",
            CancelText = "Cancelar",
            Content = "¿Está seguro de que desea realizar esta acción?",
        };

        ShowDialog(dialog, BasicResult);
    }

    private void OpenClosable_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Dialog
        {
            Title = "Diálogo cerrarable",
            Closable = true,
            Content = "Puede cerrar este diálogo pulsando Escape.",
        };

        ShowDialog(dialog, ClosableResult);
    }

    private void ShowDialog(Dialog dialog, TextBlock resultText)
    {
        dialog.Owner = Window.GetWindow(this);
        bool? result = dialog.ShowDialog();
        resultText.Text = result.HasValue ? $"Resultado: {result}" : "Resultado: ninguno";
    }
}
