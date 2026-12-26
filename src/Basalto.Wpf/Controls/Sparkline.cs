using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;
using Basalto.Wpf.Controls.Primitives;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A compact sparkline chart (line, area or column) without axes.
/// </summary>
[TemplatePart(Name = "PART_PlotArea", Type = typeof(PlotCanvas))]
public class Sparkline : Control
{
    private PlotCanvas? _plotArea;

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
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the sparkline kind (Line, Area, Column).</summary>
    public SparklineKind Kind
    {
        get => (SparklineKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Identifies the <see cref="Kind"/> dependency property.</summary>
    public static readonly DependencyProperty KindProperty =
        DependencyProperty.Register(nameof(Kind), typeof(SparklineKind), typeof(Sparkline),
            new FrameworkPropertyMetadata(SparklineKind.Line, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the stroke width for line and area sparklines.</summary>
    public double StrokeWidth
    {
        get => (double)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    /// <summary>Identifies the <see cref="StrokeWidth"/> dependency property.</summary>
    public static readonly DependencyProperty StrokeWidthProperty =
        DependencyProperty.Register(nameof(StrokeWidth), typeof(double), typeof(Sparkline),
            new FrameworkPropertyMetadata(2.0, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <summary>Gets or sets the gap ratio between columns (0-1).</summary>
    public double BarGapRatio
    {
        get => (double)GetValue(BarGapRatioProperty);
        set => SetValue(BarGapRatioProperty, value);
    }

    /// <summary>Identifies the <see cref="BarGapRatio"/> dependency property.</summary>
    public static readonly DependencyProperty BarGapRatioProperty =
        DependencyProperty.Register(nameof(BarGapRatio), typeof(double), typeof(Sparkline),
            new FrameworkPropertyMetadata(0.2, FrameworkPropertyMetadataOptions.AffectsRender, OnVisualChanged));

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _plotArea = GetTemplateChild("PART_PlotArea") as PlotCanvas;
        if (_plotArea is not null)
        {
            _plotArea.RenderAction = DrawSparkline;
            _plotArea.Refresh();
        }
    }

    private static void OnVisualChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Sparkline sparkline)
        {
            sparkline._plotArea?.Refresh();
        }
    }

    private void DrawSparkline(DrawingContext dc, Size size)
    {
        if (size.Width <= 2 || size.Height <= 2)
        {
            return;
        }

        var values = Values?.ToList() ?? [];
        if (values.Count == 0)
        {
            return;
        }

        Thickness margin = TryFindResource("BasaltoSparklineMargins") is Thickness t ? t : new Thickness(2);
        double left = margin.Left;
        double top = margin.Top;
        double right = size.Width - margin.Right;
        double bottom = size.Height - margin.Bottom;
        double width = right - left;
        double height = bottom - top;
        if (width <= 2 || height <= 2)
        {
            return;
        }

        double min = values.Min();
        double max = values.Max();
        if (Math.Abs(max - min) < 0.0001)
        {
            min -= 1;
            max += 1;
        }

        Brush stroke = Foreground is SolidColorBrush && !ReferenceEquals(Foreground, Brushes.Black) && Foreground != Brushes.Transparent
            ? Foreground
            : TryFindResource("BasaltoBrushSparklineSeries") as Brush
                ?? TryFindResource("BasaltoBrushAccentDefault") as Brush
                ?? Brushes.SteelBlue;

        double strokeWidth = StrokeWidth > 0
            ? StrokeWidth
            : TryFindResource("BasaltoSparklineStrokeWidth") is double tokenStroke && tokenStroke > 0 ? tokenStroke : 2.0;
        double areaOpacity = TryFindResource("BasaltoSparklineAreaFillOpacity") is double tokenArea && tokenArea > 0 && tokenArea <= 1 ? tokenArea : 0.18;

        double MapX(int index) => values.Count == 1 ? (left + right) / 2 : left + width * index / (values.Count - 1);
        double MapY(double value) => bottom - height * (value - min) / (max - min);

        switch (Kind)
        {
            case SparklineKind.Column:
                {
                    double gap = Math.Clamp(BarGapRatio > 0 ? BarGapRatio : TryFindResource("BasaltoSparklineBarGapRatio") is double tokenGap ? tokenGap : 0.2, 0, 0.9);
                    double slot = width / values.Count;
                    double barWidth = Math.Max(1, slot * (1 - gap));
                    double zeroY = bottom - height * (0 - min) / (max - min);
                    zeroY = Math.Clamp(zeroY, top, bottom);
                    for (int i = 0; i < values.Count; i++)
                    {
                        double x = left + i * slot + (slot - barWidth) / 2;
                        double y = MapY(values[i]);
                        double barTop = Math.Min(y, zeroY);
                        double barHeight = Math.Abs(zeroY - y);
                        if (barHeight < 1)
                        {
                            barHeight = 1;
                        }
                        dc.DrawRoundedRectangle(stroke, null, new Rect(x, barTop, barWidth, barHeight), 1, 1);
                    }
                    break;
                }
            case SparklineKind.Area:
                {
                    var points = values.Select((v, i) => new Point(MapX(i), MapY(v))).ToList();
                    if (points.Count == 1)
                    {
                        dc.DrawEllipse(stroke, null, points[0], strokeWidth, strokeWidth);
                        break;
                    }

                    var fill = new StreamGeometry();
                    using (StreamGeometryContext ctx = fill.Open())
                    {
                        ctx.BeginFigure(new Point(points[0].X, bottom), true, true);
                        ctx.PolyLineTo(points, true, true);
                        ctx.LineTo(new Point(points[^1].X, bottom), true, false);
                    }
                    fill.Freeze();
                    Brush fillBrush = stroke;
                    if (stroke is SolidColorBrush solid)
                    {
                        fillBrush = new SolidColorBrush(solid.Color) { Opacity = areaOpacity };
                        fillBrush.Freeze();
                    }
                    dc.DrawGeometry(fillBrush, null, fill);

                    var line = new StreamGeometry();
                    using (StreamGeometryContext ctx = line.Open())
                    {
                        ctx.BeginFigure(points[0], false, false);
                        ctx.PolyLineTo(points.Skip(1).ToList(), true, true);
                    }
                    line.Freeze();
                    var pen = new Pen(stroke, strokeWidth) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                    dc.DrawGeometry(null, pen, line);
                    break;
                }
            case SparklineKind.Line:
            default:
                {
                    var points = values.Select((v, i) => new Point(MapX(i), MapY(v))).ToList();
                    if (points.Count == 1)
                    {
                        dc.DrawEllipse(stroke, null, points[0], strokeWidth, strokeWidth);
                        break;
                    }

                    var line = new StreamGeometry();
                    using (StreamGeometryContext ctx = line.Open())
                    {
                        ctx.BeginFigure(points[0], false, false);
                        ctx.PolyLineTo(points.Skip(1).ToList(), true, true);
                    }
                    line.Freeze();
                    var pen = new Pen(stroke, strokeWidth) { LineJoin = PenLineJoin.Round, StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round };
                    dc.DrawGeometry(null, pen, line);
                    break;
                }
        }
    }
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
