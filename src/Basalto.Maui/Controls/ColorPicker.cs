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
        propertyChanged: OnColorChanged);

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

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(ColorPicker),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(ColorPicker),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 8),
    };
    private readonly Border _previewBorder = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 4 },
        StrokeThickness = 1,
        WidthRequest = 34,
        HeightRequest = 34,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly BoxView _preview = new() { CornerRadius = 2, WidthRequest = 30, HeightRequest = 30 };
    private readonly Entry _hexInput = new()
    {
        WidthRequest = 82,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
        FontSize = 12,
        BackgroundColor = Microsoft.Maui.Graphics.Colors.Transparent,
    };
    private readonly Microsoft.Maui.Controls.Slider _hueSlider = new()
    {
        Minimum = 0,
        Maximum = 360,
        Value = 0,
        WidthRequest = 160,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly StackLayout _swatches = new()
    {
        Orientation = StackOrientation.Horizontal,
        Spacing = 4,
        VerticalOptions = LayoutOptions.Center,
    };
    private readonly List<(Border Border, string Hex)> _swatchBorders = [];
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8598", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27",
    ];
    private bool _suppress;
    private bool _focused;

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

    /// <summary>Gets or sets whether the field is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets the callback invoked when the selected color changes.</summary>
    public event EventHandler<string?>? ColorChanged;

    /// <summary>Initializes a new instance of the <see cref="ColorPicker"/> class.</summary>
    public ColorPicker()
    {
        _hexInput.TextChanged += OnHexInputTextChanged;
        _hexInput.Focused += OnHexInputFocused;
        _hexInput.Unfocused += OnHexInputUnfocused;
        _hueSlider.ValueChanged += OnHueSliderValueChanged;

        foreach (var swatch in DefaultSwatches)
        {
            var border = new Border
            {
                StrokeShape = new RoundRectangle { CornerRadius = 4 },
                StrokeThickness = 1,
                BackgroundColor = ParseHex(swatch),
                WidthRequest = 22,
                HeightRequest = 22,
                AutomationId = swatch,
            };
            SemanticProperties.SetDescription(border, swatch);
            string captured = swatch;
            var tap = new TapGestureRecognizer();
            tap.Tapped += (_, _) =>
            {
                if (!IsEnabled || IsReadOnly)
                {
                    return;
                }

                Color = captured;
            };
            border.GestureRecognizers.Add(tap);
            _swatchBorders.Add((border, swatch));
            _swatches.Children.Add(border);
        }

        var inputRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Auto),
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            RowDefinitions =
            {
                new RowDefinition(GridLength.Auto),
                new RowDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
            RowSpacing = 8,
        };
        inputRow.Add(_previewBorder, 0, 0);
        inputRow.Add(_hueSlider, 1, 0);
        inputRow.Add(_hexInput, 2, 0);
        inputRow.Add(_swatches, 0, 1);
        Grid.SetColumnSpan(_swatches, 3);

        _previewBorder.Content = _preview;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        _border.Content = inputRow;

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnColorPickerPropertyChanged;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        string? labelText = string.IsNullOrEmpty(Label) ? null : Required ? Label + " *" : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = 12;

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);
        bool interactive = enabled && !IsReadOnly;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        string display = string.IsNullOrEmpty(Color) ? Placeholder : Color;
        if (_hexInput.Text != display)
        {
            _suppress = true;
            _hexInput.Text = display;
            _suppress = false;
        }

        _hexInput.IsReadOnly = !interactive;
        _hexInput.IsEnabled = enabled;
        _hexInput.TextColor = enabled
            ? (IsReadOnly ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary)
            : ThemeColors.OnSurfaceDisabled;
        _hexInput.PlaceholderColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _hueSlider.IsEnabled = interactive;
        if (NormalizeHex(Color) is { } validColor)
        {
            double hue = ComputeHue(validColor);
            if (Math.Abs(_hueSlider.Value - hue) > 0.5)
            {
                _suppress = true;
                _hueSlider.Value = hue;
                _suppress = false;
            }
        }

        string? normalizedColor = NormalizeHex(Color);
        foreach ((Border border, string hex) in _swatchBorders)
        {
            bool selected = string.Equals(normalizedColor, hex, StringComparison.OrdinalIgnoreCase);
            border.IsEnabled = interactive;
            border.Opacity = enabled ? 1 : 0.5;
            border.Stroke = new SolidColorBrush(selected ? ThemeColors.FocusRing : ThemeColors.BorderControl);
            border.StrokeThickness = selected ? 2 : 1;
        }

        _preview.BackgroundColor = string.IsNullOrEmpty(Color)
            ? Microsoft.Maui.Graphics.Colors.Transparent
            : ParseHex(Color);
        _previewBorder.Stroke = new SolidColorBrush(
            !interactive
                ? ThemeColors.BorderHairline
                : hasError
                    ? ThemeColors.DangerDefault
                    : ThemeColors.BorderControl);
        _previewBorder.StrokeThickness = hasError ? 2 : 1;

        _border.BackgroundColor = interactive ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        _border.Stroke = new SolidColorBrush(
            !interactive
                ? ThemeColors.BorderHairline
                : hasError
                    ? ThemeColors.DangerDefault
                    : _focused
                        ? ThemeColors.FocusRing
                        : ThemeColors.BorderControl);
        _border.StrokeThickness = _focused || hasError ? 2 : 1;

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = enabled ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(_hexInput, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_hexInput, Required ? "Required" : IsReadOnly ? "Read only" : string.Empty);
    }

    private void OnHexInputFocused(object? sender, FocusEventArgs e)
    {
        _focused = true;
        ApplyTheme();
    }

    private void OnHexInputUnfocused(object? sender, FocusEventArgs e)
    {
        _focused = false;
        if (IsEnabled && !IsReadOnly)
        {
            string? normalized = NormalizeHex(_hexInput.Text);
            if (normalized is null)
            {
                ApplyTheme();
            }
            else if (!string.Equals(normalized, Color, StringComparison.OrdinalIgnoreCase))
            {
                Color = normalized;
                return;
            }
        }

        ApplyTheme();
    }

    private void OnHexInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_suppress || !IsEnabled || IsReadOnly)
        {
            return;
        }

        var normalized = NormalizeHex(e.NewTextValue);
        if (normalized is not null && !string.Equals(normalized, Color, StringComparison.OrdinalIgnoreCase))
        {
            Color = normalized;
        }
    }

    private void OnHueSliderValueChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_suppress || !IsEnabled || IsReadOnly)
        {
            return;
        }

        var hue = e.NewValue;
        HsvToRgb(hue, 1, 1, out var r, out var g, out var b);
        Color = $"#{r:X2}{g:X2}{b:X2}";
    }

    private void OnColorPickerPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static MauiColor ParseHex(string hex)
    {
        var h = NormalizeHex(hex) ?? "#000000";
        if (!byte.TryParse(h.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !byte.TryParse(h.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !byte.TryParse(h.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return Microsoft.Maui.Graphics.Colors.Transparent;
        }

        return MauiColor.FromRgb(r / 255.0, g / 255.0, b / 255.0);
    }

    private static string? NormalizeHex(string? hex)
    {
        if (string.IsNullOrWhiteSpace(hex))
        {
            return null;
        }

        var h = hex.Trim();
        if (!h.StartsWith('#'))
        {
            h = "#" + h;
        }

        if (h.Length == 4)
        {
            h = $"#{h[1]}{h[1]}{h[2]}{h[2]}{h[3]}{h[3]}";
        }

        if (h.Length != 7)
        {
            return null;
        }

        for (int i = 1; i < h.Length; i++)
        {
            if (!Uri.IsHexDigit(h[i]))
            {
                return null;
            }
        }

        return h.ToUpperInvariant();
    }

    private static double ComputeHue(string hex)
    {
        if (!byte.TryParse(hex.Substring(1, 2), System.Globalization.NumberStyles.HexNumber, null, out var r) ||
            !byte.TryParse(hex.Substring(3, 2), System.Globalization.NumberStyles.HexNumber, null, out var g) ||
            !byte.TryParse(hex.Substring(5, 2), System.Globalization.NumberStyles.HexNumber, null, out var b))
        {
            return 0;
        }

        double rr = r / 255.0;
        double gg = g / 255.0;
        double bb = b / 255.0;
        double max = Math.Max(rr, Math.Max(gg, bb));
        double min = Math.Min(rr, Math.Min(gg, bb));
        double delta = max - min;
        if (delta <= 0.0001)
        {
            return 0;
        }

        double hue;
        if (Math.Abs(max - rr) < 0.0001)
        {
            hue = 60 * (((gg - bb) / delta) % 6);
        }
        else if (Math.Abs(max - gg) < 0.0001)
        {
            hue = 60 * (((bb - rr) / delta) + 2);
        }
        else
        {
            hue = 60 * (((rr - gg) / delta) + 4);
        }

        return hue < 0 ? hue + 360 : hue;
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

    private static void OnColorChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var picker = (ColorPicker)bindable;
        picker.ApplyTheme();
        picker.ColorChanged?.Invoke(picker, newValue as string);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var picker = (ColorPicker)bindable;
        picker.ApplyTheme();
    }
}
