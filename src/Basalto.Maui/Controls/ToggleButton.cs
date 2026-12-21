using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A button with a toggleable checked state.
/// </summary>
public class ToggleButton : Button
{
    /// <summary>Identifies the <see cref="IsChecked"/> bindable property.</summary>
    public static readonly BindableProperty IsCheckedProperty = BindableProperty.Create(
        nameof(IsChecked),
        typeof(bool),
        typeof(ToggleButton),
        false,
        BindingMode.TwoWay,
        propertyChanged: OnIsCheckedChanged);

    /// <summary>Initializes a new instance of the <see cref="ToggleButton"/> class.</summary>
    public ToggleButton()
    {
        Variant = ButtonVariant.Outline;
        Clicked += OnClicked;
    }

    /// <summary>Gets or sets the checked state.</summary>
    public bool IsChecked
    {
        get => (bool)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Occurs when <see cref="IsChecked"/> changes.</summary>
    public event EventHandler? IsCheckedChanged;

    /// <inheritdoc />
    protected override void ApplyTheme()
    {
        base.ApplyTheme();

        if (IsChecked)
        {
            BackgroundColor = ThemeColors.AccentDefault;
            TextColor = IsEnabled ? ThemeColors.OnAccent : ThemeColors.OnSurfaceDisabled;
            BorderColor = ThemeColors.AccentDefault;
            BorderWidth = 0;
        }

        SemanticProperties.SetHint(this, IsChecked ? "Checked" : "Unchecked");
    }

    private void OnClicked(object? sender, EventArgs e)
    {
        IsChecked = !IsChecked;
    }

    private static void OnIsCheckedChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var button = (ToggleButton)bindable;
        button.ApplyTheme();
        button.IsCheckedChanged?.Invoke(button, EventArgs.Empty);
    }
}
