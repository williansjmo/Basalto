using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled radio button for exclusive selection within a group.
/// </summary>
public class RadioButton : Microsoft.Maui.Controls.RadioButton
{
    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(RadioButton),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(RadioButtonSize),
        typeof(RadioButton),
        RadioButtonSize.Medium,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Initializes a new instance of the <see cref="RadioButton"/> class.</summary>
    public RadioButton()
    {
        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnRadioButtonPropertyChanged;
    }

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets the size variant.</summary>
    public RadioButtonSize Size
    {
        get => (RadioButtonSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Applies the active Basalto theme to the radio button.</summary>
    protected void ApplyTheme()
    {
        Content = Label;
        FontSize = Size switch
        {
            RadioButtonSize.Small => 12,
            RadioButtonSize.Large => 16,
            _ => 14,
        };
        TextColor = IsEnabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled;
        BorderColor = IsEnabled ? ThemeColors.BorderControl : ThemeColors.BorderHairline;
        SemanticProperties.SetDescription(this, Label ?? string.Empty);
    }

    private void OnRadioButtonPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((RadioButton)bindable).ApplyTheme();
    }
}
