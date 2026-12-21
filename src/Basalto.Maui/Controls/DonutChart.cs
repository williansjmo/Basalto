using System.Text;
using Basalto.Core.Charts;
using Basalto.Maui.Rendering;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A donut (ring) chart with slices, legend and title rendered from Basalto.Core layouts.
/// </summary>
public class DonutChart : GraphicsView, IDrawable
{
    /// <summary>Identifies the <see cref="Slices"/> bindable property.</summary>
    public static readonly BindableProperty SlicesProperty = BindableProperty.Create(
        nameof(Slices),
        typeof(IEnumerable<DonutSlice>),
        typeof(DonutChart),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Title"/> bindable property.</summary>
    public static readonly BindableProperty TitleProperty = BindableProperty.Create(
        nameof(Title),
        typeof(string),
        typeof(DonutChart),
        null,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="InnerRadiusRatio"/> bindable property.</summary>
    public static readonly BindableProperty InnerRadiusRatioProperty = BindableProperty.Create(
        nameof(InnerRadiusRatio),
        typeof(double),
        typeof(DonutChart),
        DonutChartLayoutOptions.DefaultInnerRadiusRatio,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="GapDegrees"/> bindable property.</summary>
    public static readonly BindableProperty GapDegreesProperty = BindableProperty.Create(
        nameof(GapDegrees),
        typeof(double),
        typeof(DonutChart),
        DonutChartLayoutOptions.DefaultGapDegrees,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="StartAngleDegrees"/> bindable property.</summary>
    public static readonly BindableProperty StartAngleDegreesProperty = BindableProperty.Create(
        nameof(StartAngleDegrees),
        typeof(double),
        typeof(DonutChart),
        DonutChartLayoutOptions.DefaultStartAngleDegrees,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Initializes a new instance of the <see cref="DonutChart"/> class.</summary>
    public DonutChart()
    {
        Drawable = this;
        WidthRequest = 300;
        HeightRequest = 300;
        SizeChanged += (_, _) => RefreshGeometry();
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the donut slices.</summary>
    public IEnumerable<DonutSlice>? Slices
    {
        get => (IEnumerable<DonutSlice>?)GetValue(SlicesProperty);
        set => SetValue(SlicesProperty, value);
    }

    /// <summary>Gets or sets the chart title.</summary>
    public string? Title
    {
        get => (string?)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    /// <summary>Gets or sets the inner radius ratio in the (0, 1) interval.</summary>
    public double InnerRadiusRatio
    {
        get => (double)GetValue(InnerRadiusRatioProperty);
        set => SetValue(InnerRadiusRatioProperty, value);
    }

    /// <summary>Gets or sets the angular gap between slices in degrees.</summary>
    public double GapDegrees
    {
        get => (double)GetValue(GapDegreesProperty);
        set => SetValue(GapDegreesProperty, value);
    }

    /// <summary>Gets or sets the starting angle in degrees.</summary>
    public double StartAngleDegrees
    {
        get => (double)GetValue(StartAngleDegreesProperty);
        set => SetValue(StartAngleDegreesProperty, value);
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        DonutChartLayout? layout = CreateLayout(dirtyRect.Width, dirtyRect.Height);
        if (layout is null)
        {
            return;
        }

        try
        {
            MauiSceneRenderer.Draw(canvas, DonutChartSceneBuilder.Build(layout));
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
        double width = Width > 0 ? Width : 300;
        double height = Height > 0 ? Height : 300;
        DonutChartLayout? layout = CreateLayout(width, height);
        if (layout is null)
        {
            SemanticProperties.SetDescription(this, Title ?? "Donut chart");
            return;
        }

        try
        {
            DonutChartAccessibilitySummary summary = DonutChartAccessibilitySummary.Create(layout);
            SemanticProperties.SetDescription(this, BuildDescription(summary));
        }
        catch (ArgumentException)
        {
            SemanticProperties.SetDescription(this, Title ?? "Donut chart");
        }
    }

    private DonutChartLayout? CreateLayout(double width, double height)
    {
        if (!double.IsFinite(width) || width <= 0 || !double.IsFinite(height) || height <= 0)
        {
            return null;
        }

        try
        {
            double ratio = double.IsFinite(InnerRadiusRatio) && InnerRadiusRatio is > 0 and < 1
                ? InnerRadiusRatio
                : DonutChartLayoutOptions.DefaultInnerRadiusRatio;
            double gap = double.IsFinite(GapDegrees) && GapDegrees is >= 0 and < 360
                ? GapDegrees
                : DonutChartLayoutOptions.DefaultGapDegrees;
            double start = double.IsFinite(StartAngleDegrees)
                ? StartAngleDegrees
                : DonutChartLayoutOptions.DefaultStartAngleDegrees;
            string? title = string.IsNullOrWhiteSpace(Title) ? null : Title;
            var model = new DonutChartModel(Slices ?? [], title);
            var options = new DonutChartLayoutOptions(ratio, gap, start);
            return DonutChartLayout.Create(model, width, height, options);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    private static string BuildDescription(DonutChartAccessibilitySummary summary)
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
        ((DonutChart)bindable).ApplyTheme();
    }
}
