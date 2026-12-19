using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A donut (ring) chart with slices, legend and tooltips.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_Legend", Type = typeof(ItemsControl))]
public class DonutChart : Control
{
    static DonutChart()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DonutChart), new FrameworkPropertyMetadata(typeof(DonutChart)));
    }

    /// <summary>Gets or sets the chart slices data.</summary>
    public IEnumerable<DonutSlice>? Slices
    {
        get => (IEnumerable<DonutSlice>?)GetValue(SlicesProperty);
        set => SetValue(SlicesProperty, value);
    }

    /// <summary>Identifies the <see cref="Slices"/> dependency property.</summary>
    public static readonly DependencyProperty SlicesProperty =
        DependencyProperty.Register(nameof(Slices), typeof(IEnumerable<DonutSlice>), typeof(DonutChart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(DonutChart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the inner radius ratio (0-1, where 0 is no hole and 1 is fully collapsed).</summary>
    public double InnerRadiusRatio
    {
        get => (double)GetValue(InnerRadiusRatioProperty);
        set => SetValue(InnerRadiusRatioProperty, value);
    }

    /// <summary>Identifies the <see cref="InnerRadiusRatio"/> dependency property.</summary>
    public static readonly DependencyProperty InnerRadiusRatioProperty =
        DependencyProperty.Register(nameof(InnerRadiusRatio), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(0.6, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the gap between slices in degrees.</summary>
    public double GapDegrees
    {
        get => (double)GetValue(GapDegreesProperty);
        set => SetValue(GapDegreesProperty, value);
    }

    /// <summary>Identifies the <see cref="GapDegrees"/> dependency property.</summary>
    public static readonly DependencyProperty GapDegreesProperty =
        DependencyProperty.Register(nameof(GapDegrees), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the starting angle in degrees.</summary>
    public double StartAngleDegrees
    {
        get => (double)GetValue(StartAngleDegreesProperty);
        set => SetValue(StartAngleDegreesProperty, value);
    }

    /// <summary>Identifies the <see cref="StartAngleDegrees"/> dependency property.</summary>
    public static readonly DependencyProperty StartAngleDegreesProperty =
        DependencyProperty.Register(nameof(StartAngleDegrees), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(-90.0, FrameworkPropertyMetadataOptions.AffectsRender));
}

/// <summary>
/// Represents a donut chart slice with label and value.
/// </summary>
public class DonutSlice
{
    /// <summary>Gets or sets the slice label.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets the slice value.</summary>
    public double Value { get; set; }

    /// <summary>Gets or sets the slice color (optional, will use theme if not set).</summary>
    public Brush? Color { get; set; }
}
