using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using NativeDatePicker = Microsoft.Maui.Controls.DatePicker;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled date picker wrapping the native <see cref="DatePicker"/> with Basalto theming,
/// label/helper/error text and size variants.
/// </summary>
public class DatePicker : ContentView
{
    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(DateTime?),
        typeof(DatePicker),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="MinimumDate"/> bindable property.</summary>
    public static readonly BindableProperty MinimumDateProperty = BindableProperty.Create(
        nameof(MinimumDate),
        typeof(DateTime),
        typeof(DatePicker),
        DateTime.Today.AddYears(-100),
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="MaximumDate"/> bindable property.</summary>
    public static readonly BindableProperty MaximumDateProperty = BindableProperty.Create(
        nameof(MaximumDate),
        typeof(DateTime),
        typeof(DatePicker),
        DateTime.Today.AddYears(100),
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(DatePickerSize),
        typeof(DatePicker),
        DatePickerSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(DatePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(DatePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(DatePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(DatePicker),
        "Seleccionar fecha",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(DatePicker),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };
    private readonly NativeDatePicker _native = new();
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };

    /// <summary>Gets or sets the selected date.</summary>
    public DateTime? Value
    {
        get => (DateTime?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the minimum selectable date.</summary>
    public DateTime MinimumDate
    {
        get => (DateTime)GetValue(MinimumDateProperty);
        set => SetValue(MinimumDateProperty, value);
    }

    /// <summary>Gets or sets the maximum selectable date.</summary>
    public DateTime MaximumDate
    {
        get => (DateTime)GetValue(MaximumDateProperty);
        set => SetValue(MaximumDateProperty, value);
    }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="DatePickerSize.Medium"/>.</summary>
    public DatePickerSize Size
    {
        get => (DatePickerSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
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

    /// <summary>Gets or sets the placeholder text shown when no date is selected.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Initializes a new instance of the <see cref="DatePicker"/> class.</summary>
    public DatePicker()
    {
        _native.DateSelected += OnNativeDateSelected;
        _native.PropertyChanged += OnNativePropertyChanged;
        _border.Content = _native;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        ApplyTheme();
    }

    /// <summary>Gets or sets the callback invoked when the selected date changes.</summary>
    public event EventHandler<DateTime?>? ValueChanged;

    private void ApplyTheme()
    {
        (int height, double fontSize) = Size switch
        {
            DatePickerSize.Small => (34, 12),
            DatePickerSize.Large => (48, 16),
            _ => (40, 14),
        };

        string? labelText = string.IsNullOrEmpty(Label) ? null : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = Math.Max(12, fontSize - 1);
        _label.TextColor = ThemeColors.OnSurfacePrimary;

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);

        _native.FontSize = fontSize;
        _native.TextColor = enabled
            ? (IsReadOnly ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary)
            : ThemeColors.OnSurfaceDisabled;
        _native.MinimumDate = MinimumDate;
        _native.MaximumDate = MaximumDate;
        _native.IsEnabled = enabled && !IsReadOnly;
        _border.MinimumHeightRequest = height;

        if (!enabled)
        {
            _border.BackgroundColor = ThemeColors.SurfaceSunken;
            _border.Stroke = new SolidColorBrush(ThemeColors.BorderHairline);
            _border.StrokeThickness = 1;
        }
        else if (IsReadOnly)
        {
            _border.BackgroundColor = ThemeColors.SurfaceSunken;
            _border.Stroke = new SolidColorBrush(ThemeColors.BorderHairline);
            _border.StrokeThickness = 1;
        }
        else
        {
            _border.BackgroundColor = ThemeColors.SurfaceRaised;
            _border.Stroke = new SolidColorBrush(
                hasError ? ThemeColors.DangerDefault : ThemeColors.BorderControl);
            _border.StrokeThickness = hasError ? 2 : 1;
        }

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !hasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = ThemeColors.DangerDefault;

        SemanticProperties.SetDescription(_native, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_native, string.Empty);
    }

    private void OnNativeDateSelected(object? sender, DateChangedEventArgs e)
    {
        Value = e.NewDate;
        ValueChanged?.Invoke(this, e.NewDate);
    }

    private void OnNativePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(NativeDatePicker.Date))
        {
            Value = _native.Date;
            ValueChanged?.Invoke(this, _native.Date);
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var datePicker = (DatePicker)bindable;
        datePicker.ApplyTheme();
    }
}
