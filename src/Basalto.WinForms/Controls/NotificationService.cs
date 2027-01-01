using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// Screen corner where <see cref="NotificationService"/> stacks floating toasts.
/// </summary>
public enum NotificationPosition
{
    /// <summary>Top-left corner of the owner form.</summary>
    TopLeft,

    /// <summary>Top-right corner of the owner form.</summary>
    TopRight,

    /// <summary>Bottom-left corner of the owner form.</summary>
    BottomLeft,

    /// <summary>Bottom-right corner of the owner form.</summary>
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

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of 0 or less keeps the toast open.</summary>
    public int Timeout { get; set; } = 5000;

    /// <summary>Gets or sets whether the toast can be dismissed with the close button.</summary>
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets the confirm button label. When <see langword="null"/> or empty the button is hidden.</summary>
    public string? ConfirmText { get; set; }

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventHandler<bool>? OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label. When <see langword="null"/> or empty the button is hidden.</summary>
    public string? CancelText { get; set; }

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventHandler<bool>? OnCancel { get; set; }
}

/// <summary>
/// Displays floating <see cref="Notification"/> toasts stacked in a corner of an owner form.
/// </summary>
public sealed class NotificationService : IDisposable
{
    private const int Margin = 16;
    private const int Gap = 12;

    private readonly Form _owner;
    private readonly List<Notification> _toasts = [];
    private NotificationHost? _host;
    private NotificationPosition _position = NotificationPosition.TopRight;
    private int _toastWidth = 380;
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
                PositionHost();
            }
        }
    }

    /// <summary>Gets or sets the width of each toast in pixels. Defaults to 380.</summary>
    public int ToastWidth
    {
        get => _toastWidth;
        set
        {
            int normalized = Math.Max(240, value);
            if (_toastWidth != normalized)
            {
                _toastWidth = normalized;
                LayoutToasts();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="NotificationService"/> class attached to an owner form.</summary>
    /// <param name="owner">Form that hosts the floating toasts.</param>
    public NotificationService(Form owner)
    {
        ArgumentNullException.ThrowIfNull(owner);
        _owner = owner;
        _owner.Resize += HandleOwnerResize;
        _owner.Disposed += HandleOwnerDisposed;
    }

    /// <summary>Shows a new floating toast and stacks it with the existing ones.</summary>
    /// <param name="message">Notification content and behavior.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    /// <exception cref="ObjectDisposedException">Thrown when the service or owner form has been disposed.</exception>
    public void Notify(NotificationMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        ObjectDisposedException.ThrowIf(_disposed, this);
        if (_owner.IsDisposed)
        {
            throw new ObjectDisposedException(nameof(Form));
        }

        EnsureHost();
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
            OnConfirm = message.OnConfirm,
            OnCancel = message.OnCancel,
        };
        toast.IsOpenChanged += HandleToastClosed;
        _toasts.Add(toast);
        _host!.Controls.Add(toast);
        toast.IsOpen = true;
        LayoutToasts();
        if (!_owner.IsDisposed)
        {
            _host.BringToFront();
        }
    }

    /// <summary>Closes and disposes every visible toast.</summary>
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
            _host?.Controls.Remove(toast);
            toast.Dispose();
        }

        LayoutToasts();
    }

    private void EnsureHost()
    {
        if (!_owner.IsHandleCreated)
        {
            _ = _owner.Handle;
        }

        if (_host is null)
        {
            _host = new NotificationHost();
            _owner.Controls.Add(_host);
            _host.BringToFront();
        }
    }

    private void HandleOwnerResize(object? sender, EventArgs e) => PositionHost();

    private void HandleOwnerDisposed(object? sender, EventArgs e) => Dispose();

    private void HandleToastClosed(object? sender, EventArgs e)
    {
        if (sender is not Notification toast || toast.IsOpen)
        {
            return;
        }

        if (_host is not null && _host.IsHandleCreated && !_host.IsDisposed)
        {
            _host.BeginInvoke(new Action(() => RemoveToast(toast)));
        }
        else
        {
            RemoveToast(toast);
        }
    }

    private void RemoveToast(Notification toast)
    {
        if (!_toasts.Remove(toast))
        {
            return;
        }

        toast.IsOpenChanged -= HandleToastClosed;
        _host?.Controls.Remove(toast);
        toast.Dispose();
        LayoutToasts();
    }

    private void LayoutToasts()
    {
        if (_host is null || _host.IsDisposed)
        {
            return;
        }

        int y = 0;
        foreach (Notification toast in _toasts)
        {
            toast.Width = _toastWidth;
            toast.Location = new Point(0, y);
            y += toast.Height + Gap;
        }

        int totalHeight = _toasts.Count == 0 ? 0 : y - Gap;
        _host.Size = new Size(_toastWidth, totalHeight);
        _host.Visible = _toasts.Count > 0;

        Region? oldRegion = _host.Region;
        if (_toasts.Count == 0)
        {
            _host.Region = null;
        }
        else
        {
            var region = new Region();
            region.MakeEmpty();
            foreach (Notification toast in _toasts)
            {
                region.Union(new Rectangle(toast.Left, toast.Top, toast.Width, toast.Height));
            }

            _host.Region = region;
        }

        oldRegion?.Dispose();
        PositionHost();
    }

    private void PositionHost()
    {
        if (_host is null || _host.IsDisposed || _owner.IsDisposed)
        {
            return;
        }

        Rectangle area = _owner.ClientRectangle;
        int x = _position is NotificationPosition.TopLeft or NotificationPosition.BottomLeft
            ? Margin
            : area.Width - _host.Width - Margin;
        int y = _position is NotificationPosition.TopLeft or NotificationPosition.TopRight
            ? Margin
            : area.Height - _host.Height - Margin;
        _host.Location = new Point(Math.Max(0, x), Math.Max(0, y));
    }

    /// <inheritdoc />
    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _owner.Resize -= HandleOwnerResize;
        _owner.Disposed -= HandleOwnerDisposed;

        var list = new List<Notification>(_toasts);
        _toasts.Clear();
        foreach (Notification toast in list)
        {
            toast.IsOpenChanged -= HandleToastClosed;
            _host?.Controls.Remove(toast);
            toast.Dispose();
        }

        _host?.Dispose();
        _host = null;
        GC.SuppressFinalize(this);
    }

    private sealed class NotificationHost : Control
    {
        public NotificationHost()
        {
            SetStyle(
                ControlStyles.UserPaint
                | ControlStyles.AllPaintingInWmPaint
                | ControlStyles.OptimizedDoubleBuffer
                | ControlStyles.SupportsTransparentBackColor,
                true);
            BackColor = Color.Transparent;
            TabStop = false;
        }
    }
}
