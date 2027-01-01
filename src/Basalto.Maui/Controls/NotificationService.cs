using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// Screen corner where <see cref="NotificationService"/> stacks floating toasts.
/// </summary>
public enum NotificationPosition
{
    /// <summary>Top-left corner of the page.</summary>
    TopLeft,

    /// <summary>Top-right corner of the page.</summary>
    TopRight,

    /// <summary>Bottom-left corner of the page.</summary>
    BottomLeft,

    /// <summary>Bottom-right corner of the page.</summary>
    BottomRight,
}

/// <summary>
/// Describes a floating toast to display through <see cref="NotificationService"/>.
/// </summary>
public sealed class NotificationMessage
{
    /// <summary>Gets or sets the notification title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the notification message body.</summary>
    public string? Message { get; set; }

    /// <summary>Gets or sets the severity that controls the accent and icon. Defaults to <see cref="InfoBarSeverity.Informational"/>.</summary>
    public InfoBarSeverity Severity { get; set; } = InfoBarSeverity.Informational;

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of zero or less keeps the toast open.</summary>
    public int Timeout { get; set; } = 5000;

    /// <summary>Gets or sets whether the toast can be dismissed with the close button.</summary>
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets the confirm button label. When <see langword="null"/> or empty the button is hidden.</summary>
    public string? ConfirmText { get; set; }

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    public EventHandler<bool>? OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label. When <see langword="null"/> or empty the button is hidden.</summary>
    public string? CancelText { get; set; }

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    public EventHandler<bool>? OnCancel { get; set; }
}

/// <summary>
/// Displays floating <see cref="Notification"/> toasts stacked in a corner of a page.
/// </summary>
public sealed class NotificationService : IDisposable
{
    private const double CornerMargin = 16;

    private readonly ContentPage _page;
    private readonly List<Notification> _toasts = [];
    private Grid? _overlay;
    private VerticalStackLayout? _host;
    private View? _originalContent;
    private NotificationPosition _position = NotificationPosition.TopRight;
    private double _toastWidth = 380;
    private bool _disposed;

    /// <summary>Gets or sets the corner where toasts are stacked. Defaults to <see cref="NotificationPosition.TopRight"/>.</summary>
    public NotificationPosition Position
    {
        get => _position;
        set
        {
            if (_position != value)
            {
                _position = value;
                UpdateHostLayout();
            }
        }
    }

    /// <summary>Gets or sets the width of each toast in device-independent units. Defaults to 380.</summary>
    public double ToastWidth
    {
        get => _toastWidth;
        set
        {
            double normalized = Math.Max(240, value);
            if (Math.Abs(_toastWidth - normalized) > 0.01)
            {
                _toastWidth = normalized;
                UpdateHostLayout();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="NotificationService"/> class attached to a page.</summary>
    /// <param name="page">Page that hosts the floating toasts.</param>
    public NotificationService(ContentPage page)
    {
        ArgumentNullException.ThrowIfNull(page);
        _page = page;
    }

    /// <summary>Shows a new floating toast and stacks it with the existing ones.</summary>
    /// <param name="message">Notification content and behavior.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the service has been disposed.</exception>
    public void Notify(NotificationMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ObjectDisposedException.ThrowIf(_disposed, this);

        if (_page.Dispatcher is { IsDispatchRequired: true } dispatcher)
        {
            dispatcher.Dispatch(() => Notify(message));
            return;
        }

        EnsureHost();

        var toast = new Notification
        {
            Title = message.Title,
            Message = message.Message,
            Severity = message.Severity,
            Timeout = message.Timeout,
            Closable = message.Closable,
            ConfirmText = message.ConfirmText,
            CancelText = message.CancelText,
            HorizontalOptions = LayoutOptions.Fill,
        };
        toast.OnConfirm += message.OnConfirm;
        toast.OnCancel += message.OnCancel;
        toast.IsOpenChanged += HandleToastClosed;
        _toasts.Add(toast);
        _host!.Children.Add(toast);
        toast.IsOpen = true;
    }

    /// <summary>Closes every visible toast.</summary>
    public void CloseAll()
    {
        if (_disposed || _toasts.Count == 0)
        {
            return;
        }

        var list = new List<Notification>(_toasts);
        _toasts.Clear();
        foreach (Notification toast in list)
        {
            toast.IsOpenChanged -= HandleToastClosed;
            toast.IsOpen = false;
            _host?.Children.Remove(toast);
            toast.Release();
        }
    }

    private void EnsureHost()
    {
        if (_host is not null)
        {
            return;
        }

        _originalContent = _page.Content;
        _page.Content = null;

        _overlay = new Grid();
        if (_originalContent is not null)
        {
            _overlay.Children.Add(_originalContent);
        }

        _host = new VerticalStackLayout
        {
            Spacing = 12,
            InputTransparent = true,
            CascadeInputTransparent = false,
        };
        _overlay.Children.Add(_host);
        _page.Content = _overlay;
        UpdateHostLayout();
    }

    private void UpdateHostLayout()
    {
        if (_host is null)
        {
            return;
        }

        _host.WidthRequest = _toastWidth;
        _host.MaximumWidthRequest = _toastWidth;
        _host.Margin = new Thickness(CornerMargin);
        _host.HorizontalOptions = _position is NotificationPosition.TopLeft or NotificationPosition.BottomLeft
            ? LayoutOptions.Start
            : LayoutOptions.End;
        _host.VerticalOptions = _position is NotificationPosition.TopLeft or NotificationPosition.TopRight
            ? LayoutOptions.Start
            : LayoutOptions.End;
    }

    private void HandleToastClosed(object? sender, EventArgs e)
    {
        if (sender is not Notification toast || toast.IsOpen)
        {
            return;
        }

        void RemoveToast()
        {
            if (!_toasts.Remove(toast))
            {
                return;
            }

            toast.IsOpenChanged -= HandleToastClosed;
            _host?.Children.Remove(toast);
            toast.Release();
        }

        if (_page.Dispatcher is { IsDispatchRequired: true } dispatcher)
        {
            dispatcher.Dispatch(RemoveToast);
        }
        else
        {
            RemoveToast();
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        foreach (Notification toast in _toasts)
        {
            toast.IsOpenChanged -= HandleToastClosed;
            toast.IsOpen = false;
            toast.Release();
        }

        _toasts.Clear();
        _host?.Children.Clear();

        if (_overlay is not null && ReferenceEquals(_page.Content, _overlay))
        {
            _page.Content = null;
            if (_originalContent is not null)
            {
                _page.Content = _originalContent;
            }
        }

        _overlay = null;
        _host = null;
        _originalContent = null;
        GC.SuppressFinalize(this);
    }
}
