using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled card container with a header, body area and optional footer text.
/// </summary>
[ContentProperty(nameof(Body))]
public class Card : ContentView
{
    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(Card),
        null,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="Footer"/> bindable property.</summary>
    public static readonly BindableProperty FooterProperty = BindableProperty.Create(
        nameof(Footer),
        typeof(string),
        typeof(Card),
        null,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="IsElevated"/> bindable property.</summary>
    public static readonly BindableProperty IsElevatedProperty = BindableProperty.Create(
        nameof(IsElevated),
        typeof(bool),
        typeof(Card),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 14 },
        StrokeThickness = 1,
        Padding = 16,
    };

    private readonly VerticalStackLayout _layout = new() { Spacing = 8 };
    private readonly Label _titleLabel = new() { FontAttributes = FontAttributes.Bold, FontSize = 16 };
    private readonly ContentView _bodyHost = new();
    private readonly Label _footerLabel = new() { FontSize = 12 };

    /// <summary>Initializes a new instance of the <see cref="Card"/> class.</summary>
    public Card()
    {
        _layout.Children.Add(_titleLabel);
        _layout.Children.Add(_bodyHost);
        _layout.Children.Add(_footerLabel);
        _border.Content = _layout;
        Content = _border;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the card title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the optional footer text.</summary>
    public string? Footer
    {
        get => (string?)GetValue(FooterProperty);
        set => SetValue(FooterProperty, value);
    }

    /// <summary>Gets or sets whether the card is elevated with a shadow.</summary>
    public bool IsElevated
    {
        get => (bool)GetValue(IsElevatedProperty);
        set => SetValue(IsElevatedProperty, value);
    }

    /// <summary>Gets or sets the body content of the card.</summary>
    public View? Body
    {
        get => _bodyHost.Content;
        set => _bodyHost.Content = value;
    }

    private void ApplyTheme()
    {
        bool enabled = IsEnabled;
        _border.BackgroundColor = enabled ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        _border.Stroke = new SolidColorBrush(ThemeColors.BorderHairline);
        _titleLabel.Text = Title;
        _titleLabel.IsVisible = !string.IsNullOrEmpty(Title);
        _titleLabel.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;
        _footerLabel.Text = Footer;
        _footerLabel.IsVisible = !string.IsNullOrEmpty(Footer);
        _footerLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;
        _border.Shadow = IsElevated && enabled
            ? new Shadow
            {
                Brush = new SolidColorBrush(ThemeColors.OnSurfaceDisabled.WithAlpha(0.15f)),
                Offset = new Point(0, 2),
                Radius = 10,
                Opacity = 0.2f,
            }
            : null!;

        if (!string.IsNullOrEmpty(Title))
        {
            SemanticProperties.SetDescription(this, string.IsNullOrEmpty(Footer) ? Title : $"{Title}. {Footer}");
        }
    }

    private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Card)bindable).ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Card)bindable).ApplyTheme();
    }
}
