using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A compact icon-only button with mandatory accessible label.
/// </summary>
public class IconButton : Button
{
    static IconButton()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(IconButton), new FrameworkPropertyMetadata(typeof(IconButton)));
    }

    /// <summary>Gets or sets the accessible label (required).</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(IconButton),
            new FrameworkPropertyMetadata(null, OnLabelChanged));

    private static void OnLabelChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is IconButton button)
        {
            button.UpdateAccessibleName();
        }
    }

    /// <inheritdoc />
    protected override void OnInitialized(EventArgs e)
    {
        base.OnInitialized(e);
        UpdateAccessibleName();
    }

    private void UpdateAccessibleName()
    {
        if (!string.IsNullOrEmpty(Label))
        {
            AutomationProperties.SetName(this, Label);
        }
    }
}
