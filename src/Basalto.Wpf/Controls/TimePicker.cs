using System;
using System.Windows;
using System.Windows.Controls;
using Basalto.Core.Controls;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A time picker with hour/minute increment controls and Basalto styling.
/// </summary>
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_UpHour", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_DownHour", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_UpMinute", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_DownMinute", Type = typeof(WpfButton))]
public class TimePicker : Control
{
    static TimePicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TimePicker), new FrameworkPropertyMetadata(typeof(TimePicker)));
    }

    private TextBlock? _display;
    private WpfButton? _upHour;
    private WpfButton? _downHour;
    private WpfButton? _upMinute;
    private WpfButton? _downMinute;

    /// <summary>Gets or sets the selected time of day.</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(TimeSpan?), typeof(TimePicker),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>Gets or sets the selected time of day.</summary>
    public TimeSpan? Value
    {
        get => (TimeSpan?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the visual density.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(TimePickerSize), typeof(TimePicker),
            new PropertyMetadata(TimePickerSize.Medium));

    /// <summary>Gets or sets the visual density.</summary>
    public TimePickerSize Size
    {
        get => (TimePickerSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(TimePicker), new PropertyMetadata(null));

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(TimePicker), new PropertyMetadata(null));

    /// <summary>Gets or sets optional helper text.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(TimePicker),
            new PropertyMetadata(null, OnErrorTextChanged));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    private static readonly DependencyPropertyKey HasErrorPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasError), typeof(bool), typeof(TimePicker), new PropertyMetadata(false));

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public bool HasError => (bool)GetValue(HasErrorProperty);

    private static void OnErrorTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is TimePicker picker)
        {
            picker.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty(picker.ErrorText));
        }
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(TimePicker),
            new PropertyMetadata("Seleccionar hora"));

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets whether a time is required.</summary>
    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(TimePicker), new PropertyMetadata(false));

    /// <summary>Gets or sets whether a time is required.</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(TimePicker), new PropertyMetadata(false));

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
        _upHour = GetTemplateChild("PART_UpHour") as WpfButton;
        _downHour = GetTemplateChild("PART_DownHour") as WpfButton;
        _upMinute = GetTemplateChild("PART_UpMinute") as WpfButton;
        _downMinute = GetTemplateChild("PART_DownMinute") as WpfButton;

        if (_upHour is not null)
        {
            _upHour.Click -= OnUpHourClick;
            _upHour.Click += OnUpHourClick;
        }
        if (_downHour is not null)
        {
            _downHour.Click -= OnDownHourClick;
            _downHour.Click += OnDownHourClick;
        }
        if (_upMinute is not null)
        {
            _upMinute.Click -= OnUpMinuteClick;
            _upMinute.Click += OnUpMinuteClick;
        }
        if (_downMinute is not null)
        {
            _downMinute.Click -= OnDownMinuteClick;
            _downMinute.Click += OnDownMinuteClick;
        }

        UpdateDisplay();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (TimePicker)d;
        picker.UpdateDisplay();
    }

    private void OnUpHourClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        Value = new TimeSpan(((Value?.Hours ?? 0) + 1) % 24, Value?.Minutes ?? 0, 0);
    }

    private void OnDownHourClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        Value = new TimeSpan(((Value?.Hours ?? 0) + 23) % 24, Value?.Minutes ?? 0, 0);
    }

    private void OnUpMinuteClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        Value = new TimeSpan(Value?.Hours ?? 0, ((Value?.Minutes ?? 0) + 1) % 60, 0);
    }

    private void OnDownMinuteClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        Value = new TimeSpan(Value?.Hours ?? 0, ((Value?.Minutes ?? 0) + 59) % 60, 0);
    }

    private void UpdateDisplay()
    {
        if (_display is null)
        {
            return;
        }

        _display.Text = Value.HasValue ? Value.Value.ToString(@"hh\:mm") : Placeholder;
    }
}
