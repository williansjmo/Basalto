using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A compact sparkline chart (line, area or column) without axes.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(Canvas))]
public class Sparkline : Control
{
    static Sparkline()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Sparkline), new FrameworkPropertyMetadata(typeof(Sparkline)));
    }

    /// <summary>Gets or sets the sparkline values.</summary>
    public IEnumerable<double>? Values
    {
        get => (IEnumerable<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    /// <summary>Identifies the <see cref="Values"/> dependency property.</summary>
    public static readonly DependencyProperty ValuesProperty =
        DependencyProperty.Register(nameof(Values), typeof(IEnumerable<double>), typeof(Sparkline),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the sparkline kind (Line, Area, Column).</summary>
    public SparklineKind Kind
    {
        get => (SparklineKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Identifies the <see cref="Kind"/> dependency property.</summary>
    public static readonly DependencyProperty KindProperty =
        DependencyProperty.Register(nameof(Kind), typeof(SparklineKind), typeof(Sparkline),
            new FrameworkPropertyMetadata(SparklineKind.Line, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the stroke width for line and area sparklines.</summary>
    public double StrokeWidth
    {
        get => (double)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    /// <summary>Identifies the <see cref="StrokeWidth"/> dependency property.</summary>
    public static readonly DependencyProperty StrokeWidthProperty =
        DependencyProperty.Register(nameof(StrokeWidth), typeof(double), typeof(Sparkline),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the gap ratio between columns (0-1).</summary>
    public double BarGapRatio
    {
        get => (double)GetValue(BarGapRatioProperty);
        set => SetValue(BarGapRatioProperty, value);
    }

    /// <summary>Identifies the <see cref="BarGapRatio"/> dependency property.</summary>
    public static readonly DependencyProperty BarGapRatioProperty =
        DependencyProperty.Register(nameof(BarGapRatio), typeof(double), typeof(Sparkline),
            new FrameworkPropertyMetadata(0.2, FrameworkPropertyMetadataOptions.AffectsRender));
}

/// <summary>
/// Sparkline visual kind.
/// </summary>
public enum SparklineKind
{
    /// <summary>Line sparkline.</summary>
    Line,

    /// <summary>Area sparkline.</summary>
    Area,

    /// <summary>Column sparkline.</summary>
    Column,
}
