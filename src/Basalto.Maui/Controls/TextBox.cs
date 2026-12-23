using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled text input with label, helper text, validation state and size variants.
/// </summary>
public class TextBox : ContentView
{
    /// <summary>Identifies the <see cref="Text"/> bindable property.</summary>
    public static readonly BindableProperty TextProperty = BindableProperty.Create(
        nameof(Text),
        typeof(string),
        typeof(TextBox),
        string.Empty,
        BindingMode.TwoWay,
        propertyChanged: OnTextPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(TextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(TextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(TextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(TextBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(TextBoxSize),
        typeof(TextBox),
        TextBoxSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(TextBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(TextBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="MaxLength"/> bindable property.</summary>
    public static readonly BindableProperty MaxLengthProperty = BindableProperty.Create(
        nameof(MaxLength),
        typeof(int),
        typeof(TextBox),
        int.MaxValue,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HasError"/> bindable property.</summary>
    public static readonly BindableProperty HasErrorProperty = BindableProperty.Create(
        nameof(HasError),
        typeof(bool),
        typeof(TextBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(10, 0),
    };

    private readonly Entry _entry = new() { BackgroundColor = Colors.Transparent };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _counterLabel = new() { IsVisible = false, FontSize = 11, HorizontalOptions = LayoutOptions.End };
    private bool _suppress;
    private bool _focused;

    /// <summary>Initializes a new instance of the <see cref="TextBox"/> class.</summary>
    public TextBox()
    {
        _entry.TextChanged += OnEntryTextChanged;
        _entry.Focused += OnEntryFocused;
        _entry.Unfocused += OnEntryUnfocused;
        _border.Content = _entry;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        layout.Children.Add(_counterLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        SyncFromProperties();
        SyncEnabled();
        PropertyChanged += OnTextBoxPropertyChanged;
    }

    /// <summary>Gets or sets the text content.</summary>
    public string Text
    {
        get => (string)GetValue(TextProperty);
        set => SetValue(TextProperty, value);
    }

    /// <summary>Gets or sets the placeholder text shown while the input is empty.</summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets the error text shown below the input when <see cref="HasError"/> is set.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public TextBoxSize Size
    {
        get => (TextBoxSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the input is read-only.</summary>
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

    /// <summary>Gets or sets the maximum number of characters accepted by the input.</summary>
    public int MaxLength
    {
        get => (int)GetValue(MaxLengthProperty);
        set => SetValue(MaxLengthProperty, value);
    }

    /// <summary>Gets or sets whether the input is in an error state.</summary>
    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    /// <summary>Occurs when the user changes the text value.</summary>
    public event EventHandler<TextChangedEventArgs>? TextChanged;

    private void ApplyTheme()
    {
        (int height, double fontSize) = Size switch
        {
            TextBoxSize.Small => (34, 12),
            TextBoxSize.Large => (48, 16),
            _ => (40, 14),
        };

        string? labelText = string.IsNullOrEmpty(Label) ? null : Required ? Label + " *" : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = Math.Max(12, fontSize - 1);
        _label.TextColor = ThemeColors.OnSurfacePrimary;

        bool enabled = IsEnabled;
        bool hasMaxLength = MaxLength > 0 && MaxLength < int.MaxValue;
        int currentLength = _entry.Text?.Length ?? 0;

        _entry.FontSize = fontSize;
        _entry.TextColor = enabled
            ? (IsReadOnly ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary)
            : ThemeColors.OnSurfaceDisabled;
        _entry.PlaceholderColor = ThemeColors.OnSurfaceSecondary;
        _entry.IsReadOnly = IsReadOnly || !enabled;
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
                HasError ? ThemeColors.DangerDefault : _focused ? ThemeColors.FocusRing : ThemeColors.BorderControl);
            _border.StrokeThickness = _focused || HasError ? 2 : 1;
        }

        _helperLabel.Text = HelperText;
        _helperLabel.IsVisible = !HasError && !string.IsNullOrEmpty(HelperText);
        _helperLabel.TextColor = ThemeColors.OnSurfaceSecondary;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = HasError && !string.IsNullOrEmpty(ErrorText);
        _errorLabel.TextColor = ThemeColors.DangerDefault;

        if (hasMaxLength && enabled)
        {
            _counterLabel.Text = $"{currentLength} / {MaxLength}";
            _counterLabel.IsVisible = true;
            _counterLabel.TextColor = currentLength > MaxLength * 0.9 ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceSecondary;
        }
        else
        {
            _counterLabel.IsVisible = false;
        }

        SemanticProperties.SetDescription(_entry, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_entry, Required ? "Required" : string.Empty);
    }

    private void SyncFromProperties()
    {
        if (_entry.Text != Text)
        {
            _suppress = true;
            _entry.Text = Text;
            _suppress = false;
        }

        _entry.Placeholder = Placeholder;
        _entry.MaxLength = MaxLength > 0 ? MaxLength : int.MaxValue;
    }

    private void SyncEnabled()
    {
        _entry.IsEnabled = IsEnabled;
    }

    private void OnTextBoxPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            SyncEnabled();
            ApplyTheme();
        }
    }

    private void OnEntryTextChanged(object? sender, TextChangedEventArgs e)
    {
        if (_suppress)
        {
            return;
        }

        _suppress = true;
        Text = e.NewTextValue ?? string.Empty;
        _suppress = false;
        TextChanged?.Invoke(this, e);
    }

    private void OnEntryFocused(object? sender, FocusEventArgs e)
    {
        _focused = true;
        ApplyTheme();
    }

    private void OnEntryUnfocused(object? sender, FocusEventArgs e)
    {
        _focused = false;
        ApplyTheme();
    }

    private static void OnTextPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var textBox = (TextBox)bindable;
        if (textBox._entry.Text != (string)newValue)
        {
            textBox._suppress = true;
            textBox._entry.Text = (string)newValue;
            textBox._suppress = false;
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var textBox = (TextBox)bindable;
        textBox.SyncFromProperties();
        textBox.ApplyTheme();
    }
}
