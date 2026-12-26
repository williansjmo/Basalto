using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;
using Basalto.Wpf.Controls.Primitives;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A donut (ring) chart with slices, legend and tooltips.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(PlotCanvas))]
[TemplatePart(Name = "PART_Legend", Type = typeof(ItemsControl))]
public class DonutChart : Control
{
    private static readonly Color[] FallbackSliceColors =
    [
        Color.FromRgb(45, 91, 255),
        Color.FromRgb(14, 116, 144),
        Color.FromRgb(4, 120, 87),
        Color.FromRgb(180, 83, 9),
        Color.FromRgb(190, 18, 60),
        Color.FromRgb(109, 40, 217),
        Color.FromRgb(15, 118, 110),
        Color.FromRgb(217, 119, 6),
    ];

    private PlotCanvas? _plotArea;
    private ItemsControl? _legend;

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
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(DonutChart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the inner radius ratio (0-1, where 0 is no hole and 1 is fully collapsed).</summary>
    public double InnerRadiusRatio
    {
        get => (double)GetValue(InnerRadiusRatioProperty);
        set => SetValue(InnerRadiusRatioProperty, value);
    }

    /// <summary>Identifies the <see cref="InnerRadiusRatio"/> dependency property.</summary>
    public static readonly DependencyProperty InnerRadiusRatioProperty =
        DependencyProperty.Register(nameof(InnerRadiusRatio), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(0.6, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the gap between slices in degrees.</summary>
    public double GapDegrees
    {
        get => (double)GetValue(GapDegreesProperty);
        set => SetValue(GapDegreesProperty, value);
    }

    /// <summary>Identifies the <see cref="GapDegrees"/> dependency property.</summary>
    public static readonly DependencyProperty GapDegreesProperty =
        DependencyProperty.Register(nameof(GapDegrees), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the starting angle in degrees.</summary>
    public double StartAngleDegrees
    {
        get => (double)GetValue(StartAngleDegreesProperty);
        set => SetValue(StartAngleDegreesProperty, value);
    }

    /// <summary>Identifies the <see cref="StartAngleDegrees"/> dependency property.</summary>
    public static readonly DependencyProperty StartAngleDegreesProperty =
        DependencyProperty.Register(nameof(StartAngleDegrees), typeof(double), typeof(DonutChart),
            new FrameworkPropertyMetadata(-90.0, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _plotArea = GetTemplateChild("PART_PlotArea") as PlotCanvas;
        _legend = GetTemplateChild("PART_Legend") as ItemsControl;

        if (_plotArea is not null)
        {
            _plotArea.RenderAction = DrawChart;
            _plotArea.Refresh();
        }

        UpdateLegend();
    }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DonutChart chart)
        {
            chart._plotArea?.Refresh();
            if (e.Property == SlicesProperty)
            {
                chart.UpdateLegend();
            }
        }
    }

    private Brush SliceBrush(DonutSlice slice, int index)
    {
        if (slice.Color is not null)
        {
            return slice.Color;
        }

        if (TryFindResource($"BasaltoBrushChartSeries{(index % 8) + 1}") is Brush brush)
        {
            return brush;
        }

        return new SolidColorBrush(FallbackSliceColors[index % FallbackSliceColors.Length]);
    }

    private void UpdateLegend()
    {
        if (_legend is null)
        {
            return;
        }

        _legend.Items.Clear();
        var sliceList = Slices?.ToList() ?? [];
        double total = sliceList.Sum(s => s.Value);
        if (total <= 0)
        {
            return;
        }

        Brush textBrush = TryFindResource("BasaltoBrushOnSurfacePrimary") as Brush ?? Brushes.Black;
        Brush mutedBrush = TryFindResource("BasaltoBrushOnSurfaceSecondary") as Brush ?? Brushes.Gray;

        for (int i = 0; i < sliceList.Count; i++)
        {
            DonutSlice slice = sliceList[i];
            double percent = slice.Value / total * 100;
            var row = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 16, 6),
                VerticalAlignment = VerticalAlignment.Center,
            };
            row.Children.Add(new System.Windows.Shapes.Rectangle
            {
                Width = 10,
                Height = 10,
                RadiusX = 3,
                RadiusY = 3,
                Fill = SliceBrush(slice, i),
                VerticalAlignment = VerticalAlignment.Center,
            });
            row.Children.Add(new TextBlock
            {
                Text = $"{slice.Label} · {slice.Value.ToString("0.##", CultureInfo.CurrentCulture)} ({percent.ToString("0", CultureInfo.CurrentCulture)}%)",
                Margin = new Thickness(6, 0, 0, 0),
                FontSize = 12,
                Foreground = textBrush,
                VerticalAlignment = VerticalAlignment.Center,
            });
            _legend.Items.Add(row);
        }

        _ = mutedBrush;
    }

    private void DrawChart(DrawingContext dc, Size size)
    {
        if (size.Width <= 4 || size.Height <= 4)
        {
            return;
        }

        var sliceList = Slices?.ToList() ?? [];
        double total = sliceList.Sum(s => s.Value);
        if (sliceList.Count == 0 || total <= 0)
        {
            return;
        }

        double diameter = Math.Min(size.Width, size.Height);
        double radius = diameter / 2 - 8;
        if (radius <= 4)
        {
            return;
        }

        double innerRatio = Math.Clamp(InnerRadiusRatio, 0, 0.95);
        double innerRadius = radius * innerRatio;
        var center = new Point(size.Width / 2, size.Height / 2);

        double startAngle = StartAngleDegrees;
        double gap = Math.Clamp(GapDegrees, 0, 160);

        for (int i = 0; i < sliceList.Count; i++)
        {
            DonutSlice slice = sliceList[i];
            double sweep = slice.Value / total * 360.0;
            double effectiveSweep = sweep - gap;
            if (effectiveSweep <= 0.01)
            {
                startAngle += sweep;
                continue;
            }

            double arcStart = startAngle + gap / 2;
            double arcEnd = startAngle + sweep - gap / 2;
            Brush brush = SliceBrush(slice, i);

            var geometry = new StreamGeometry();
            using (StreamGeometryContext ctx = geometry.Open())
            {
                Point outerStart = PointOnCircle(center, radius, arcStart);
                Point outerEnd = PointOnCircle(center, radius, arcEnd);
                ctx.BeginFigure(outerStart, true, true);
                ctx.ArcTo(outerEnd, new Size(radius, radius), 0, effectiveSweep > 180, SweepDirection.Clockwise, true, false);

                if (innerRadius > 0.01)
                {
                    Point innerEnd = PointOnCircle(center, innerRadius, arcEnd);
                    Point innerStart = PointOnCircle(center, innerRadius, arcStart);
                    ctx.LineTo(innerEnd, true, false);
                    ctx.ArcTo(innerStart, new Size(innerRadius, innerRadius), 0, effectiveSweep > 180, SweepDirection.Counterclockwise, true, false);
                }
                else
                {
                    ctx.LineTo(center, true, false);
                }
            }
            geometry.Freeze();
            dc.DrawGeometry(brush, null, geometry);

            startAngle += sweep;
        }
    }

    private static Point PointOnCircle(Point center, double radius, double angleDegrees)
    {
        double radians = angleDegrees * Math.PI / 180.0;
        return new Point(center.X + radius * Math.Cos(radians), center.Y + radius * Math.Sin(radians));
    }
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
