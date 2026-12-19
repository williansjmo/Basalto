using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled circular progress indicator (ring) for determinate and indeterminate states.
/// </summary>
[TemplatePart(Name = "PART_Arc", Type = typeof(System.Windows.Shapes.Path))]
public class ProgressRing : System.Windows.Controls.ProgressBar
{
    static ProgressRing()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ProgressRing), new FrameworkPropertyMetadata(typeof(ProgressRing)));
    }

    /// <summary>Gets or sets the progress ring size.</summary>
    public ProgressRingSize Size
    {
        get => (ProgressRingSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(ProgressRingSize), typeof(ProgressRing),
            new FrameworkPropertyMetadata(ProgressRingSize.Medium, FrameworkPropertyMetadataOptions.AffectsRender));
}
