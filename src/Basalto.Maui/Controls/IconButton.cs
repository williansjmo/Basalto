using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A compact icon-only button with a mandatory accessible label.
/// </summary>
public class IconButton : Button
{
    /// <summary>Identifies the <see cref="Label"/> bindable property.</summary>
    public static readonly BindableProperty LabelProperty = BindableProperty.Create(
        nameof(Label),
        typeof(string),
        typeof(IconButton),
        null,
        propertyChanged: OnLabelChanged);

    /// <summary>Initializes a new instance of the <see cref="IconButton"/> class.</summary>
    public IconButton()
    {
        Text = string.Empty;
    }

    /// <summary>Gets or sets the accessible label (required for screen readers).</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <inheritdoc />
    protected override void ApplyTheme()
    {
        base.ApplyTheme();
        WidthRequest = HeightRequest;
        Padding = 0;
        if (!string.IsNullOrWhiteSpace(Label))
        {
            SemanticProperties.SetDescription(this, Label);
        }
    }

    private static void OnLabelChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var button = (IconButton)bindable;
        string? label = newValue as string;
        if (!string.IsNullOrWhiteSpace(label))
        {
            SemanticProperties.SetDescription(button, label);
        }
        else
        {
            SemanticProperties.SetDescription(button, null);
        }
    }
}
