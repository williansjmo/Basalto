using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A notification toast with title, message, optional actions and Basalto styling.
/// </summary>
[TemplatePart(Name = "PART_CloseButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_ConfirmButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_CancelButton", Type = typeof(WpfButton))]
public class Notification : ContentControl
{
    static Notification()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Notification), new FrameworkPropertyMetadata(typeof(Notification)));
    }

    /// <summary>Identifies the <see cref="IsOpen"/> dependency property.</summary>
    public static readonly DependencyProperty IsOpenProperty =
        DependencyProperty.Register(nameof(IsOpen), typeof(bool), typeof(Notification),
            new FrameworkPropertyMetadata(false, OnIsOpenChanged));

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata(null));

    /// <summary>Identifies the <see cref="Message"/> dependency property.</summary>
    public static readonly DependencyProperty MessageProperty =
        DependencyProperty.Register(nameof(Message), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata(null));

    /// <summary>Identifies the <see cref="ConfirmText"/> dependency property.</summary>
    public static readonly DependencyProperty ConfirmTextProperty =
        DependencyProperty.Register(nameof(ConfirmText), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata("Aceptar"));

    /// <summary>Identifies the <see cref="CancelText"/> dependency property.</summary>
    public static readonly DependencyProperty CancelTextProperty =
        DependencyProperty.Register(nameof(CancelText), typeof(string), typeof(Notification),
            new FrameworkPropertyMetadata("Cerrar"));

    /// <summary>Identifies the <see cref="Closable"/> dependency property.</summary>
    public static readonly DependencyProperty ClosableProperty =
        DependencyProperty.Register(nameof(Closable), typeof(bool), typeof(Notification),
            new FrameworkPropertyMetadata(true));

    /// <summary>Identifies the <see cref="Timeout"/> dependency property.</summary>
    public static readonly DependencyProperty TimeoutProperty =
        DependencyProperty.Register(nameof(Timeout), typeof(int), typeof(Notification),
            new FrameworkPropertyMetadata(5000, OnTimeoutChanged));

    private readonly System.Timers.Timer _autoDismissTimer = new() { AutoReset = false };

    /// <summary>Gets or sets whether the notification is visible.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets the notification title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the notification message.</summary>
    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets or sets the confirm button label.</summary>
    public string? ConfirmText
    {
        get => (string?)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    /// <summary>Gets or sets the cancel button label.</summary>
    public string? CancelText
    {
        get => (string?)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    /// <summary>Gets or sets whether the notification can be dismissed.</summary>
    public bool Closable
    {
        get => (bool)GetValue(ClosableProperty);
        set => SetValue(ClosableProperty, value);
    }

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds.</summary>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Raised when the open state changes.</summary>
    public event EventHandler<bool>? IsOpenChanged;

    /// <summary>Raised when the confirm button is clicked.</summary>
    public event EventHandler<bool>? OnConfirm;

    /// <summary>Raised when the cancel button is clicked.</summary>
    public event EventHandler<bool>? OnCancel;

    /// <summary>Initializes a new instance of the <see cref="Notification"/> class.</summary>
    public Notification()
    {
        _autoDismissTimer.Elapsed += OnAutoDismissElapsed;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        if (GetTemplateChild("PART_CloseButton") is WpfButton closeButton)
        {
            closeButton.Click -= OnCloseClick;
            closeButton.Click += OnCloseClick;
        }

        if (GetTemplateChild("PART_ConfirmButton") is WpfButton confirmButton)
        {
            confirmButton.Click -= OnConfirmClick;
            confirmButton.Click += OnConfirmClick;
        }

        if (GetTemplateChild("PART_CancelButton") is WpfButton cancelButton)
        {
            cancelButton.Click -= OnCancelClick;
            cancelButton.Click += OnCancelClick;
        }
    }

    private static void OnIsOpenChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var notification = (Notification)d;
        notification.RestartAutoDismissTimer();
        notification.IsOpenChanged?.Invoke(notification, (bool)e.NewValue!);
    }

    private static void OnTimeoutChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        ((Notification)d).RestartAutoDismissTimer();
    }

    private void RestartAutoDismissTimer()
    {
        _autoDismissTimer.Stop();
        if (IsOpen && Timeout > 0)
        {
            _autoDismissTimer.Interval = Timeout;
            _autoDismissTimer.Start();
        }
    }

    private void OnCloseClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen || !Closable) return;
        IsOpen = false;
    }

    private void OnConfirmClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen) return;
        OnConfirm?.Invoke(this, true);
        IsOpen = false;
    }

    private void OnCancelClick(object sender, RoutedEventArgs e)
    {
        if (!IsOpen) return;
        OnCancel?.Invoke(this, false);
        IsOpen = false;
    }

    private void OnAutoDismissElapsed(object? sender, ElapsedEventArgs e)
    {
        _autoDismissTimer.Stop();
        Application.Current?.Dispatcher.Invoke(() => IsOpen = false);
    }
}
