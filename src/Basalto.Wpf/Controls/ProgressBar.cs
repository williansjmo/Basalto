using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled progress bar for linear progress indication.
/// </summary>
[TemplatePart(Name = "PART_Track", Type = typeof(Border))]
[TemplatePart(Name = "PART_Indicator", Type = typeof(Border))]
public class ProgressBar : System.Windows.Controls.ProgressBar
{
    static ProgressBar()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(ProgressBar), new FrameworkPropertyMetadata(typeof(ProgressBar)));
    }

    /// <summary>Gets or sets the progress bar size.</summary>
    public ProgressBarSize Size
    {
        get => (ProgressBarSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(ProgressBarSize), typeof(ProgressBar),
            new FrameworkPropertyMetadata(ProgressBarSize.Medium, FrameworkPropertyMetadataOptions.AffectsRender));
}
