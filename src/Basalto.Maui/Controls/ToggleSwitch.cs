using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled toggle switch for boolean settings.
/// </summary>
public class ToggleSwitch : ContentView
{
    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool),
        typeof(ToggleSwitch),
        false,
        BindingMode.TwoWay,
        propertyChanged: OnIsCheckedChanged);

    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(ToggleSwitch),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ToggleSwitchSize),
        typeof(ToggleSwitch),
        ToggleSwitchSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    private readonly Switch _switch = new();
    private readonly Label _label = new() { VerticalTextAlignment = TextAlignment.Center };
    private bool _syncing;

    /// <summary>Initializes a new instance of the <see cref="ToggleSwitch"/> class.</summary>
    public ToggleSwitch()
    {
        _switch.Toggled += OnNativeToggled;
        var layout = new HorizontalStackLayout { Spacing = 12, VerticalOptions = LayoutOptions.Center };
        layout.Children.Add(_label);
        layout.Children.Add(_switch);
        Content = layout;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public ToggleSwitchSize Size
    {
        get => (ToggleSwitchSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Occurs when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? IsCheckedChanged;

    private void ApplyTheme()
    {
        _label.Text = Label;
        _label.FontSize = Size switch
        {
            ToggleSwitchSize.Small => 12,
            ToggleSwitchSize.Large => 16,
            _ => 14,
        };
        bool enabled = IsEnabled;
        _label.TextColor = enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;
        _switch.OnColor = ThemeColors.AccentDefault;
        _switch.OffColor = enabled ? ThemeColors.BorderControl : ThemeColors.BorderHairline;
        _switch.ThumbColor = enabled ? ThemeColors.SurfaceRaised : ThemeColors.SurfaceSunken;
        SemanticProperties.SetDescription(_switch, string.IsNullOrEmpty(Label) ? string.Empty : Label);
        SemanticProperties.SetHint(_switch, IsChecked ? "On" : "Off");
    }

    private void OnNativeToggled(object? sender, ToggledEventArgs e)
    {
        if (_syncing)
        {
            return;
        }

        IsChecked = e.Value;
    }

    private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var toggle = (ToggleSwitch)bindable;
        toggle._syncing = true;
        toggle._switch.IsToggled = (bool)newValue;
        toggle._syncing = false;
        toggle.ApplyTheme();
        toggle.IsCheckedChanged?.Invoke(toggle, EventArgs.Empty);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ToggleSwitch)bindable).ApplyTheme();
    }
}
