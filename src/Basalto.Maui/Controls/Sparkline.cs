using System.Text;
using Basalto.Core.Charts;
using Basalto.Maui.Rendering;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A compact sparkline chart (line, area or column) without axes.
/// </summary>
public class Sparkline : GraphicsView, IDrawable
{
    /// <summary>Identifies the <see cref="Values"/> bindable property.</summary>
    public static readonly BindableProperty ValuesProperty = BindableProperty.Create(
        nameof(Values),
        typeof(IEnumerable<double>),
        typeof(Sparkline),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Kind"/> bindable property.</summary>
    public static readonly BindableProperty KindProperty = BindableProperty.Create(
        nameof(Kind),
        typeof(SparklineKind),
        typeof(Sparkline),
        SparklineKind.Line,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="StrokeWidth"/> bindable property.</summary>
    public static readonly BindableProperty StrokeWidthProperty = BindableProperty.Create(
        nameof(StrokeWidth),
        typeof(double),
        typeof(Sparkline),
        SparklineLayoutOptions.DefaultStrokeWidth,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="BarGapRatio"/> bindable property.</summary>
    public static readonly BindableProperty BarGapRatioProperty = BindableProperty.Create(
        nameof(BarGapRatio),
        typeof(double),
        typeof(Sparkline),
        SparklineLayoutOptions.DefaultBarGapRatio,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Initializes a new instance of the <see cref="Sparkline"/> class.</summary>
    public Sparkline()
    {
        Drawable = this;
        WidthRequest = 200;
        HeightRequest = 48;
        SizeChanged += (_, _) => RefreshGeometry();
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the sparkline values.</summary>
    public IEnumerable<double>? Values
    {
        get => (IEnumerable<double>?)GetValue(ValuesProperty);
        set => SetValue(ValuesProperty, value);
    }

    /// <summary>Gets or sets the sparkline kind (Line, Area or Column).</summary>
    public SparklineKind Kind
    {
        get => (SparklineKind)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>Gets or sets the stroke width for line and area sparklines.</summary>
    public double StrokeWidth
    {
        get => (double)GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    /// <summary>Gets or sets the gap ratio between adjacent columns (0 to 1).</summary>
    public double BarGapRatio
    {
        get => (double)GetValue(BarGapRatioProperty);
        set => SetValue(BarGapRatioProperty, value);
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        SparklineLayout? layout = CreateLayout(dirtyRect.Width, dirtyRect.Height);
        if (layout is null)
        {
            return;
        }

        try
        {
            MauiSceneRenderer.Draw(canvas, SparklineSceneBuilder.Build(layout));
        }
        catch (ArgumentException)
        {
            // Invalid or degenerate dimensions are ignored until the next valid layout.
        }
    }

    private void ApplyTheme()
    {
        BackgroundColor = ThemeColors.SurfaceBase;
        UpdateSemantics();
        Invalidate();
    }

    private void RefreshGeometry()
    {
        UpdateSemantics();
        Invalidate();
    }

    private void UpdateSemantics()
    {
        double width = Width > 0 ? Width : 200;
        double height = Height > 0 ? Height : 48;
        SparklineLayout? layout = CreateLayout(width, height);
        if (layout is null)
        {
            SemanticProperties.SetDescription(this, "Sparkline");
            return;
        }

        try
        {
            SparklineAccessibilitySummary summary = SparklineAccessibilitySummary.Create(layout);
            SemanticProperties.SetDescription(this, BuildDescription(summary));
        }
        catch (ArgumentException)
        {
            SemanticProperties.SetDescription(this, "Sparkline");
        }
    }

    private SparklineLayout? CreateLayout(double width, double height)
    {
        if (Values is null || !double.IsFinite(width) || width <= 0 || !double.IsFinite(height) || height <= 0)
        {
            return null;
        }

        try
        {
            SparklineKind kind = Enum.IsDefined(Kind) ? Kind : SparklineKind.Line;
            double strokeWidth = double.IsFinite(StrokeWidth) && StrokeWidth > 0
                ? StrokeWidth
                : SparklineLayoutOptions.DefaultStrokeWidth;
            double gap = double.IsFinite(BarGapRatio) && BarGapRatio is >= 0 and < 1
                ? BarGapRatio
                : SparklineLayoutOptions.DefaultBarGapRatio;
            var model = new SparklineModel(Values);
            var options = new SparklineLayoutOptions(kind, strokeWidth, gap);
            return SparklineLayout.Create(model, width, height, options);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static string BuildDescription(SparklineAccessibilitySummary summary)
    {
        var builder = new StringBuilder();
        builder.Append(summary.Title).Append(". ").Append(summary.Description);
        if (summary.HasRows)
        {
            builder.Append(' ').Append(summary.TableCaption).Append(": ");
            builder.Append(string.Join(", ", summary.ColumnHeaders)).Append(". ");
            foreach (ChartTableRow row in summary.Rows)
            {
                builder.Append(row.Header).Append(": ").Append(string.Join(", ", row.Values)).Append(". ");
            }
        }

        return builder.ToString().Trim();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((Sparkline)bindable).ApplyTheme();
    }
}
