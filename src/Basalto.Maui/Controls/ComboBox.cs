using System.Collections;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled single-selection combo box wrapping a native picker with Basalto chrome.
/// </summary>
public class ComboBox : ContentView
{
    /// <summary>Identifies the <see cref="ItemsSource"/> bindable property.</summary>
    public static readonly BindableProperty ItemsSourceProperty = BindableProperty.Create(
        nameof(ItemsSource),
        typeof(IList),
        typeof(ComboBox),
        null,
        propertyChanged: OnItemsSourceChanged);

    /// <summary>Identifies the <see cref="SelectedIndex"/> bindable property.</summary>
    public static readonly BindableProperty SelectedIndexProperty = BindableProperty.Create(
        nameof(SelectedIndex),
        typeof(int),
        typeof(ComboBox),
        -1,
        BindingMode.TwoWay,
        propertyChanged: OnSelectedIndexChanged);

    /// <summary>Identifies the <see cref="SelectedItem"/> bindable property.</summary>
    public static readonly BindableProperty SelectedItemProperty = BindableProperty.Create(
        nameof(SelectedItem),
        typeof(object),
        typeof(ComboBox),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnSelectedItemChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(ComboBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HelperText"/> bindable property.</summary>
    public static readonly BindableProperty HelperTextProperty = BindableProperty.Create(
        nameof(HelperText),
        typeof(string),
        typeof(ComboBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="ErrorText"/> bindable property.</summary>
    public static readonly BindableProperty ErrorTextProperty = BindableProperty.Create(
        nameof(ErrorText),
        typeof(string),
        typeof(ComboBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Placeholder"/> bindable property.</summary>
    public static readonly BindableProperty PlaceholderProperty = BindableProperty.Create(
        nameof(Placeholder),
        typeof(string),
        typeof(ComboBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ComboBoxSize),
        typeof(ComboBox),
        ComboBoxSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Required"/> bindable property.</summary>
    public static readonly BindableProperty RequiredProperty = BindableProperty.Create(
        nameof(Required),
        typeof(bool),
        typeof(ComboBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsReadOnly"/> bindable property.</summary>
    public static readonly BindableProperty IsReadOnlyProperty = BindableProperty.Create(
        nameof(IsReadOnly),
        typeof(bool),
        typeof(ComboBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="HasError"/> bindable property.</summary>
    public static readonly BindableProperty HasErrorProperty = BindableProperty.Create(
        nameof(HasError),
        typeof(bool),
        typeof(ComboBox),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Label _label = new() { IsVisible = false, FontAttributes = FontAttributes.Bold };
    private readonly Border _border = new()
    {
        StrokeShape = new RoundRectangle { CornerRadius = 10 },
        StrokeThickness = 1,
        Padding = new Thickness(8, 0),
    };

    private readonly Picker _picker = new() { BackgroundColor = Colors.Transparent };
    private readonly Label _helperLabel = new() { IsVisible = false, FontSize = 12 };
    private readonly Label _errorLabel = new() { IsVisible = false, FontSize = 12 };
    private bool _syncing;
    private bool _focused;

    /// <summary>Initializes a new instance of the <see cref="ComboBox"/> class.</summary>
    public ComboBox()
    {
        _picker.SelectedIndexChanged += OnPickerSelectedIndexChanged;
        _picker.Focused += OnPickerFocused;
        _picker.Unfocused += OnPickerUnfocused;
        _border.Content = _picker;

        var layout = new VerticalStackLayout { Spacing = 6 };
        layout.Children.Add(_label);
        layout.Children.Add(_border);
        layout.Children.Add(_helperLabel);
        layout.Children.Add(_errorLabel);
        Content = layout;

        ThemeHelper.Attach(this, ApplyTheme);
        SyncEnabled();
        ApplyTheme();
        PropertyChanged += OnComboBoxPropertyChanged;
    }

    /// <summary>Gets or sets the list of selectable items.</summary>
    public IList? ItemsSource
    {
        get => (IList?)GetValue(ItemsSourceProperty);
        set => SetValue(ItemsSourceProperty, value);
    }

    /// <summary>Gets or sets the zero-based index of the selected item, or -1 when none is selected.</summary>
    public int SelectedIndex
    {
        get => (int)GetValue(SelectedIndexProperty);
        set => SetValue(SelectedIndexProperty, value);
    }

    /// <summary>Gets or sets the selected item.</summary>
    public object? SelectedItem
    {
        get => GetValue(SelectedItemProperty);
        set => SetValue(SelectedItemProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the helper text shown below the control.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets the error text shown when <see cref="HasError"/> is set.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    /// <summary>Gets or sets the placeholder title shown while no item is selected.</summary>
    public string? Placeholder
    {
        get => (string?)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public ComboBoxSize Size
    {
        get => (ComboBoxSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the field is required.</summary>
    public bool Required
    {
        get => (bool)GetValue(RequiredProperty);
        set => SetValue(RequiredProperty, value);
    }

    /// <summary>Gets or sets whether the control is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets whether the control is in an error state.</summary>
    public bool HasError
    {
        get => (bool)GetValue(HasErrorProperty);
        set => SetValue(HasErrorProperty, value);
    }

    /// <summary>Occurs when the selection changes.</summary>
    public event EventHandler? SelectionChanged;

    private void ApplyTheme()
    {
        (int height, double fontSize) = Size switch
        {
            ComboBoxSize.Small => (34, 12),
            ComboBoxSize.Large => (48, 16),
            _ => (40, 14),
        };

        string? labelText = string.IsNullOrEmpty(Label) ? null : Required ? Label + " *" : Label;
        _label.Text = labelText;
        _label.IsVisible = labelText is not null;
        _label.FontSize = Math.Max(12, fontSize - 1);

        bool enabled = IsEnabled;
        bool interactive = enabled && !IsReadOnly;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;

        _picker.FontSize = fontSize;
        _picker.TextColor = enabled
            ? (IsReadOnly ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfacePrimary)
            : ThemeColors.OnSurfaceDisabled;
        _picker.TitleColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;
        _picker.Title = Placeholder ?? string.Empty;
        _picker.IsEnabled = interactive;
        _border.MinimumHeightRequest = height;

        if (!enabled)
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
        _helperLabel.TextColor = enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled;

        _errorLabel.Text = ErrorText;
        _errorLabel.IsVisible = HasError && !string.IsNullOrEmpty(ErrorText);
        _errorLabel.TextColor = enabled ? ThemeColors.DangerDefault : ThemeColors.OnSurfaceDisabled;

        SemanticProperties.SetDescription(_picker, string.IsNullOrEmpty(labelText) ? string.Empty : labelText);
        SemanticProperties.SetHint(_picker, Required ? "Required" : IsReadOnly ? "Read only" : string.Empty);
    }

    private void OnPickerSelectedIndexChanged(object? sender, EventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        _syncing = true;
        SelectedIndex = _picker.SelectedIndex;
        SelectedItem = _picker.SelectedItem;
        _syncing = false;
        SelectionChanged?.Invoke(this, EventArgs.Empty);
    }

    private void OnPickerFocused(object? sender, FocusEventArgs e)
    {
        _focused = true;
        ApplyTheme();
    }

    private void OnPickerUnfocused(object? sender, FocusEventArgs e)
    {
        _focused = false;
        ApplyTheme();
    }

    private static void OnItemsSourceChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var comboBox = (ComboBox)bindable;
        comboBox._syncing = true;
        comboBox._picker.ItemsSource = (IList?)newValue;
        comboBox._picker.SelectedIndex = comboBox.SelectedIndex;
        comboBox._picker.SelectedItem = comboBox.SelectedItem;
        comboBox._syncing = false;
    }

    private static void OnSelectedIndexChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var comboBox = (ComboBox)bindable;
        if (comboBox._syncing)
        {
            return;
        }

        comboBox._syncing = true;
        comboBox._picker.SelectedIndex = (int)newValue;
        comboBox.SelectedItem = comboBox._picker.SelectedItem;
        comboBox._syncing = false;
    }

    private static void OnSelectedItemChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var comboBox = (ComboBox)bindable;
        if (comboBox._syncing)
        {
            return;
        }

        comboBox._syncing = true;
        comboBox._picker.SelectedItem = newValue;
        comboBox.SelectedIndex = comboBox._picker.SelectedIndex;
        comboBox._syncing = false;
    }

    private void SyncEnabled()
    {
        _picker.IsEnabled = IsEnabled && !IsReadOnly;
    }

    private void OnComboBoxPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            SyncEnabled();
            ApplyTheme();
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ComboBox)bindable).ApplyTheme();
    }
}
