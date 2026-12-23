using System;
using System.Collections.Generic;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A color picker with hue slider, swatch palette, preview and hex input, styled with Basalto theming.
/// </summary>
public class ColorPicker : ContentView
{
    /// <summary>Identifies the <see cref="Color"/> bindable property.</summary>
    public static readonly BindableProperty ColorProperty = BindableProperty.Create(
        nameof(Color),
        typeof(string),
        typeof(ColorPicker),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(ColorPicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(ColorPicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(ColorPicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(ColorPicker),
        "#2D5BFF",
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };
    private readonly Border _previewBorder = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 4 },
        StrokeThickness = 1,
        WidthRequest = 34,
        HeightRequest = 34,
        HorizontalOptions = LayoutOptions.Center,
    };
    private readonly BoxView _preview = new() { CornerRadius = 2, WidthRequest = 30, HeightRequest = 30 };
    private readonly Entry _hexInput = new() { Text = "#2D5BFF", IsReadOnly = true, WidthRequest = 70, HorizontalOptions = LayoutOptions.Center };
    private readonly Microsoft.Maui.Controls.Slider _hueSlider = new() { Minimum = 0, Maximum = 360, Value = 0, WidthRequest = 160 };
    private readonly StackLayout _swatches = new() { Orientation = StackOrientation.Horizontal, Spacing = 4 };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8598", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27",
    ];
    private bool _suppress;

    /// <summary>Gets or sets the selected color in hexadecimal format.</summary>
    public string? Color
    {
        get => (string?)GetValue(ColorProperty);
        set => SetValue(ColorProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text. When set, the picker enters the error state.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets the callback invoked when the selected color changes.</summary>
    public event EventHandler<string?>? ColorChanged;

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class.</summary>
    public ColorPicker()
    {
        _hexInput.TextChanged += OnHexInputTextChanged;
        _hueSlider.ValueChanged += OnHueSliderValueChanged;

        foreach (var swatch in DefaultSwatches)
        {
            var b = new Button
            {
                Text = string.Empty,
                WidthRequest = 22,
                HeightRequest = 22,
                CornerRadius = 4,
                BackgroundColor = ParseHex(swatch),
                AutomationId = swatch,
            };
            b.Clicked += (_, _) => Color = swatch;
            _swatches.Children.Add(b);
        }

        var inputRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
        };
        inputRow.Add(_previewBorder, 0, 0);
        inputRow.Add(_hueSlider, 1, 0);
        inputRow.Add(_swatches, 2, 0);
        inputRow.Add(_hexInput, 3, 0);

        _previewBorder.Content = _preview;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        _border.Content = inputRow;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 12;
        _label.TextColor = ThemeColors.OnSurfacePrimary;

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);

        _hexInput.Text = string.IsNullOrEmpty(Color) ? Placeholder : Color;
        _hexInput.IsReadOnly = true;
        _hueSlider.IsEnabled = enabled;
        _hexInput.IsEnabled = enabled;

        _preview.BackgroundColor = string.IsNullOrEmpty(Color) ? Colors.Transparent : ParseHex(Color);
        _previewBorder.Stroke = new SolidColorBrush(hasError ? ThemeColors.DangerDefault : ThemeColors.BorderControl);
        _previewBorder.StrokeThickness = hasError ? 2 : 1;

        _border.BackgroundColor = enabled ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        _border.Stroke = new SolidColorBrush(
            !enabled ? ThemeColors.BorderHairline : hasError ? ThemeColors.DangerDefault : ThemeColors.BorderControl);
        _border.StrokeThickness = hasError ? 2 : 1;

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = ThemeColors.DangerDefault;

        SemanticProperties.SetDescription(_hexInput, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(_hexInput, string.Empty);
    }

    private void OnHexInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_suppress) return;
        var n = NormalizeHex(e.NewTextValue);
        if (n is not null && n != Color)
        {
            Color = n;
            ColorChanged?.Invoke(this, n);
        }
    }

    private void OnHueSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        var hue = e.NewValue;
        HsvToRgb(hue, 1, 1, out var r, out var g, out var b);
        _suppress = true;
        _hexInput.Text = $"#{r:X2}{g:X2}{b:X2}";
        _suppress = false;
        Color = _hexInput.Text;
        ColorChanged?.Invoke(this, _hexInput.Text);
    }

    private static Color ParseHex(string hex)
    {
        var h = NormalizeHex(hex) ?? "#000000";
        if (!byte.TryParse(h.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !byte.TryParse(h.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !byte.TryParse(h.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return Colors.Transparent;
        }
        return Microsoft.Maui.Graphics.Color.FromRgb(r / 255.0, g / 255.0, b / 255.0);
    }

    private static string? NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex)) return null;
        var h = hex.Trim();
        if (!h.StartsWith("#")) h = "#" + h;
        if (h.Length == 4) h = $"#{h[1]}{h[1]}{h[2]}{h[2]}{h[3]}{h[3]}";
        return h.Length == 7 ? h : null;
    }

    private static void HsvToRgb(double h, double s, double v, out byte r, out byte g, out byte b)
    {
        var c = v * s;
        var x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        var m = v - c;
        double rr, gg, bb;
        if (h < 60) { rr = c; gg = x; bb = 0; }
        else if (h < 120) { rr = x; gg = c; bb = 0; }
        else if (h < 180) { rr = 0; gg = c; bb = x; }
        else if (h < 240) { rr = 0; gg = x; bb = c; }
        else if (h < 300) { rr = x; gg = 0; bb = c; }
        else { rr = c; gg = 0; bb = x; }
        r = (byte)Math.Round((rr + m) * 255);
        g = (byte)Math.Round((gg + m) * 255);
        b = (byte)Math.Round((bb + m) * 255);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var picker = (ColorPicker)bindable;
        picker.ApplyTheme();
    }
}
