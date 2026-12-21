using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled badge for status indicators, notifications and counts.
/// </summary>
[TemplatePart(Name = "PART_Text", Type = typeof(TextBlock))]
public class Badge : ContentControl
{
    static Badge()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Badge), new FrameworkPropertyMetadata(typeof(Badge)));
    }

    /// <summary>Gets or sets the badge tone (semantic color).</summary>
    public BadgeTone Tone
    {
        get => (BadgeTone)GetValue(ToneProperty);
        set => SetValue(ToneProperty, value);
    }

    /// <summary>Identifies the <see cref="Tone"/> dependency property.</summary>
    public static readonly DependencyProperty ToneProperty =
        DependencyProperty.Register(nameof(Tone), typeof(BadgeTone), typeof(Badge),
            new FrameworkPropertyMetadata(BadgeTone.Neutral, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the badge size.</summary>
    public BadgeSize Size
    {
        get => (BadgeSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(BadgeSize), typeof(Badge),
            new FrameworkPropertyMetadata(BadgeSize.Medium, FrameworkPropertyMetadataOptions.AffectsRender));
}
