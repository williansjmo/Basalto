using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled checkbox with checked, unchecked and indeterminate states and an optional label.
/// </summary>
public class CheckBox : ContentView
{
    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool?),
        typeof(CheckBox),
        false,
        BindingMode.TwoWay,
        propertyChanged: OnIsCheckedChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(CheckBox),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(CheckBoxSize),
        typeof(CheckBox),
        CheckBoxSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Microsoft.Maui.Controls.CheckBox _checkBox = new();
    private readonly Label _indeterminateMark = new()
    {
        Text = "\u2013",
        FontAttributes = FontAttributes.Bold,
        FontSize = 16,
        HorizontalOptions = LayoutOptions.Center,
        VerticalOptions = LayoutOptions.Center,
        InputTransparent = true,
        IsVisible = false,
    };

    private readonly Label _label = new() { VerticalTextAlignment = TextAlignment.Center };
    private bool _syncing;

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        _checkBox.CheckedChanged += OnNativeCheckedChanged;
        SemanticProperties.SetHint(_checkBox, "Checkbox");
        var checkHost = new Grid();
        checkHost.Children.Add(_checkBox);
        checkHost.Children.Add(_indeterminateMark);
        var layout = new HorizontalStackLayout { Spacing = 8, VerticalOptions = LayoutOptions.Center };
        layout.Children.Add(checkHost);
        layout.Children.Add(_label);
        Content = layout;
        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnCheckBoxPropertyChanged;
    }

    /// <summary>Gets or sets the checked state (null represents the indeterminate state).</summary>
    public bool? IsChecked
    {
        get => (bool?)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public CheckBoxSize Size
    {
        get => (CheckBoxSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state.</summary>
    public bool IsIndeterminate
    {
        get => IsChecked is null;
        set
        {
            if (value)
            {
                IsChecked = null;
            }
            else if (IsChecked is null)
            {
                IsChecked = false;
            }
        }
    }

    private void ApplyTheme()
    {
        double fontSize = Size switch
        {
            CheckBoxSize.Small => 12,
            CheckBoxSize.Large => 16,
            _ => 14,
        };

        _checkBox.Color = IsEnabled ? ThemeColors.AccentDefault : ThemeColors.OnSurfaceDisabled;
        _indeterminateMark.FontSize = Size switch
        {
            CheckBoxSize.Small => 12,
            CheckBoxSize.Large => 20,
            _ => 16,
        };
        _indeterminateMark.TextColor = IsEnabled ? ThemeColors.AccentDefault : ThemeColors.OnSurfaceDisabled;
        _indeterminateMark.IsVisible = IsChecked is null;
        _label.Text = Label;
        _label.FontSize = fontSize;
        _label.TextColor = IsEnabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;
        SemanticProperties.SetDescription(_checkBox, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(
            _checkBox,
            IsChecked is null ? "Indeterminate" : IsChecked == true ? "Checked" : "Unchecked");
    }

    private void OnNativeCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        IsChecked = e.Value;
    }

    private void OnCheckBoxPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var checkBox = (CheckBox)bindable;
        checkBox._syncing = true;
        checkBox._checkBox.IsChecked = newValue is bool checkedValue && checkedValue;
        checkBox._syncing = false;
        checkBox.ApplyTheme();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((CheckBox)bindable).ApplyTheme();
    }
}
