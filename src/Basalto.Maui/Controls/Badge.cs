using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled badge for status indicators, notifications and counts.
/// </summary>
public class Badge : ContentView
{
    /// <summary>Identifies the <see cref="Text"/> bindable property.</summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(Badge),
        string.Empty,
        propertyChanged: OnContentChanged);

    /// <summary>Identifies the <see cref="Tone"/> bindable property.</summary>
    public static readonly BindableProperty ToneProperty = BindableProperty.Create(
        nameof(Tone),
        typeof(BadgeTone),
        typeof(Badge),
        BadgeTone.Neutral,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(BadgeSize),
        typeof(Badge),
        BadgeSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Border _border = new()
    {
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 999 },
        HorizontalOptions = LayoutOptions.Start,
        VerticalOptions = LayoutOptions.Center,
    };

    private readonly Label _label = new()
    {
        FontAttributes = FontAttributes.Bold,
        HorizontalTextAlignment = TextAlignment.Center,
        VerticalTextAlignment = TextAlignment.Center,
    };

    /// <summary>Initializes a new instance of the <see cref="Badge"/> class.</summary>
    public Badge()
    {
        _border.Content = _label;
        Content = _border;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the badge text.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the semantic tone of the badge.</summary>
    public BadgeTone Tone
    {
        get => (BadgeTone)GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    /// <summary>Gets or sets the badge size.</summary>
    public BadgeSize Size
    {
        get => (BadgeSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    private void ApplyTheme()
    {
        (double fontSize, Thickness padding) = Size switch
        {
            BadgeSize.Small => (11, new Thickness(6, 2)),
            BadgeSize.Large => (13, new Thickness(10, 4)),
            _ => (12, new Thickness(8, 3)),
        };

        (MauiColor background, MauiColor foreground) = Tone switch
        {
            BadgeTone.Accent => (ThemeColors.AccentContainer, ThemeColors.AccentOnContainer),
            BadgeTone.Success => (ThemeColors.SuccessContainer, ThemeColors.SuccessOnContainer),
            BadgeTone.Warning => (ThemeColors.WarningContainer, ThemeColors.WarningOnContainer),
            BadgeTone.Danger => (ThemeColors.DangerContainer, ThemeColors.DangerOnContainer),
            BadgeTone.Info => (ThemeColors.InfoContainer, ThemeColors.InfoOnContainer),
            _ => (ThemeColors.SurfaceSunken, ThemeColors.OnSurfaceSecondary),
        };

        bool enabled = IsEnabled;
        _label.Text = Text;
        _label.FontSize = fontSize;
        _label.TextColor = enabled ? foreground : ThemeColors.OnSurfaceDisabled;
        _border.Padding = padding;
        _border.BackgroundColor = enabled ? background : ThemeColors.SurfaceSunken;
        Opacity = enabled ? 1 : 0.5f;
        SemanticProperties.SetDescription(this, Text);
    }

    private static void OnContentChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Badge)bindable).ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Badge)bindable).ApplyTheme();
    }
}
