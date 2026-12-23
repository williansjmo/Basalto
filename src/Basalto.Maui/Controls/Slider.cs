using System;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A slider for selecting a numeric value within a range, styled with Basalto theming.
/// </summary>
public class Slider : ContentView
{
    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(double),
        typeof(Slider),
        0.0,
        BindingMode.TwoWay,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Minimum"/> bindable property.</summary>
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(
        nameof(Minimum),
        typeof(double),
        typeof(Slider),
        0.0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Maximum"/> bindable property.</summary>
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(
        nameof(Maximum),
        typeof(double),
        typeof(Slider),
        100.0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(Slider),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(Slider),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(Slider),
        null,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };
    private readonly Microsoft.Maui.Controls.Slider _native = new();
    private readonly Label _valueLabel = new() { HorizontalOptions = LayoutOptions.End, FontSize = 12 };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };

    /// <summary>Gets or sets the current value.</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the minimum value.</summary>
    public double Minimum
    {
        get => (double)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>Gets or sets the maximum value.</summary>
    public double Maximum
    {
        get => (double)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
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

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<double>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Slider"/> class.</summary>
    public Slider()
    {
        _native.ValueChanged += OnNativeValueChanged;

        var inputRow = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition(GridLength.Star),
                new ColumnDefinition(GridLength.Auto),
            },
            ColumnSpacing = 8,
        };
        inputRow.Add(_native, 0, 0);
        inputRow.Add(_valueLabel, 1, 0);

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(inputRow);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);

        _border.Content = layout;
        Content = _border;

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

        _native.Value = Value;
        _native.Minimum = Minimum;
        _native.Maximum = Maximum;
        _native.IsEnabled = enabled;
        _valueLabel.Text = Value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        _valueLabel.TextColor = ThemeColors.OnSurfacePrimary;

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

        SemanticProperties.SetDescription(_native, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(_native, string.Empty);
    }

    private void OnNativeValueChanged(object? sender, ValueChangedEventArgs e)
    {
        Value = e.NewValue;
        ValueChanged?.Invoke(this, Value);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var slider = (Slider)bindable;
        slider.ApplyTheme();
    }
}
