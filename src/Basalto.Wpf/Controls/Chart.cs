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
/// A cartesian chart (line, area, column, bar) with axes, legend and tooltips.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(PlotCanvas))]
[TemplatePart(Name = "PART_Legend", Type = typeof(ItemsControl))]
public class Chart : Control
{
    private static readonly Color[] FallbackSeriesColors =
    [
        Color.FromRgb(45, 91, 255),
        Color.FromRgb(14, 116, 144),
        Color.FromRgb(4, 120, 87),
        Color.FromRgb(180, 83, 9),
        Color.FromRgb(190, 18, 60),
        Color.FromRgb(109, 40, 217),
        Color.FromRgb(15, 118, 110),
        Color.FromRgb(180, 83, 9),
    ];

    private PlotCanvas? _plotArea;
    private ItemsControl? _legend;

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
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the chart kind (Line, Area, Column, Bar).</summary>
    public ChartKind Kind
    {
        get => (ChartKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Identifies the <see cref="Kind"/> dependency property.</summary>
    public static readonly DependencyProperty KindProperty =
        DependencyProperty.Register(nameof(Kind), typeof(ChartKind), typeof(Chart),
            new FrameworkPropertyMetadata(ChartKind.Line, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets whether series are stacked.</summary>
    public bool IsStacked
    {
        get => (bool)GetValue(IsStackedProperty);
        set => SetValue(IsStackedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsStacked"/> dependency property.</summary>
    public static readonly DependencyProperty IsStackedProperty =
        DependencyProperty.Register(nameof(IsStacked), typeof(bool), typeof(Chart),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Identifies the <see cref="Title"/> dependency property.</summary>
    public static readonly DependencyProperty TitleProperty =
        DependencyProperty.Register(nameof(Title), typeof(string), typeof(Chart),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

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
        if (d is Chart chart)
        {
            chart._plotArea?.Refresh();
            if (e.Property == SeriesProperty)
            {
                chart.UpdateLegend();
            }
        }
    }

    private Brush SeriesBrush(int index)
    {
        string key = $"BasaltoBrushChartSeries{(index % 8) + 1}";
        if (TryFindResource(key) is Brush brush)
        {
            return brush;
        }

        return new SolidColorBrush(FallbackSeriesColors[index % FallbackSeriesColors.Length]);
    }

    private void UpdateLegend()
    {
        if (_legend is null)
        {
            return;
        }

        _legend.Items.Clear();
        var seriesList = Series?.ToList() ?? [];
        for (int i = 0; i < seriesList.Count; i++)
        {
            var entry = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                Margin = new Thickness(0, 0, 14, 4),
                VerticalAlignment = VerticalAlignment.Center,
            };
            entry.Children.Add(new System.Windows.Shapes.Ellipse
            {
                Width = 10,
                Height = 10,
                Fill = SeriesBrush(i),
                VerticalAlignment = VerticalAlignment.Center,
            });
            entry.Children.Add(new TextBlock
            {
                Text = seriesList[i].Name,
                Margin = new Thickness(6, 0, 0, 0),
                FontSize = 12,
                Foreground = TryFindResource("BasaltoBrushChartText") as Brush ?? TryFindResource("BasaltoBrushOnSurfaceSecondary") as Brush ?? Brushes.Gray,
                VerticalAlignment = VerticalAlignment.Center,
            });
            _legend.Items.Add(entry);
        }
    }

    private void DrawChart(DrawingContext dc, Size size)
    {
        if (size.Width <= 2 || size.Height <= 2)
        {
            return;
        }

        double strokeWidth = GetResourceDouble("BasaltoChartStrokeWidth", 2.0);
        double pointRadius = GetResourceDouble("BasaltoChartPointRadius", 3.0);
        double areaOpacity = GetResourceDouble("BasaltoChartAreaFillOpacity", 0.18);
        if (areaOpacity <= 0 || areaOpacity > 1)
        {
            areaOpacity = 0.18;
        }

        Brush axisBrush = TryFindResource("BasaltoBrushChartAxis") as Brush
            ?? TryFindResource("BasaltoBrushBorderStrong") as Brush
            ?? Brushes.Gray;
        Brush gridBrush = TryFindResource("BasaltoBrushChartGrid") as Brush
            ?? TryFindResource("BasaltoBrushBorderHairline") as Brush
            ?? Brushes.LightGray;
        Brush tickBrush = TryFindResource("BasaltoBrushChartTickLabel") as Brush
            ?? TryFindResource("BasaltoBrushOnSurfaceSecondary") as Brush
            ?? Brushes.Gray;

        double left = 42;
        double right = 8;
        double top = 8;
        double bottom = 24;
        double plotWidth = size.Width - left - right;
        double plotHeight = size.Height - top - bottom;
        if (plotWidth <= 4 || plotHeight <= 4)
        {
            return;
        }

        var plot = new Rect(left, top, plotWidth, plotHeight);
        double pixelsPerDip = VisualTreeHelper.GetDpi(this).PixelsPerDip;

        var axisPen = new Pen(axisBrush, 1);
        var gridPen = new Pen(gridBrush, 1) { DashStyle = new DashStyle([2, 3], 0) };

        var seriesList = Series?.ToList() ?? [];
        var allPoints = seriesList.SelectMany(s => s.Points).ToList();
        bool hasData = allPoints.Count > 0;

        double minX = 0;
        double maxX = 1;
        double minY = 0;
        double maxY = 1;
        if (hasData)
        {
            minX = allPoints.Min(p => p.X);
            maxX = allPoints.Max(p => p.X);
            minY = allPoints.Min(p => p.Y);
            maxY = allPoints.Max(p => p.Y);
            if (minX == maxX)
            {
                minX -= 1;
                maxX += 1;
            }
            if (minY == maxY)
            {
                minY -= 1;
                maxY += 1;
            }
        }

        const int gridLines = 4;
        for (int i = 1; i <= gridLines; i++)
        {
            double y = plot.Top + plotHeight * i / (gridLines + 1);
            dc.DrawLine(gridPen, new Point(plot.Left, y), new Point(plot.Right, y));
        }

        if (hasData)
        {
            for (int i = 0; i <= gridLines; i++)
            {
                double value = maxY - (maxY - minY) * i / gridLines;
                double y = plot.Top + plotHeight * i / gridLines;
                var label = new FormattedText(
                    value.ToString("0.##", CultureInfo.CurrentCulture),
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"),
                    10,
                    tickBrush,
                    pixelsPerDip);
                dc.DrawText(label, new Point(Math.Max(0, plot.Left - label.Width - 6), y - label.Height / 2));
            }
        }

        dc.DrawLine(axisPen, new Point(plot.Left, plot.Top), new Point(plot.Left, plot.Bottom));
        dc.DrawLine(axisPen, new Point(plot.Left, plot.Bottom), new Point(plot.Right, plot.Bottom));

        if (hasData)
        {
            for (int i = 0; i <= 2; i++)
            {
                double value = minX + (maxX - minX) * i / 2;
                double x = plot.Left + plotWidth * i / 2;
                var label = new FormattedText(
                    value.ToString("0.##", CultureInfo.CurrentCulture),
                    CultureInfo.CurrentCulture,
                    FlowDirection.LeftToRight,
                    new Typeface("Segoe UI"),
                    10,
                    tickBrush,
                    pixelsPerDip);
                double lx = Math.Clamp(x - label.Width / 2, plot.Left - 8, plot.Right - label.Width);
                dc.DrawText(label, new Point(lx, plot.Bottom + 6));
            }
        }

        if (!hasData)
        {
            return;
        }

        var linePen = new Pen(axisBrush, 1);
        _ = linePen;
        var plotClip = new RectangleGeometry(plot);
        dc.PushClip(plotClip);
        try
        {
            for (int s = 0; s < seriesList.Count; s++)
            {
                ChartSeries series = seriesList[s];
                var points = series.Points.ToList();
                if (points.Count == 0)
                {
                    continue;
                }

                Brush brush = SeriesBrush(s);
                var pen = new Pen(brush, strokeWidth)
                {
                    LineJoin = PenLineJoin.Round,
                    StartLineCap = PenLineCap.Round,
                    EndLineCap = PenLineCap.Round,
                };

                switch (Kind)
                {
                    case ChartKind.Area:
                        DrawArea(dc, points, plot, minX, maxX, minY, maxY, brush, pen, areaOpacity);
                        break;
                    case ChartKind.Column:
                        DrawColumns(dc, points, plot, minY, maxY, brush, s, seriesList.Count);
                        break;
                    case ChartKind.Bar:
                        DrawBars(dc, points, plot, minX, maxX, brush, s, seriesList.Count);
                        break;
                    case ChartKind.Line:
                    default:
                        DrawLine(dc, points, plot, minX, maxX, minY, maxY, brush, pen, pointRadius);
                        break;
                }
            }
        }
        finally
        {
            dc.Pop();
        }
    }

    private static Point MapPoint(ChartPoint point, Rect plot, double minX, double maxX, double minY, double maxY)
    {
        double x = plot.Left + (point.X - minX) / (maxX - minX) * plot.Width;
        double y = plot.Bottom - (point.Y - minY) / (maxY - minY) * plot.Height;
        return new Point(x, y);
    }

    private static void DrawLine(DrawingContext dc, List<ChartPoint> points, Rect plot, double minX, double maxX, double minY, double maxY, Brush brush, Pen pen, double radius)
    {
        var mapped = points.Select(p => MapPoint(p, plot, minX, maxX, minY, maxY)).ToList();
        if (mapped.Count > 1)
        {
            var geometry = new StreamGeometry();
            using (StreamGeometryContext ctx = geometry.Open())
            {
                ctx.BeginFigure(mapped[0], false, false);
                ctx.PolyLineTo(mapped.Skip(1).ToList(), true, true);
            }
            geometry.Freeze();
            dc.DrawGeometry(null, pen, geometry);
        }

        foreach (Point point in mapped)
        {
            dc.DrawEllipse(brush, null, point, radius, radius);
        }
    }

    private static void DrawArea(DrawingContext dc, List<ChartPoint> points, Rect plot, double minX, double maxX, double minY, double maxY, Brush brush, Pen pen, double fillOpacity)
    {
        var mapped = points.Select(p => MapPoint(p, plot, minX, maxX, minY, maxY)).ToList();
        if (mapped.Count == 0)
        {
            return;
        }

        var fillGeometry = new StreamGeometry();
        using (StreamGeometryContext ctx = fillGeometry.Open())
        {
            ctx.BeginFigure(new Point(mapped[0].X, plot.Bottom), true, true);
            ctx.PolyLineTo(mapped, true, true);
            ctx.LineTo(new Point(mapped[^1].X, plot.Bottom), true, false);
        }
        fillGeometry.Freeze();

        Brush fillBrush = brush;
        if (brush is SolidColorBrush solid)
        {
            var translucent = new SolidColorBrush(solid.Color) { Opacity = fillOpacity };
            translucent.Freeze();
            fillBrush = translucent;
        }
        dc.DrawGeometry(fillBrush, null, fillGeometry);

        if (mapped.Count > 1)
        {
            var lineGeometry = new StreamGeometry();
            using (StreamGeometryContext ctx = lineGeometry.Open())
            {
                ctx.BeginFigure(mapped[0], false, false);
                ctx.PolyLineTo(mapped.Skip(1).ToList(), true, true);
            }
            lineGeometry.Freeze();
            dc.DrawGeometry(null, pen, lineGeometry);
        }
    }

    private static void DrawColumns(DrawingContext dc, List<ChartPoint> points, Rect plot, double minY, double maxY, Brush brush, int seriesIndex, int seriesCount)
    {
        double slot = plot.Width / Math.Max(1, points.Count);
        double barWidth = Math.Max(1, slot * 0.72 / Math.Max(1, seriesCount));
        double groupOffset = slot * 0.14 + (slot * 0.72 - barWidth * seriesCount) / 2;

        for (int i = 0; i < points.Count; i++)
        {
            double height = (points[i].Y - minY) / (maxY - minY) * plot.Height;
            if (height <= 0)
            {
                continue;
            }

            double x = plot.Left + i * slot + groupOffset + seriesIndex * barWidth;
            var bar = new Rect(x, plot.Bottom - height, Math.Max(1, barWidth - 1), height);
            dc.DrawRoundedRectangle(brush, null, bar, 2, 2);
        }
    }

    private static void DrawBars(DrawingContext dc, List<ChartPoint> points, Rect plot, double minX, double maxX, Brush brush, int seriesIndex, int seriesCount)
    {
        double slot = plot.Height / Math.Max(1, points.Count);
        double barHeight = Math.Max(1, slot * 0.72 / Math.Max(1, seriesCount));
        double groupOffset = slot * 0.14 + (slot * 0.72 - barHeight * seriesCount) / 2;

        for (int i = 0; i < points.Count; i++)
        {
            double width = (points[i].X - minX) / (maxX - minX) * plot.Width;
            if (width <= 0)
            {
                continue;
            }

            double y = plot.Top + i * slot + groupOffset + seriesIndex * barHeight;
            var bar = new Rect(plot.Left, y, width, Math.Max(1, barHeight - 1));
            dc.DrawRoundedRectangle(brush, null, bar, 2, 2);
        }
    }

    private double GetResourceDouble(string key, double fallback)
    {
        return TryFindResource(key) is double value ? value : fallback;
    }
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
