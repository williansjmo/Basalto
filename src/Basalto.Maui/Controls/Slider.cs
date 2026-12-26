using System;
using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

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
        propertyChanged: OnValueChanged);

    /// <summary>Identifies the <see cref="Minimum"/> bindable property.</summary>
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(
        nameof(Minimum),
        typeof(double),
        typeof(Slider),
        0.0,
        propertyChanged: OnRangeChanged);

    /// <summary>Identifies the <see cref="Maximum"/> bindable property.</summary>
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(
        nameof(Maximum),
        typeof(double),
        typeof(Slider),
        100.0,
        propertyChanged: OnRangeChanged);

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

    /// <summary>Identifies the <see cref="Vertical"/> bindable property.</summary>
    public static readonly BindableProperty VerticalProperty = BindableProperty.Create(
        nameof(Vertical),
        typeof(bool),
        typeof(Slider),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private const double TrackThickness = 6;
    private const double ThumbSize = 16;

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Grid _inputRow = new();
    private readonly Grid _trackHost = new();
    private readonly AbsoluteLayout _trackArea = new();
    private readonly Border _trackRemaining = new()
    {
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 3 },
    };
    private readonly Border _trackFill = new()
    {
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 3 },
    };
    private readonly Border _thumb = new()
    {
        StrokeThickness = 2,
        StrokeShape = new RoundRectangle { CornerRadius = 8 },
    };
    private readonly Label _valueLabel = new() { FontSize = 12 };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private bool _hovered;
    private double? _dragStartValue;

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

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    public bool Vertical
    {
        get => (bool)GetValue(VerticalProperty);
        set => SetValue(VerticalProperty, value);
    }

    /// <summary>Gets or sets the callback invoked when the selected value changes.</summary>
    public event EventHandler<double>? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="Slider"/> class.</summary>
    public Slider()
    {
        _trackArea.Children.Add(_trackRemaining);
        _trackArea.Children.Add(_trackFill);
        _trackArea.Children.Add(_thumb);
        _trackHost.Children.Add(_trackArea);
        _trackArea.SizeChanged += (_, _) => UpdateVisuals();

        var pan = new PanGestureRecognizer();
        pan.PanUpdated += OnPanUpdated;
        _trackArea.GestureRecognizers.Add(pan);

        var tap = new TapGestureRecognizer();
        tap.Tapped += OnTrackTapped;
        _trackArea.GestureRecognizers.Add(tap);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            _hovered = true;
            UpdateVisuals();
        };
        pointer.PointerExited += (_, _) =>
        {
            _hovered = false;
            UpdateVisuals();
        };
        _trackArea.GestureRecognizers.Add(pointer);

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_inputRow);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnSliderPropertyChanged;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);

        _label.Text = Label;
        _label.IsVisible = !string.IsNullOrEmpty(Label);
        _label.FontSize = 12;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        ConfigureInputRow();

        _valueLabel.Text = Value.ToString("F2", CultureInfo.InvariantCulture);
        _valueLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = enabled ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceDisabled;

        UpdateVisuals();

        SemanticProperties.SetDescription(_trackArea, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(_trackArea, hasError ? ErrorText ?? string.Empty : string.Empty);
    }

    private void ConfigureInputRow()
    {
        _inputRow.ColumnDefinitions.Clear();
        _inputRow.RowDefinitions.Clear();
        _inputRow.Children.Clear();

        if (Vertical)
        {
            _inputRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            _inputRow.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            _inputRow.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            _trackHost.WidthRequest = 24;
            _trackHost.HeightRequest = 160;
            _trackHost.HorizontalOptions = LayoutOptions.Center;
            _valueLabel.HorizontalOptions = LayoutOptions.Center;
            _valueLabel.VerticalOptions = LayoutOptions.Center;
            _inputRow.Add(_trackHost, 0, 0);
            _inputRow.Add(_valueLabel, 0, 1);
        }
        else
        {
            _inputRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Star));
            _inputRow.ColumnDefinitions.Add(new ColumnDefinition(GridLength.Auto));
            _inputRow.RowDefinitions.Add(new RowDefinition(GridLength.Auto));
            _trackHost.WidthRequest = -1;
            _trackHost.HeightRequest = 24;
            _trackHost.HorizontalOptions = LayoutOptions.Fill;
            _valueLabel.HorizontalOptions = LayoutOptions.End;
            _valueLabel.VerticalOptions = LayoutOptions.Center;
            _inputRow.ColumnSpacing = 8;
            _inputRow.Add(_trackHost, 0, 0);
            _inputRow.Add(_valueLabel, 1, 0);
        }
    }

    private void UpdateVisuals()
    {
        bool enabled = IsEnabled;
        double range = Maximum - Minimum;
        double ratio = range > 0 ? Math.Clamp((Value - Minimum) / range, 0, 1) : 0;

        Color remainingColor;
        Color remainingStroke;
        Color fillColor;
        Color thumbBackground;
        Color thumbStroke;

        if (!enabled)
        {
            remainingColor = ThemeColors.SurfaceSunken;
            remainingStroke = ThemeColors.BorderHairline;
            fillColor = ThemeColors.OnSurfaceDisabled;
            thumbBackground = ThemeColors.SurfaceSunken;
            thumbStroke = ThemeColors.BorderHairline;
        }
        else
        {
            remainingColor = ThemeColors.BorderHairline;
            remainingStroke = Colors.Transparent;
            fillColor = ThemeColors.SelectionIndicator;
            thumbBackground = ThemeColors.SurfaceRaised;
            thumbStroke = _hovered ? ThemeColors.BorderStrong : ThemeColors.SelectionIndicator;
        }

        _trackRemaining.BackgroundColor = remainingColor;
        _trackRemaining.Stroke = new SolidColorBrush(remainingStroke);
        _trackRemaining.StrokeThickness = enabled ? 0 : 1;
        _trackFill.BackgroundColor = fillColor;
        _thumb.BackgroundColor = thumbBackground;
        _thumb.Stroke = new SolidColorBrush(thumbStroke);

        double width = _trackArea.Width;
        double height = _trackArea.Height;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        if (Vertical)
        {
            double trackX = (width - TrackThickness) / 2;
            AbsoluteLayout.SetLayoutBounds(_trackRemaining, new Rect(trackX, 0, TrackThickness, height));
            double fillHeight = ratio * (height - ThumbSize) + ThumbSize / 2;
            fillHeight = Math.Clamp(fillHeight, 0, height);
            AbsoluteLayout.SetLayoutBounds(_trackFill, new Rect(trackX, height - fillHeight, TrackThickness, fillHeight));
            double thumbY = (1 - ratio) * (height - ThumbSize);
            AbsoluteLayout.SetLayoutBounds(_thumb, new Rect((width - ThumbSize) / 2, thumbY, ThumbSize, ThumbSize));
        }
        else
        {
            double trackY = (height - TrackThickness) / 2;
            AbsoluteLayout.SetLayoutBounds(_trackRemaining, new Rect(0, trackY, width, TrackThickness));
            double fillWidth = ratio * (width - ThumbSize) + ThumbSize / 2;
            fillWidth = Math.Clamp(fillWidth, 0, width);
            AbsoluteLayout.SetLayoutBounds(_trackFill, new Rect(0, trackY, fillWidth, TrackThickness));
            double thumbX = ratio * (width - ThumbSize);
            AbsoluteLayout.SetLayoutBounds(_thumb, new Rect(thumbX, (height - ThumbSize) / 2, ThumbSize, ThumbSize));
        }
    }

    private void OnPanUpdated(object? sender, PanUpdatedEventArgs e)
    {
        if (!IsEnabled)
        {
            return;
        }

        double range = Maximum - Minimum;
        if (range <= 0)
        {
            return;
        }

        switch (e.StatusType)
        {
            case GestureStatus.Started:
                _dragStartValue = Value;
                break;
            case GestureStatus.Running:
                if (_dragStartValue is not { } start)
                {
                    return;
                }

                double span = Vertical
                    ? Math.Max(1, _trackArea.Height - ThumbSize)
                    : Math.Max(1, _trackArea.Width - ThumbSize);
                double delta = Vertical ? -e.TotalY / span : e.TotalX / span;
                Value = Math.Clamp(start + (delta * range), Minimum, Maximum);
                break;
            case GestureStatus.Completed:
            case GestureStatus.Canceled:
                _dragStartValue = null;
                break;
        }
    }

    private void OnTrackTapped(object? sender, TappedEventArgs e)
    {
        if (!IsEnabled)
        {
            return;
        }

        double range = Maximum - Minimum;
        if (range <= 0)
        {
            return;
        }

        Point? position = e.GetPosition(_trackArea);
        if (position is not { } point)
        {
            return;
        }

        double ratio;
        if (Vertical)
        {
            double span = Math.Max(1, _trackArea.Height - ThumbSize);
            ratio = 1 - ((point.Y - ThumbSize / 2) / span);
        }
        else
        {
            double span = Math.Max(1, _trackArea.Width - ThumbSize);
            ratio = (point.X - ThumbSize / 2) / span;
        }

        Value = Math.Clamp(Minimum + (Math.Clamp(ratio, 0, 1) * range), Minimum, Maximum);
    }

    private void OnSliderPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnValueChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var slider = (Slider)bindable;
        double value = (double)newValue;
        double clamped = Math.Clamp(value, Math.Min(slider.Minimum, slider.Maximum), Math.Max(slider.Minimum, slider.Maximum));
        if (Math.Abs(clamped - value) > 0.0001)
        {
            slider.Value = clamped;
            return;
        }

        slider.ApplyTheme();
        slider.ValueChanged?.Invoke(slider, value);
    }

    private static void OnRangeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var slider = (Slider)bindable;
        double min = Math.Min(slider.Minimum, slider.Maximum);
        double max = Math.Max(slider.Minimum, slider.Maximum);
        if (slider.Value < min || slider.Value > max)
        {
            slider.Value = Math.Clamp(slider.Value, min, max);
            return;
        }

        slider.ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var slider = (Slider)bindable;
        slider.ApplyTheme();
    }
}
