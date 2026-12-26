using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled time picker wrapping the native <see cref="Microsoft.Maui.Controls.TimePicker"/> with Basalto theming,
/// label/helper/error text and size variants.
/// </summary>
public class TimePicker : ContentView
{
    /// <summary>Identifies the <see cref="Time"/> bindable property.</summary>
    public static readonly BindableProperty TimeProperty = BindableProperty.Create(
        nameof(Time),
        typeof(TimeSpan?),
        typeof(TimePicker),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnTimeChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(TimePickerSize),
        typeof(TimePicker),
        TimePickerSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(TimePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(TimePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(TimePicker),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(TimePicker),
        "Seleccionar hora",
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(TimePicker),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(TimePicker),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };
    private readonly Microsoft.Maui.Controls.TimePicker _native = new() { Format = "HH:mm" };
    private readonly Grid _fieldHost = new();
    private readonly Label _placeholderLabel = new()
    {
        IsVisible = false,
        InputTransparent = true,
        VerticalOptions = LayoutOptions.Center,
        LineBreakMode = LineBreakMode.TailTruncation,
        Margin = new Thickness(2, 0, 0, 0),
    };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private bool _syncing;

    /// <summary>Gets or sets the selected time of day.</summary>
    public TimeSpan? Time
    {
        get => (TimeSpan?)GetValue(TimeProperty);
        set => SetValue(TimeProperty, value);
    }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="TimePickerSize.Medium"/>.</summary>
    public TimePickerSize Size
    {
        get => (TimePickerSize)GetValue(SizeProperty);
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

    /// <summary>Gets or sets the placeholder text shown when no time is selected.</summary>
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

    /// <summary>Gets or sets whether the field is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Initializes a new instance of the <see cref="TimePicker"/> class.</summary>
    public TimePicker()
    {
        _native.PropertyChanged += OnNativePropertyChanged;
        _fieldHost.Children.Add(_native);
        _fieldHost.Children.Add(_placeholderLabel);
        _border.Content = _fieldHost;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnTimePickerPropertyChanged;
        ApplyTheme();
    }

    /// <summary>Gets or sets the callback invoked when the selected time changes.</summary>
    public event EventHandler<TimeSpan?>? TimeChanged;

    private void ApplyTheme()
    {
        (int height, double fontSize) = Size switch
        {
            TimePickerSize.Small => (34, 12),
            TimePickerSize.Large => (48, 16),
            _ => (40, 14),
        };

        string? labelText = string.IsNullOrEmpty(Label) ? null : Required ? Label + " *" : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = Math.Max(12, fontSize - 1);

        bool enabled = IsEnabled;
        bool hasError = !string.IsNullOrEmpty(ErrorText);
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        bool hasValue = Time.HasValue;
        _native.FontSize = fontSize;
        _native.TextColor = !hasValue
            ? Colors.Transparent
            : enabled
                ? (IsReadOnly ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary)
                : ThemeColors.OnSurfaceDisabled;
        if (Time.HasValue && _native.Time != Time.Value)
        {
            _syncing = true;
            _native.Time = Time.Value;
            _syncing = false;
        }

        _native.IsEnabled = enabled && !IsReadOnly;
        _border.MinimumHeightRequest = height;

        _placeholderLabel.Text = Placeholder;
        _placeholderLabel.FontSize = fontSize;
        _placeholderLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;
        _placeholderLabel.IsVisible = !hasValue;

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
        _helperLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = hasError;
        _errorLabel.TextColor = enabled ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(_native, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_native, Required ? "Required" : IsReadOnly ? "Read only" : string.Empty);
    }

    private void OnNativePropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        if (e.PropertyName == nameof(Microsoft.Maui.Controls.TimePicker.Time))
        {
            _syncing = true;
            Time = _native.Time;
            _syncing = false;
        }
    }

    private void OnTimePickerPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnTimeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var timePicker = (TimePicker)bindable;
        timePicker.ApplyTheme();
        timePicker.TimeChanged?.Invoke(timePicker, (TimeSpan?)newValue);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var timePicker = (TimePicker)bindable;
        timePicker.ApplyTheme();
    }
}
