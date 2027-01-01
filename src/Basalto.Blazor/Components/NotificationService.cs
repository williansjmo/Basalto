using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// Screen corner where <see cref="NotificationHost"/> stacks floating toasts.
/// </summary>
public enum NotificationPosition
{
    /// <summary>Top-left corner of the viewport.</summary>
    TopLeft,

    /// <summary>Top-right corner of the viewport.</summary>
    TopRight,

    /// <summary>Bottom-left corner of the viewport.</summary>
    BottomLeft,

    /// <summary>Bottom-right corner of the viewport.</summary>
    BottomRight,
}

/// <summary>
/// Describes a floating toast to display through <see cref="NotificationService"/>.
/// </summary>
public sealed class NotificationMessage
{
    private static long _nextId;

    /// <summary>Initializes a new instance of the <see cref="NotificationMessage"/> class.</summary>
    public NotificationMessage()
    {
        Id = Interlocked.Increment(ref _nextId);
    }

    internal long Id { get; }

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
    public EventCallback<bool> OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label. When <see langword="null"/> or empty the button is hidden.</summary>
    public string? CancelText { get; set; }

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    public EventCallback<bool> OnCancel { get; set; }
}

/// <summary>
/// Displays floating <see cref="Notification"/> toasts stacked in a viewport corner.
/// Register it as a scoped service and render one <see cref="NotificationHost"/> in the layout.
/// </summary>
public sealed class NotificationService
{
    private readonly List<NotificationMessage> _messages = [];
    private NotificationPosition _position = NotificationPosition.TopRight;
    private int _toastWidth = 380;

    /// <summary>Raised when notifications are added, removed or the stack position changes.</summary>
    public event Action? Changed;

    /// <summary>Gets the active notifications in stacking order.</summary>
    public IReadOnlyList<NotificationMessage> Messages => _messages;

    /// <summary>Gets a value indicating whether any notification is currently visible.</summary>
    public bool HasNotifications => _messages.Count > 0;

    /// <summary>Gets or sets the corner where toasts are stacked. Defaults to <see cref="NotificationPosition.TopRight"/>.</summary>
    public NotificationPosition Position
    {
        get => _position;
        set
        {
            if (_position != value)
            {
                _position = value;
                Changed?.Invoke();
            }
        }
    }

    /// <summary>Gets or sets the width of each toast in CSS pixels. Defaults to 380 with a minimum of 240.</summary>
    public int ToastWidth
    {
        get => _toastWidth;
        set
        {
            int normalized = Math.Max(240, value);
            if (_toastWidth != normalized)
            {
                _toastWidth = normalized;
                Changed?.Invoke();
            }
        }
    }

    /// <summary>Shows a new floating toast and stacks it with the existing ones.</summary>
    /// <param name="message">Notification content and behavior.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="message"/> is null.</exception>
    public void Notify(NotificationMessage message)
    {
        ArgumentNullException.ThrowIfNull(message);
        _messages.Add(message);
        Changed?.Invoke();
    }

    /// <summary>Removes every visible toast.</summary>
    public void CloseAll()
    {
        if (_messages.Count == 0)
        {
            return;
        }

        _messages.Clear();
        Changed?.Invoke();
    }

    internal void Remove(NotificationMessage message)
    {
        if (_messages.Remove(message))
        {
            Changed?.Invoke();
        }
    }
}
