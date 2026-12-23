using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A slider for selecting a numeric value within a range, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_Track", Type = typeof(Track))]
public class Slider : System.Windows.Controls.Slider
{
    static Slider()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Slider), new FrameworkPropertyMetadata(typeof(Slider)));
        OrientationProperty.OverrideMetadata(typeof(Slider), new FrameworkPropertyMetadata(Orientation.Horizontal, OnOrientationChanged));
    }

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    public static readonly DependencyProperty VerticalProperty =
        DependencyProperty.Register(nameof(Vertical), typeof(bool), typeof(Slider),
            new PropertyMetadata(false, OnVerticalChanged));

    /// <summary>Gets or sets whether the slider is stacked vertically.</summary>
    public bool Vertical
    {
        get => (bool)GetValue(VerticalProperty);
        set => SetValue(VerticalProperty, value);
    }

    private static void OnVerticalChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var slider = (Slider)d;
        slider.Orientation = slider.Vertical ? Orientation.Vertical : Orientation.Horizontal;
    }

    private static void OnOrientationChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var slider = (Slider)d;
        slider.Vertical = slider.Orientation == Orientation.Vertical;
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        Orientation = Vertical ? Orientation.Vertical : Orientation.Horizontal;
    }
}
