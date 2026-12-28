using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled toggle switch for boolean settings.
/// </summary>
public class ToggleSwitch : ContentView
{
    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool),
        typeof(ToggleSwitch),
        false,
        BindingMode.TwoWay,
        propertyChanged: OnIsCheckedChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(ToggleSwitch),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ToggleSwitchSize),
        typeof(ToggleSwitch),
        ToggleSwitchSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { VerticalTextAlignment = TextAlignment.Center };
    private readonly RoundRectangle _trackShape = new() { CornerRadius = 10 };
    private readonly RoundRectangle _thumbShape = new() { CornerRadius = 8 };
    private readonly Border _track = new()
    {
        StrokeThickness = 0,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly Border _thumb = new()
    {
        StrokeThickness = 0,
        VerticalOptions = LayoutOptions.Center,
        HorizontalOptions = LayoutOptions.Start,
        Margin = new Thickness(2, 0, 0, 0),
    };

    /// <summary>
    /// Capa propia para la sombra elevation.2 del pulgar. Va detrás del pulgar y fuera
    /// del Border de la pista para que el recorte del CornerRadius no se la coma.
    /// </summary>
    private readonly Border _thumbShadow = new()
    {
        StrokeThickness = 0,
        VerticalOptions = LayoutOptions.Center,
        HorizontalOptions = LayoutOptions.Start,
        Margin = new Thickness(2, 3, 0, 0),
        InputTransparent = true,
    };
    private readonly Grid _switchHost = new();
    private readonly HorizontalStackLayout _layout = new() { VerticalOptions = LayoutOptions.Center };
    private bool _pointerOver;

    /// <summary>Initializes a new instance of the <see cref="ToggleSwitch"/> class.</summary>
    public ToggleSwitch()
    {
        var trackTap = new TapGestureRecognizer();
        trackTap.Tapped += (_, _) => Toggle();
        _track.GestureRecognizers.Add(trackTap);

        var labelTap = new TapGestureRecognizer();
        labelTap.Tapped += (_, _) => Toggle();
        _label.GestureRecognizers.Add(labelTap);

        _track.StrokeShape = _trackShape;
        _thumb.StrokeShape = _thumbShape;
        _thumbShadow.StrokeShape = _thumbShape;

        // Orden de pintado: pista, sombra y pulgar encima de la sombra.
        _switchHost.Children.Add(_track);
        _switchHost.Children.Add(_thumbShadow);
        _switchHost.Children.Add(_thumb);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            _pointerOver = true;
            ApplyTheme();
        };
        pointer.PointerExited += (_, _) =>
        {
            _pointerOver = false;
            ApplyTheme();
        };
        _switchHost.GestureRecognizers.Add(pointer);

        _layout.Children.Add(_switchHost);
        _layout.Children.Add(_label);
        Content = _layout;

        ThemeHelper.Attach(this, () => ApplyTheme());
        PropertyChanged += OnToggleSwitchPropertyChanged;
    }

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public ToggleSwitchSize Size
    {
        get => (ToggleSwitchSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Occurs when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? IsCheckedChanged;

    private void Toggle()
    {
        if (!IsEnabled)
        {
            return;
        }

        IsChecked = !IsChecked;
    }

    private void ApplyTheme(bool animate = false)
    {
        (int width, int height, int thumbSize) = Size switch
        {
            ToggleSwitchSize.Small => (28, 16, 12),
            ToggleSwitchSize.Large => (44, 24, 20),
            _ => (36, 20, 16),
        };

        bool enabled = IsEnabled;
        bool isChecked = IsChecked;

        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 14;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;
        _layout.Spacing = Size switch
        {
            ToggleSwitchSize.Small => 8,
            ToggleSwitchSize.Large => 16,
            _ => 12,
        };

        _switchHost.WidthRequest = width;
        _switchHost.HeightRequest = height;
        _track.WidthRequest = width;
        _track.HeightRequest = height;
        _thumb.WidthRequest = thumbSize;
        _thumb.HeightRequest = thumbSize;
        _thumbShadow.WidthRequest = thumbSize;
        _thumbShadow.HeightRequest = thumbSize;

        // Igual que el CSS (--bsl-radius-full) y el WPF: el radio se limita a la mitad
        // de la altura. Un CornerRadius mayor no se recorta igual en todos los hosts.
        double trackRadius = height / 2.0;
        double thumbRadius = thumbSize / 2.0;
        _trackShape.CornerRadius = trackRadius;
        _thumbShape.CornerRadius = thumbRadius;

        Color trackColor = !enabled
            ? ThemeColors.BorderHairline
            : isChecked
                ? (_pointerOver ? ThemeColors.AccentHover : ThemeColors.AccentDefault)
                : (_pointerOver ? ThemeColors.BorderStrong : ThemeColors.BorderControl);
        _track.BackgroundColor = trackColor;
        _thumb.BackgroundColor = enabled ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;

        // elevation.1: 0 1px 2px rgba(8,15,30,0.06), 0 1px 3px rgba(8,15,30,0.08)
        _thumbShadow.IsVisible = enabled;
        _thumbShadow.BackgroundColor = MauiColor.FromRgb(0x08 / 255.0, 0x0F / 255.0, 0x1E / 255.0);
        _thumbShadow.Opacity = 0.30;
        _thumbShadow.Shadow = enabled
            ? new Shadow
            {
                Brush = new SolidColorBrush(MauiColor.FromRgb(0x08 / 255.0, 0x0F / 255.0, 0x1E / 255.0)),
                Offset = new Point(0, 2),
                Radius = 7,
                Opacity = 0.30f,
            }
            : null!;

        double target = isChecked ? width - thumbSize - 4 : 0;
        if (animate && !MotionPreferences.IsReducedMotionEnabled)
        {
            _ = _thumb.TranslateToAsync(target, 0, 120, Easing.CubicOut);
            _ = _thumbShadow.TranslateToAsync(target, 0, 120, Easing.CubicOut);
        }
        else
        {
            _thumb.TranslationX = target;
            _thumbShadow.TranslationX = target;
        }

        SemanticProperties.SetDescription(_switchHost, string.IsNullOrEmpty(Label) ? "Toggle" : Label);
        SemanticProperties.SetHint(_switchHost, isChecked ? "On" : "Off");
    }

    private void OnToggleSwitchPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var toggle = (ToggleSwitch)bindable;
        toggle.ApplyTheme(animate: true);
        toggle.IsCheckedChanged?.Invoke(toggle, EventArgs.Empty);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ToggleSwitch)bindable).ApplyTheme();
    }
}
