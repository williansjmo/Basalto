using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A color picker with hue slider, swatch palette, preview and hex input, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_Preview", Type = typeof(Border))]
[TemplatePart(Name = "PART_HueSlider", Type = typeof(Slider))]
[TemplatePart(Name = "PART_Swatches", Type = typeof(Panel))]
[TemplatePart(Name = "PART_TextInput", Type = typeof(System.Windows.Controls.TextBox))]
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
public class ColorPicker : Control
{
    private static readonly string[] DefaultSwatches =
    [
        "#000000", "#FFFFFF", "#2D5BFF", "#1E46E0", "#0F1F5E",
        "#9DB4FF", "#EEF2FF", "#0B0F17", "#7A8598", "#F5F6F8",
        "#F97066", "#4A160F", "#273142", "#06080C", "#151C27", "#12B76A",
    ];

    static ColorPicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ColorPicker), new FrameworkPropertyMetadata(typeof(ColorPicker)));
    }

    private Border? _preview;
    private Slider? _hueSlider;
    private Panel? _swatches;
    private System.Windows.Controls.TextBox? _textInput;
    private TextBlock? _display;
    private bool _updating;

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
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(ColorPicker),
            new PropertyMetadata(null, OnErrorTextChanged));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    private static readonly DependencyPropertyKey HasErrorPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasError), typeof(bool), typeof(ColorPicker), new PropertyMetadata(false));

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public bool HasError => (bool)GetValue(HasErrorProperty);

    private static void OnErrorTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ColorPicker picker)
        {
            picker.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty(picker.ErrorText));
        }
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

        _preview = GetTemplateChild("PART_Preview") as Border;
        _hueSlider = GetTemplateChild("PART_HueSlider") as Slider;
        _swatches = GetTemplateChild("PART_Swatches") as Panel;
        _textInput = GetTemplateChild("PART_TextInput") as System.Windows.Controls.TextBox;
        _display = GetTemplateChild("PART_Display") as TextBlock;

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

        BuildSwatches();
        SyncFromValue();
    }

    private bool IsInteractive => IsEnabled && !IsReadOnly;

    private void BuildSwatches()
    {
        if (_swatches is null)
        {
            return;
        }

        _swatches.Children.Clear();
        Style? swatchStyle = ThemeResourceLookup.FindStyle(this, "BasaltoSwatchButtonStyle");
        foreach (string hex in DefaultSwatches)
        {
            var button = new WpfButton
            {
                Style = swatchStyle,
                Background = ParseBrush(hex),
                Tag = hex,
                ToolTip = hex,
                Cursor = Cursors.Hand,
            };
            System.Windows.Automation.AutomationProperties.SetName(button, hex);
            button.Click += OnSwatchClick;
            _swatches.Children.Add(button);
        }
    }

    private void OnSwatchClick(object sender, RoutedEventArgs e)
    {
        if (!IsInteractive)
        {
            return;
        }

        if (sender is WpfButton { Tag: string hex })
        {
            Value = hex;
        }
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is ColorPicker picker)
        {
            picker.SyncFromValue();
        }
    }

    private void SyncFromValue()
    {
        if (_updating)
        {
            return;
        }

        _updating = true;
        try
        {
            if (_display is not null)
            {
                _display.Text = Value ?? Placeholder;
            }

            if (_textInput is not null && !string.Equals(_textInput.Text, Value ?? string.Empty, StringComparison.Ordinal))
            {
                _textInput.Text = Value ?? string.Empty;
            }

            Color? parsed = ParseColor(Value);
            if (_preview is not null)
            {
                _preview.Background = parsed.HasValue ? new SolidColorBrush(parsed.Value) : Brushes.Transparent;
            }

            if (_hueSlider is not null)
            {
                if (parsed.HasValue)
                {
                    _hueSlider.Value = HueFromRgb(parsed.Value.R, parsed.Value.G, parsed.Value.B);
                }
                else if (string.IsNullOrWhiteSpace(Value))
                {
                    _hueSlider.Value = 0;
                }
            }
        }
        finally
        {
            _updating = false;
        }
    }

    private void OnHueSliderValueChanged(object? sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updating || !IsInteractive)
        {
            return;
        }

        double hue = e.NewValue;
        if (hue < 0)
        {
            hue += 360;
        }

        RgbFromHsv(hue, out byte r, out byte g, out byte b);
        string hex = $"#{r:X2}{g:X2}{b:X2}";

        _updating = true;
        try
        {
            if (_textInput is not null)
            {
                _textInput.Text = hex;
            }

            if (_preview is not null)
            {
                _preview.Background = new SolidColorBrush(Color.FromRgb(r, g, b));
            }

            if (_display is not null)
            {
                _display.Text = hex;
            }
        }
        finally
        {
            _updating = false;
        }

        Value = hex;
    }

    private void OnTextInputTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_updating || !IsInteractive)
        {
            return;
        }

        string? text = _textInput?.Text;
        if (ParseColor(text).HasValue)
        {
            _updating = true;
            try
            {
                if (_display is not null)
                {
                    _display.Text = text;
                }
            }
            finally
            {
                _updating = false;
            }

            Value = text;
        }
    }

    private static Color? ParseColor(string? value)
    {
        if (string.IsNullOrWhiteSpace(value) || value.Length != 7 || value[0] != '#')
        {
            return null;
        }

        try
        {
            var color = (Color)ColorConverter.ConvertFromString(value);
            return color;
        }
        catch (FormatException)
        {
            return null;
        }
        catch (NotSupportedException)
        {
            return null;
        }
    }

    private static Brush ParseBrush(string? value)
    {
        Color? color = ParseColor(value);
        return color.HasValue ? new SolidColorBrush(color.Value) : Brushes.Transparent;
    }

    private static double HueFromRgb(byte r, byte g, byte b)
    {
        double rr = r / 255.0, gg = g / 255.0, bb = b / 255.0;
        double max = Math.Max(rr, Math.Max(gg, bb));
        double min = Math.Min(rr, Math.Min(gg, bb));
        double delta = max - min;
        if (delta < 0.0001)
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

    private static void RgbFromHsv(double h, out byte r, out byte g, out byte b)
    {
        h = ((h % 360) + 360) % 360;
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
}
