using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A cartesian chart (line, area, column, bar) with axes, legend and tooltips.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_XAxis", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_YAxis", Type = typeof(Canvas))]
[TemplatePart(Name = "PART_Legend", Type = typeof(ItemsControl))]
public class Chart : Control
{
    static Chart()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Chart), new FrameworkPropertyMetadata(typeof(Chart)));
    }

    /// <summary>Gets or sets the chart series data.</summary>
    public IEnumerable<ChartSeries>? Series
    {
        get => (IEnumerable<ChartSeries>?)GetValue(SeriesProperty);
        set => SetValue(SeriesProperty, value);
    }

    /// <summary>Identifies the <see cref="Series"/> dependency property.</summary>
    public static readonly DependencyProperty SeriesProperty =
        DependencyProperty.Register(nameof(Series), typeof(IEnumerable<ChartSeries>), typeof(Chart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the chart kind (Line, Area, Column, Bar).</summary>
    public ChartKind Kind
    {
        get => (ChartKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Identifies the <see cref="Kind"/> dependency property.</summary>
    public static readonly DependencyProperty KindProperty =
        DependencyProperty.Register(nameof(Kind), typeof(ChartKind), typeof(Chart),
            new FrameworkPropertyMetadata(ChartKind.Line, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether series are stacked.</summary>
    public bool IsStacked
    {
        get => (bool)GetValue(IsStackedProperty);
        set => SetValue(IsStackedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsStacked"/> dependency property.</summary>
    public static readonly DependencyProperty IsStackedProperty =
        DependencyProperty.Register(nameof(IsStacked), typeof(bool), typeof(Chart),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(Chart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));
}

/// <summary>
/// Represents a chart series with name and data points.
/// </summary>
public class ChartSeries
{
    /// <summary>Gets or sets the series name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the data points.</summary>
    public IEnumerable<ChartPoint> Points { get; set; } = Array.Empty<ChartPoint>();
}

/// <summary>
/// Represents a chart data point.
/// </summary>
public class ChartPoint
{
    /// <summary>Gets or sets the X value.</summary>
    public double X { get; set; }

    /// <summary>Gets or sets the Y value.</summary>
    public double Y { get; set; }
}

/// <summary>
/// Chart visual kind.
/// </summary>
public enum ChartKind
{
    /// <summary>Line chart.</summary>
    Line,

    /// <summary>Area chart.</summary>
    Area,

    /// <summary>Column chart (vertical bars).</summary>
    Column,

    /// <summary>Bar chart (horizontal bars).</summary>
    Bar,
}
