using System;
using System.Windows;
using System.Windows.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A color picker with hue slider, swatch palette, preview and hex input, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_HueSlider", Type = typeof(Slider))]
[TemplatePart(Name = "PART_TextInput", Type = typeof(TextBox))]
public class ColorPicker : Control
{
    static ColorPicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
    }

    private TextBlock? _display;
    private Slider? _hueSlider;
    private System.Windows.Controls.TextBox? _textInput;

    /// <summary>Gets or sets the selected color in hexadecimal format (e.g. <c>#2D5BFF</c>).</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(string), typeof(ColorPicker),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>Gets or sets the selected color in hexadecimal format.</summary>
    public string? Value
    {
        get => (string?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(ColorPicker), new PropertyMetadata(null));

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(ColorPicker), new PropertyMetadata(null));

    /// <summary>Gets or sets optional helper text.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(ColorPicker), new PropertyMetadata(null));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(ColorPicker),
            new PropertyMetadata("#2D5BFF"));

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets whether a color is required.</summary>
    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));

    /// <summary>Gets or sets whether a color is required.</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _display = GetTemplateChild("PART_Display") as TextBlock;
        _hueSlider = GetTemplateChild("PART_HueSlider") as Slider;
        _textInput = GetTemplateChild("PART_TextInput") as System.Windows.Controls.TextBox;

        if (_hueSlider is not null)
        {
            _hueSlider.ValueChanged -= OnHueSliderValueChanged;
            _hueSlider.ValueChanged += OnHueSliderValueChanged;
        }
        if (_textInput is not null)
        {
            _textInput.TextChanged -= OnTextInputTextChanged;
            _textInput.TextChanged += OnTextInputTextChanged;
        }

        UpdateDisplay();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (ColorPicker)d;
        picker.UpdateDisplay();
    }

    private void OnHueSliderValueChanged(object? sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        var hue = e.NewValue;
        if (hue < 0) hue += 360;
        RgbFromHsv(hue, out var r, out var g, out var b);
        Value = $"#{r:X2}{g:X2}{b:X2}";
    }

    private void OnTextInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        var text = _textInput?.Text;
        if (!string.IsNullOrWhiteSpace(text) && text.Length == 7 && text.StartsWith("#"))
        {
            Value = text;
        }
    }

    private static void RgbFromHsv(double h, out byte r, out byte g, out byte b)
    {
        var c = 1.0;
        var x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        var m = 1.0 - c;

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

    private void UpdateDisplay()
    {
        if (_display is null)
        {
            return;
        }

        _display.Text = Value ?? Placeholder;
    }
}
