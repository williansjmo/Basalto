using System.Timers;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A notification toast with severity styling, title, message, optional actions, auto-dismiss and Basalto theming.
/// </summary>
public class Notification : ContentView
{
    /// <summary>Identifies the <see cref="IsOpen"/> bindable property.</summary>
    public static readonly BindableProperty IsOpenProperty = BindableProperty.Create(
        nameof(IsOpen),
        typeof(bool),
        typeof(Notification),
        false,
        propertyChanged: OnIsOpenChanged);

    /// <summary>Identifies the <see cref="Severity"/> bindable property.</summary>
    public static readonly BindableProperty SeverityProperty = BindableProperty.Create(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(Notification),
        InfoBarSeverity.Informational,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(Notification),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Message"/> bindable property.</summary>
    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message),
        typeof(string),
        typeof(Notification),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ConfirmText"/> bindable property.</summary>
    public static readonly BindableProperty ConfirmTextProperty = BindableProperty.Create(
        nameof(ConfirmText),
        typeof(string),
        typeof(Notification),
        "Aceptar",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="CancelText"/> bindable property.</summary>
    public static readonly BindableProperty CancelTextProperty = BindableProperty.Create(
        nameof(CancelText),
        typeof(string),
        typeof(Notification),
        "Cancelar",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Closable"/> bindable property.</summary>
    public static readonly BindableProperty ClosableProperty = BindableProperty.Create(
        nameof(Closable),
        typeof(bool),
        typeof(Notification),
        true,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Timeout"/> bindable property.</summary>
    public static readonly BindableProperty TimeoutProperty = BindableProperty.Create(
        nameof(Timeout),
        typeof(int),
        typeof(Notification),
        5000,
        propertyChanged: OnTimeoutChanged);

    private readonly Border _card = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = 0,
        IsVisible = false,
    };

    private readonly Border _accent = new()
    {
        StrokeThickness = 0,
        WidthRequest = 4,
        StrokeShape = new RoundRectangle { CornerRadius = new CornerRadius(10, 0, 0, 10) },
    };

    private readonly Border _iconBadge = new()
    {
        StrokeThickness = 0,
        WidthRequest = 28,
        HeightRequest = 28,
        StrokeShape = new RoundRectangle { CornerRadius = 14 },
        VerticalOptions = LayoutOptions.Start,
        Margin = new Thickness(0, 0, 10, 0),
    };

    private readonly Label _iconLabel = new()
    {
        FontSize = 14,
        FontAttributes = FontAttributes.Bold,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center,
    };

    private readonly Label _titleLabel = new() { FontAttributes = FontAttributes.Bold, FontSize = 14 };
    private readonly Label _messageLabel = new() { FontSize = 14 };
    private readonly Button _closeButton = new()
    {
        Variant = ButtonVariant.Ghost,
        Size = ButtonSize.Small,
        Text = "\u2715",
        WidthRequest = 32,
        MinimumWidthRequest = 32,
        Padding = 0,
        VerticalOptions = LayoutOptions.Start,
    };
    private readonly Button _confirmButton = new()
    {
        Variant = ButtonVariant.Primary,
        Size = ButtonSize.Small,
        Text = "Aceptar",
        MinimumWidthRequest = 84,
        HeightRequest = 34,
    };
    private readonly Button _cancelButton = new()
    {
        Variant = ButtonVariant.Outline,
        Size = ButtonSize.Small,
        Text = "Cancelar",
        MinimumWidthRequest = 84,
        HeightRequest = 34,
    };

    private readonly HorizontalStackLayout _actions;
    private readonly System.Timers.Timer _autoDismissTimer = new() { AutoReset = false };
    private bool _pointerOver;
    private bool _released;

    /// <summary>Gets or sets whether the notification is visible.</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Gets or sets the notification severity, which controls the accent and icon.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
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

    /// <summary>Gets or sets the confirm button label. Set to <see langword="null"/> or empty to hide the button.</summary>
    public string? ConfirmText
    {
        get => (string?)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    /// <summary>Gets or sets the cancel button label. Set to <see langword="null"/> or empty to hide the button.</summary>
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

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of zero or less keeps the notification open.</summary>
    public int Timeout
    {
        get => (int)GetValue(TimeoutProperty);
        set => SetValue(TimeoutProperty, value);
    }

    /// <summary>Gets a value indicating whether at least one action button is visible.</summary>
    public bool HasActions => !string.IsNullOrEmpty(ConfirmText) || !string.IsNullOrEmpty(CancelText);

    /// <summary>Raised when the open state changes.</summary>
    public event EventHandler? IsOpenChanged;

    /// <summary>Raised when the confirm button is clicked.</summary>
    public event EventHandler<bool>? OnConfirm;

    /// <summary>Raised when the cancel button is clicked.</summary>
    public event EventHandler<bool>? OnCancel;

    /// <summary>Initializes a new instance of the <see cref="Notification"/> class.</summary>
    public Notification()
    {
        _closeButton.Clicked += OnCloseClicked;
        _confirmButton.Clicked += OnConfirmClicked;
        _cancelButton.Clicked += OnCancelClicked;
        _autoDismissTimer.Elapsed += OnAutoDismissElapsed;

        SemanticProperties.SetDescription(_closeButton, "Cerrar");

        _iconBadge.Content = _iconLabel;

        var heading = new VerticalStackLayout { Spacing = 4 };
        heading.Children.Add(_titleLabel);
        heading.Children.Add(_messageLabel);

        var header = new Grid
        {
            ColumnSpacing = 10,
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
        };
        header.Add(_iconBadge, 0, 0);
        header.Add(heading, 1, 0);
        header.Add(_closeButton, 2, 0);

        _actions = new HorizontalStackLayout
        {
            Spacing = 8,
            HorizontalOptions = LayoutOptions.End,
        };
        _actions.Children.Add(_cancelButton);
        _actions.Children.Add(_confirmButton);

        var content = new VerticalStackLayout
        {
            Spacing = 12,
            Padding = new Thickness(12, 14, 16, 14),
        };
        content.Children.Add(header);
        content.Children.Add(_actions);

        var grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(new GridLength(4)),
                new ColumnDefinition(GridLength.Star),
            },
        };
        grid.Add(_accent, 0, 0);
        grid.Add(content, 1, 0);

        _card.Content = grid;

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += OnPointerEntered;
        pointer.PointerExited += OnPointerExited;
        _card.GestureRecognizers.Add(pointer);

        Content = _card;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        (MauiColor container, MauiColor onContainer, MauiColor accent) = Severity switch
        {
            InfoBarSeverity.Success => (ThemeColors.SuccessContainer, ThemeColors.SuccessOnContainer, ThemeColors.SuccessDefault),
            InfoBarSeverity.Warning => (ThemeColors.WarningContainer, ThemeColors.WarningOnContainer, ThemeColors.WarningDefault),
            InfoBarSeverity.Error => (ThemeColors.DangerContainer, ThemeColors.DangerOnContainer, ThemeColors.DangerDefault),
            _ => (ThemeColors.InfoContainer, ThemeColors.InfoOnContainer, ThemeColors.InfoDefault),
        };

        _card.BackgroundColor = ThemeColors.SurfaceRaised;
        _card.Stroke = new SolidColorBrush(ThemeColors.BorderControl);
        _accent.BackgroundColor = accent;
        _iconBadge.BackgroundColor = container;
        _iconLabel.TextColor = onContainer;
        _iconLabel.Text = Severity switch
        {
            InfoBarSeverity.Success => "\u2713",
            InfoBarSeverity.Warning => "!",
            InfoBarSeverity.Error => "\u2715",
            _ => "\u2139",
        };

        _titleLabel.Text = Title;
        _titleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        _titleLabel.TextColor = ThemeColors.OnSurfacePrimary;

        _messageLabel.Text = Message ?? string.Empty;
        _messageLabel.IsVisible = !string.IsNullOrEmpty(Message);
        _messageLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _closeButton.IsVisible = Closable;

        bool showConfirm = !string.IsNullOrEmpty(ConfirmText);
        bool showCancel = !string.IsNullOrEmpty(CancelText);
        _confirmButton.Text = ConfirmText ?? string.Empty;
        _confirmButton.IsVisible = showConfirm;
        _cancelButton.Text = CancelText ?? string.Empty;
        _cancelButton.IsVisible = showCancel;
        _actions.IsVisible = showConfirm || showCancel;

        _card.IsVisible = IsOpen;

        string description = string.Join(". ", new[] { Title, Message }.Where(static value => !string.IsNullOrEmpty(value)));
        SemanticProperties.SetDescription(this, description);
    }

    private void StartTimer()
    {
        if (_released)
        {
            return;
        }

        _autoDismissTimer.Stop();
        if (!IsOpen || _pointerOver || Timeout <= 0)
        {
            return;
        }

        _autoDismissTimer.Interval = Timeout;
        _autoDismissTimer.Start();
    }

    /// <summary>
    /// Stops the auto-dismiss timer and releases its resources when the toast is removed.
    /// </summary>
    internal void Release()
    {
        if (_released)
        {
            return;
        }

        _released = true;
        _autoDismissTimer.Stop();
        _autoDismissTimer.Elapsed -= OnAutoDismissElapsed;
        _autoDismissTimer.Dispose();
    }

    private void StopTimer() => _autoDismissTimer.Stop();

    private void OnPointerEntered(object? sender, PointerEventArgs e)
    {
        _pointerOver = true;
        StopTimer();
    }

    private void OnPointerExited(object? sender, PointerEventArgs e)
    {
        _pointerOver = false;
        StartTimer();
    }

    private void OnCloseClicked(object? sender, EventArgs e)
    {
        if (!IsOpen || !Closable) return;
        IsOpen = false;
    }

    private void OnConfirmClicked(object? sender, EventArgs e)
    {
        if (!IsOpen) return;
        OnConfirm?.Invoke(this, true);
        IsOpen = false;
    }

    private void OnCancelClicked(object? sender, EventArgs e)
    {
        if (!IsOpen) return;
        OnCancel?.Invoke(this, false);
        IsOpen = false;
    }

    private void OnAutoDismissElapsed(object? sender, ElapsedEventArgs e)
    {
        if (_released)
        {
            return;
        }

        _autoDismissTimer.Stop();
        void Dismiss()
        {
            if (!_pointerOver)
            {
                IsOpen = false;
            }
        }

        if (Dispatcher is { } dispatcher && dispatcher.IsDispatchRequired)
        {
            dispatcher.Dispatch(Dismiss);
        }
        else
        {
            Dismiss();
        }
    }

    private static void OnIsOpenChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var notification = (Notification)bindable;
        bool open = (bool)newValue!;
        if (open)
        {
            notification._pointerOver = false;
            notification.StartTimer();
        }
        else
        {
            notification.StopTimer();
        }

        notification.ApplyTheme();
        notification.IsOpenChanged?.Invoke(notification, EventArgs.Empty);
    }

    private static void OnTimeoutChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var notification = (Notification)bindable;
        if (notification.IsOpen)
        {
            notification.StartTimer();
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Notification)bindable).ApplyTheme();
    }
}
