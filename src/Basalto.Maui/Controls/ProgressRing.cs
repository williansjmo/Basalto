using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled circular progress indicator (ring) for determinate and indeterminate states.
/// </summary>
public class ProgressRing : GraphicsView, IDrawable
{
    /// <summary>Identifies the <see cref="Minimum"/> bindable property.</summary>
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(
        nameof(Minimum),
        typeof(int),
        typeof(ProgressRing),
        0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Maximum"/> bindable property.</summary>
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(
        nameof(Maximum),
        typeof(int),
        typeof(ProgressRing),
        100,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(int),
        typeof(ProgressRing),
        0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsIndeterminate"/> bindable property.</summary>
    public static readonly BindableProperty IsIndeterminateProperty = BindableProperty.Create(
        nameof(IsIndeterminate),
        typeof(bool),
        typeof(ProgressRing),
        false,
        propertyChanged: OnIndeterminateChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ProgressRingSize),
        typeof(ProgressRing),
        ProgressRingSize.Medium,
        propertyChanged: OnSizeChanged);

    private IDispatcherTimer? _timer;
    private float _angle;
    private bool _loaded;

    /// <summary>Initializes a new instance of the <see cref="ProgressRing"/> class.</summary>
    public ProgressRing()
    {
        Drawable = this;
        Loaded += OnLoaded;
        Unloaded += OnUnloaded;
        ThemeHelper.Attach(this, ApplyTheme);
    }

    /// <summary>Gets or sets the minimum value of the range.</summary>
    public int Minimum
    {
        get => (int)GetValue(MinimumProperty);
        set => SetValue(MinimumProperty, value);
    }

    /// <summary>Gets or sets the maximum value of the range.</summary>
    public int Maximum
    {
        get => (int)GetValue(MaximumProperty);
        set => SetValue(MaximumProperty, value);
    }

    /// <summary>Gets or sets the current position within the range.</summary>
    public int Value
    {
        get => (int)GetValue(ValueProperty);
        set => SetValue(ValueProperty, Clamp(value));
    }

    /// <summary>Gets or sets whether the progress ring shows an indeterminate animation.</summary>
    public bool IsIndeterminate
    {
        get => (bool)GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    /// <summary>Gets or sets the progress ring size.</summary>
    public ProgressRingSize Size
    {
        get => (ProgressRingSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float width = dirtyRect.Width;
        float height = dirtyRect.Height;
        float size = Math.Min(width, height);
        if (size <= 0)
        {
            return;
        }

        float stroke = Size switch
        {
            ProgressRingSize.Small => 3,
            ProgressRingSize.Large => 6,
            _ => 4,
        };

        float radius = (size - stroke) / 2f;
        float cx = width / 2f;
        float cy = height / 2f;
        float left = cx - radius;
        float top = cy - radius;
        float diameter = radius * 2f;

        canvas.StrokeSize = stroke;
        canvas.StrokeLineCap = LineCap.Round;
        canvas.StrokeColor = ThemeColors.SurfaceSunken;
        canvas.DrawEllipse(left, top, diameter, diameter);

        canvas.StrokeColor = ThemeColors.AccentDefault;
        if (IsIndeterminate)
        {
            if (MotionPreferences.IsReducedMotionEnabled)
            {
                canvas.DrawArc(left, top, diameter, diameter, -90f, 0f, true, false);
            }
            else
            {
                float start = -90f + _angle;
                canvas.DrawArc(left, top, diameter, diameter, start, start + 90f, true, false);
            }

            return;
        }

        float progress = GetProgress();
        if (progress <= 0)
        {
            return;
        }

        if (progress >= 1f)
        {
            canvas.DrawEllipse(left, top, diameter, diameter);
            return;
        }

        float sweep = 360f * progress;
        canvas.DrawArc(left, top, diameter, diameter, -90f, -90f + sweep, true, false);
    }

    private float GetProgress()
    {
        int min = Math.Min(Minimum, Maximum);
        int max = Math.Max(Minimum, Maximum);
        int range = max - min;
        if (range <= 0)
        {
            return 0;
        }

        int value = Math.Clamp(Value, min, max);
        return (float)((value - min) / (double)range);
    }

    private int Clamp(int value)
    {
        int min = Math.Min(Minimum, Maximum);
        int max = Math.Max(Minimum, Maximum);
        return Math.Clamp(value, min, max);
    }

    private void ApplyTheme()
    {
        double dimension = Size switch
        {
            ProgressRingSize.Small => 24,
            ProgressRingSize.Large => 56,
            _ => 40,
        };

        WidthRequest = dimension;
        HeightRequest = dimension;
        UpdateSemantics();
        Invalidate();
    }

    private void UpdateSemantics()
    {
        if (IsIndeterminate)
        {
            SemanticProperties.SetDescription(this, "Progress: indeterminate");
            return;
        }

        int percent = (int)Math.Round(GetProgress() * 100);
        SemanticProperties.SetDescription(this, $"Progress: {percent.ToString(CultureInfo.InvariantCulture)}%");
    }

    private void OnLoaded(object? sender, EventArgs e)
    {
        _loaded = true;
        if (IsIndeterminate)
        {
            StartAnimation();
        }
    }

    private void OnUnloaded(object? sender, EventArgs e)
    {
        _loaded = false;
        StopAnimation();
    }

    private void StartAnimation()
    {
        if (MotionPreferences.IsReducedMotionEnabled)
        {
            StopAnimation();
            return;
        }

        if (_timer is null)
        {
            _timer = Dispatcher.CreateTimer();
            _timer.Interval = TimeSpan.FromMilliseconds(50);
            _timer.Tick += OnTick;
        }

        _timer.Start();
    }

    private void StopAnimation()
    {
        _timer?.Stop();
        _angle = 0;
        Invalidate();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (MotionPreferences.IsReducedMotionEnabled)
        {
            StopAnimation();
            return;
        }

        _angle = (_angle + 9f) % 360f;
        Invalidate();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var ring = (ProgressRing)bindable;
        ring.UpdateSemantics();
        ring.Invalidate();
    }

    private static void OnIndeterminateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var ring = (ProgressRing)bindable;
        if ((bool)newValue && ring._loaded)
        {
            ring.StartAnimation();
        }
        else
        {
            ring.StopAnimation();
        }

        ring.UpdateSemantics();
        ring.Invalidate();
    }

    private static void OnSizeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ProgressRing)bindable).ApplyTheme();
    }
}
