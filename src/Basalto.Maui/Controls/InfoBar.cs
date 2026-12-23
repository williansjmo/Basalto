using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled info bar for inline messaging with severity levels and optional dismissal.
/// </summary>
public class InfoBar : ContentView
{
    /// <summary>Identifies the <see cref="Severity"/> bindable property.</summary>
    public static readonly BindableProperty SeverityProperty = BindableProperty.Create(
        nameof(Severity),
        typeof(InfoBarSeverity),
        typeof(InfoBar),
        InfoBarSeverity.Informational,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(InfoBar),
        null,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="Message"/> bindable property.</summary>
    public static readonly BindableProperty MessageProperty = BindableProperty.Create(
        nameof(Message),
        typeof(string),
        typeof(InfoBar),
        null,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="IsDismissible"/> bindable property.</summary>
    public static readonly BindableProperty IsDismissibleProperty = BindableProperty.Create(
        nameof(IsDismissible),
        typeof(bool),
        typeof(InfoBar),
        false,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="IsOpen"/> bindable property.</summary>
    public static readonly BindableProperty IsOpenProperty = BindableProperty.Create(
        nameof(IsOpen),
        typeof(bool),
        typeof(InfoBar),
        true,
        BindingMode.TwoWay,
        propertyChanged: OnContentChanged);

    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(12),
    };

    private readonly Label _titleLabel = new() { FontAttributes = FontAttributes.Bold, FontSize = 14 };
    private readonly Label _messageLabel = new() { FontSize = 13 };
    private readonly Button _dismissButton = new()
    {
        Variant = ButtonVariant.Ghost,
        Size = ButtonSize.Small,
        Text = "\u2715",
        VerticalOptions = LayoutOptions.Center,
        HorizontalOptions = LayoutOptions.End,
    };
    private readonly Grid _grid;

    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar()
    {
        _dismissButton.Clicked += OnDismissClicked;
        SemanticProperties.SetDescription(_dismissButton, "Dismiss");

        var textLayout = new VerticalStackLayout { Spacing = 4 };
        textLayout.Children.Add(_titleLabel);
        textLayout.Children.Add(_messageLabel);

        _grid = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
        };
        _grid.Add(textLayout, 0, 0);
        _grid.Add(_dismissButton, 1, 0);

        _border.Content = _grid;
        Content = _border;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the severity level.</summary>
    public InfoBarSeverity Severity
    {
        get => (InfoBarSeverity)GetValue(SeverityProperty);
        set => SetValue(SeverityProperty, value);
    }

    /// <summary>Gets or sets the title text.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the message text.</summary>
    public string? Message
    {
        get => (string?)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    /// <summary>Gets or sets whether the info bar can be dismissed.</summary>
    public bool IsDismissible
    {
        get => (bool)GetValue(IsDismissibleProperty);
        set => SetValue(IsDismissibleProperty, value);
    }

    /// <summary>Gets or sets whether the info bar is open (visible).</summary>
    public bool IsOpen
    {
        get => (bool)GetValue(IsOpenProperty);
        set => SetValue(IsOpenProperty, value);
    }

    /// <summary>Occurs when the info bar is dismissed by the user.</summary>
    public event EventHandler? Dismissed;

    private void ApplyTheme()
    {
        (MauiColor background, MauiColor foreground, MauiColor accent) = Severity switch
        {
            InfoBarSeverity.Success => (ThemeColors.SuccessContainer, ThemeColors.SuccessOnContainer, ThemeColors.SuccessDefault),
            InfoBarSeverity.Warning => (ThemeColors.WarningContainer, ThemeColors.WarningOnContainer, ThemeColors.WarningDefault),
            InfoBarSeverity.Error => (ThemeColors.DangerContainer, ThemeColors.DangerOnContainer, ThemeColors.DangerDefault),
            _ => (ThemeColors.InfoContainer, ThemeColors.InfoOnContainer, ThemeColors.InfoDefault),
        };

        _border.BackgroundColor = background;
        _border.Stroke = new SolidColorBrush(accent);

        _titleLabel.Text = Title;
        _titleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        _titleLabel.TextColor = foreground;
        _messageLabel.Text = Message;
        _messageLabel.IsVisible = !string.IsNullOrEmpty(Message);
        _messageLabel.TextColor = foreground;
        _dismissButton.TextColor = foreground;
        _dismissButton.IsVisible = IsDismissible;
        _grid.ColumnSpacing = IsDismissible ? 8 : 0;
        IsVisible = IsOpen;

        string description = string.Join(". ", new[] { Title, Message }.Where(static value => !string.IsNullOrEmpty(value)));
        SemanticProperties.SetDescription(this, description);
    }

    private void OnDismissClicked(object? sender, EventArgs e)
    {
        IsOpen = false;
        Dismissed?.Invoke(this, EventArgs.Empty);
    }

    private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((InfoBar)bindable).ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((InfoBar)bindable).ApplyTheme();
    }
}
