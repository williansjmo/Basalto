using System.Timers;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A notification toast with title, message, optional actions and Basalto theming.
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
        "Cerrar",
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
        propertyChanged: OnVisualPropertyChanged);

    private readonly Border _backdrop = new()
    {
        BackgroundColor = new Color(0, 0, 0, 0.5f),
        InputTransparent = true,
        IsVisible = false,
    };

    private readonly Border _container = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 14 },
        StrokeThickness = 1,
        Padding = new Thickness(16),
        BackgroundColor = Colors.Transparent,
        IsVisible = false,
    };

    private readonly VerticalStackLayout _layout = new() { Spacing = 12 };

    private readonly Label _titleLabel = new() { FontAttributes = FontAttributes.Bold, FontSize = 18 };
    private readonly Label _messageLabel = new() { FontSize = 14 };

    private readonly Microsoft.Maui.Controls.Button _closeButton = new() { Text = "✕", WidthRequest = 36, HeightRequest = 36 };
    private readonly Microsoft.Maui.Controls.Button _confirmButton = new() { WidthRequest = 100 };
    private readonly Microsoft.Maui.Controls.Button _cancelButton = new() { WidthRequest = 100 };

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
        _closeButton.Clicked += OnCloseClicked;
        _confirmButton.Clicked += OnConfirmClicked;
        _cancelButton.Clicked += OnCancelClicked;
        _autoDismissTimer.Elapsed += OnAutoDismissElapsed;

        var header = new Grid { ColumnSpacing = 8 };
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Star });
        header.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
        header.Add(_titleLabel, 0, 0);
        header.Add(_closeButton, 1, 0);

        var actions = new HorizontalStackLayout { Spacing = 8, HorizontalOptions = LayoutOptions.End };
        actions.Children.Add(_cancelButton);
        actions.Children.Add(_confirmButton);

        _layout.Children.Add(header);
        _layout.Children.Add(_messageLabel);
        _layout.Children.Add(actions);

        _container.Content = _layout;

        var root = new Grid { VerticalOptions = LayoutOptions.Center, HorizontalOptions = LayoutOptions.Center };
        root.Add(_backdrop, 0, 0);
        root.Add(_container, 0, 0);

        Content = root;

        ThemeHelper.Attach(this, ApplyTheme);
    }

    private void ApplyTheme()
    {
        bool open = IsOpen;
        _backdrop.IsVisible = open;
        _container.IsVisible = open;

        _container.BackgroundColor = ThemeColors.SurfaceRaised;
        _container.Stroke = new SolidColorBrush(ThemeColors.BorderControl);

        _titleLabel.Text = Title;
        _titleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        _titleLabel.TextColor = ThemeColors.OnSurfacePrimary;

        _messageLabel.Text = Message ?? string.Empty;
        _messageLabel.IsVisible = !string.IsNullOrEmpty(Message);
        _messageLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _closeButton.IsVisible = Closable;
        _closeButton.TextColor = ThemeColors.OnSurfaceSecondary;
        _closeButton.BackgroundColor = Colors.Transparent;

        _confirmButton.Text = ConfirmText ?? "Aceptar";
        _confirmButton.BackgroundColor = ThemeColors.AccentContainer;
        _confirmButton.TextColor = ThemeColors.AccentOnContainer;

        _cancelButton.Text = CancelText ?? "Cerrar";
        _cancelButton.BackgroundColor = Colors.Transparent;
        _cancelButton.TextColor = ThemeColors.OnSurfacePrimary;
        _cancelButton.BorderColor = ThemeColors.BorderControl;
        _cancelButton.BorderWidth = 1;
    }

    private static void OnIsOpenChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var notification = (Notification)bindable;
        notification.ApplyTheme();

        if ((bool)newValue!)
        {
            notification._autoDismissTimer.Interval = notification.Timeout;
            notification._autoDismissTimer.Start();
        }
        else
        {
            notification._autoDismissTimer.Stop();
            notification.IsOpenChanged?.Invoke(notification, false);
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Notification)bindable).ApplyTheme();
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
        _autoDismissTimer.Stop();
        IsOpen = false;
    }
}
