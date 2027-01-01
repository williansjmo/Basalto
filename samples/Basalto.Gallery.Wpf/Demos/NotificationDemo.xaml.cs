using System.Windows;
using System.Windows.Controls;
using Basalto.Core.Controls;
using Basalto.Wpf.Controls;

namespace Basalto.Gallery.Wpf.Demos;

/// <summary>
/// Demo del control <see cref="Basalto.Wpf.Controls.Notification"/>.
/// </summary>
public partial class NotificationDemo : UserControl
{
    private NotificationService? _service;

    public NotificationDemo()
    {
        InitializeComponent();
        Loaded += HandleLoaded;
        Unloaded += HandleUnloaded;
    }

    private void HandleLoaded(object sender, RoutedEventArgs e)
    {
        EnsureService();
    }

    private void HandleUnloaded(object sender, RoutedEventArgs e)
    {
        _service?.Dispose();
        _service = null;
    }

    private NotificationService? EnsureService()
    {
        if (_service is null && Window.GetWindow(this) is Window window)
        {
            _service = new NotificationService(window);
        }

        return _service;
    }

    private void ShowSuccess_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Resultado: ninguno";
        EnsureService()?.Notify(new NotificationMessage
        {
            Title = "Operación completada",
            Message = "La operación se ha completado con éxito.",
            Severity = InfoBarSeverity.Success,
            Timeout = 5000,
        });
    }

    private void ShowError_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Resultado: ninguno";
        EnsureService()?.Notify(new NotificationMessage
        {
            Title = "Error",
            Message = "No se pudo completar la operación. Inténtalo de nuevo.",
            Severity = InfoBarSeverity.Error,
            Timeout = 5000,
        });
    }

    private void ShowWarning_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Resultado: ninguno";
        EnsureService()?.Notify(new NotificationMessage
        {
            Title = "Atención",
            Message = "Quedan pocos créditos disponibles en tu plan.",
            Severity = InfoBarSeverity.Warning,
            Timeout = 5000,
        });
    }

    private void ShowAction_Click(object sender, RoutedEventArgs e)
    {
        StatusText.Text = "Resultado: ninguno";
        EnsureService()?.Notify(new NotificationMessage
        {
            Title = "Cambios sin guardar",
            Message = "¿Quieres guardar los cambios antes de salir?",
            Severity = InfoBarSeverity.Informational,
            Timeout = 0,
            ConfirmText = "Guardar",
            CancelText = "Descartar",
            OnConfirm = (_, value) => StatusText.Text = $"Resultado: {(value ? "Confirmado" : "Cancelado")}",
            OnCancel = (_, value) => StatusText.Text = $"Resultado: {(value ? "Confirmado" : "Cancelado")}",
        });
    }
}
