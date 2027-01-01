using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// Screen corner where <see cref="NotificationService"/> stacks floating toasts.
/// </summary>
public enum NotificationPosition
{
    /// <summary>Top-left corner of the owner window.</summary>
    TopLeft,

    /// <summary>Top-right corner of the owner window.</summary>
    TopRight,

    /// <summary>Bottom-left corner of the owner window.</summary>
    BottomLeft,

    /// <summary>Bottom-right corner of the owner window.</summary>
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
/// Displays floating <see cref="Notification"/> toasts stacked in a corner of an owner window.
/// </summary>
public sealed class NotificationService : IDisposable
{
    private const double CornerMargin = 16;

    private readonly Window _owner;
    private readonly StackPanel _panel = new() { Orientation = Orientation.Vertical };
    private readonly List<Notification> _toasts = [];
    private AdornerLayer? _layer;
    private NotificationAdorner? _adorner;
    private UIElement? _adornedElement;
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
                InvalidateLayout();
            }
        }
    }

    /// <summary>Gets or sets the width of each toast in device-independent pixels. Defaults to 380.</summary>
    public double ToastWidth
    {
        get => _toastWidth;
        set
        {
            double normalized = Math.Max(240, value);
            if (Math.Abs(_toastWidth - normalized) > 0.01)
            {
                _toastWidth = normalized;
                foreach (Notification toast in _toasts)
                {
                    toast.Width = _toastWidth;
                }

                InvalidateLayout();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="NotificationService"/> class attached to an owner window.</summary>
    /// <param name="owner">Window that hosts the floating toasts.</param>
    public NotificationService(Window owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        _owner = owner;
        _owner.Loaded += HandleOwnerLoaded;
        _owner.SizeChanged += HandleOwnerSizeChanged;
        _owner.Closed += HandleOwnerClosed;
    }

    /// <summary>Shows a new floating toast and stacks it with the existing ones.</summary>
    /// <param name="message">Notification content and behavior.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the service has been disposed.</exception>
    public void Notify(NotificationMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ObjectDisposedException.ThrowIf(_disposed, this);

        var toast = new Notification
        {
            Width = _toastWidth,
            Title = message.Title,
            Message = message.Message,
            Severity = message.Severity,
            Timeout = message.Timeout,
            Closable = message.Closable,
            ConfirmText = message.ConfirmText,
            CancelText = message.CancelText,
        };
        toast.OnConfirm += message.OnConfirm;
        toast.OnCancel += message.OnCancel;
        toast.IsOpenChanged += HandleToastClosed;
        _toasts.Add(toast);
        _panel.Children.Add(toast);
        UpdateSpacing();
        EnsureAdorner();
        toast.IsOpen = true;
        InvalidateLayout();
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
            _panel.Children.Remove(toast);
            toast.Release();
        }

        UpdateSpacing();
        InvalidateLayout();
    }

    private void EnsureAdorner()
    {
        if (_adorner is not null || _disposed)
        {
            return;
        }

        UIElement adorned = _owner.Content as UIElement ?? _owner;
        AdornerLayer? layer = AdornerLayer.GetAdornerLayer(adorned)
            ?? FindAdornerLayer(_owner);
        if (layer is null)
        {
            return;
        }

        _layer = layer;
        _adornedElement = adorned;
        _adorner = new NotificationAdorner(
            adorned,
            _panel,
            () => _position,
            () => _toastWidth);
        _layer.Add(_adorner);
    }

    private static AdornerLayer? FindAdornerLayer(Visual visual)
    {
        int count = VisualTreeHelper.GetChildrenCount(visual);
        for (int i = 0; i < count; i++)
        {
            if (VisualTreeHelper.GetChild(visual, i) is not Visual child)
            {
                continue;
            }

            if (child is AdornerDecorator decorator)
            {
                AdornerLayer? layer = AdornerLayer.GetAdornerLayer(decorator);
                if (layer is not null)
                {
                    return layer;
                }
            }

            AdornerLayer? nested = FindAdornerLayer(child);
            if (nested is not null)
            {
                return nested;
            }
        }

        return null;
    }

    private void HandleOwnerLoaded(object sender, RoutedEventArgs e)
    {
        EnsureAdorner();
        InvalidateLayout();
    }

    private void HandleOwnerSizeChanged(object sender, SizeChangedEventArgs e) => InvalidateLayout();

    private void HandleOwnerClosed(object? sender, EventArgs e) => Dispose();

    private void HandleToastClosed(object? sender, EventArgs e)
    {
        if (sender is not Notification toast || toast.IsOpen)
        {
            return;
        }

        if (_owner.Dispatcher.CheckAccess())
        {
            RemoveToast(toast);
        }
        else
        {
            _owner.Dispatcher.BeginInvoke(() => RemoveToast(toast));
        }
    }

    private void RemoveToast(Notification toast)
    {
        if (!_toasts.Remove(toast))
        {
            return;
        }

        toast.IsOpenChanged -= HandleToastClosed;
        _panel.Children.Remove(toast);
        toast.IsOpen = false;
        toast.Release();
        UpdateSpacing();
        InvalidateLayout();
    }

    private void UpdateSpacing()
    {
        for (int i = 0; i < _panel.Children.Count; i++)
        {
            if (_panel.Children[i] is FrameworkElement element)
            {
                element.Margin = i < _panel.Children.Count - 1
                    ? new Thickness(0, 0, 0, 12)
                    : new Thickness(0);
            }
        }
    }

    private void InvalidateLayout()
    {
        if (_adorner is null)
        {
            return;
        }

        _adorner.InvalidateMeasure();
        if (_adornedElement is not null)
        {
            _layer?.Update(_adornedElement);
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
        _owner.Loaded -= HandleOwnerLoaded;
        _owner.SizeChanged -= HandleOwnerSizeChanged;
        _owner.Closed -= HandleOwnerClosed;

        foreach (Notification toast in _toasts)
        {
            toast.IsOpenChanged -= HandleToastClosed;
            toast.IsOpen = false;
            toast.Release();
        }

        _toasts.Clear();
        _panel.Children.Clear();

        if (_adorner is not null)
        {
            _layer?.Remove(_adorner);
            _adorner = null;
        }

        _layer = null;
        _adornedElement = null;
        GC.SuppressFinalize(this);
    }

    private sealed class NotificationAdorner : Adorner
    {
        private readonly StackPanel _panel;
        private readonly VisualCollection _visuals;
        private readonly Func<NotificationPosition> _position;
        private readonly Func<double> _toastWidth;
        private Rect _panelBounds;

        public NotificationAdorner(
            UIElement adornedElement,
            StackPanel panel,
            Func<NotificationPosition> position,
            Func<double> toastWidth)
            : base(adornedElement)
        {
            _panel = panel;
            _position = position;
            _toastWidth = toastWidth;
            _visuals = new VisualCollection(this) { panel };
        }

        protected override int VisualChildrenCount => _visuals.Count;

        protected override Visual GetVisualChild(int index) => _visuals[index];

        protected override Size MeasureOverride(Size constraint)
        {
            Size adorned = AdornedElement.RenderSize;
            double availableHeight = Math.Max(0, adorned.Height - (CornerMargin * 2));
            _panel.Measure(new Size(_toastWidth(), availableHeight));
            return adorned;
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double width = _toastWidth();
            double height = _panel.DesiredSize.Height;
            NotificationPosition position = _position();
            double x = position is NotificationPosition.TopLeft or NotificationPosition.BottomLeft
                ? CornerMargin
                : Math.Max(0, finalSize.Width - width - CornerMargin);
            double y = position is NotificationPosition.TopLeft or NotificationPosition.TopRight
                ? CornerMargin
                : Math.Max(0, finalSize.Height - height - CornerMargin);
            _panelBounds = new Rect(x, y, width, height);
            _panel.Arrange(_panelBounds);
            return finalSize;
        }

        protected override HitTestResult? HitTestCore(PointHitTestParameters hitTestParameters)
        {
            return _panelBounds.Contains(hitTestParameters.HitPoint)
                ? base.HitTestCore(hitTestParameters)
                : null;
        }
    }
}
