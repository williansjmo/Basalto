using System.Globalization;
using Basalto.Core.Controls;
using Microsoft.Maui.Dispatching;
using Microsoft.Maui.Graphics;

namespace Basalto.Maui.Controls;

/// <summary>
/// A styled linear progress indicator for determinate and indeterminate states.
/// </summary>
public class ProgressBar : GraphicsView, IDrawable
{
    /// <summary>Identifies the <see cref="Minimum"/> bindable property.</summary>
    public static readonly BindableProperty MinimumProperty = BindableProperty.Create(
        nameof(Minimum),
        typeof(int),
        typeof(ProgressBar),
        0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Maximum"/> bindable property.</summary>
    public static readonly BindableProperty MaximumProperty = BindableProperty.Create(
        nameof(Maximum),
        typeof(int),
        typeof(ProgressBar),
        100,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="Value"/> bindable property.</summary>
    public static readonly BindableProperty ValueProperty = BindableProperty.Create(
        nameof(Value),
        typeof(int),
        typeof(ProgressBar),
        0,
        propertyChanged: OnVisualPropertyChanged);

    /// <summary>Identifies the <see cref="IsIndeterminate"/> bindable property.</summary>
    public static readonly BindableProperty IsIndeterminateProperty = BindableProperty.Create(
        nameof(IsIndeterminate),
        typeof(bool),
        typeof(ProgressBar),
        false,
        propertyChanged: OnIndeterminateChanged);

    /// <summary>Identifies the <see cref="Size"/> bindable property.</summary>
    public static readonly BindableProperty SizeProperty = BindableProperty.Create(
        nameof(Size),
        typeof(ProgressBarSize),
        typeof(ProgressBar),
        ProgressBarSize.Medium,
        propertyChanged: OnSizeChanged);

    private IDispatcherTimer? _timer;
    private float _offset;
    private bool _loaded;

    /// <summary>Initializes a new instance of the <see cref="ProgressBar"/> class.</summary>
    public ProgressBar()
    {
        Drawable = this;
        WidthRequest = 220;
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

    /// <summary>Gets or sets whether the progress bar shows an indeterminate animation.</summary>
    public bool IsIndeterminate
    {
        get => (bool)GetValue(IsIndeterminateProperty);
        set => SetValue(IsIndeterminateProperty, value);
    }

    /// <summary>Gets or sets the progress bar size.</summary>
    public ProgressBarSize Size
    {
        get => (ProgressBarSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <inheritdoc />
    public void Draw(ICanvas canvas, RectF dirtyRect)
    {
        float width = dirtyRect.Width;
        float height = dirtyRect.Height;
        if (width <= 0 || height <= 0)
        {
            return;
        }

        float radius = height / 2f;
        canvas.FillColor = ThemeColors.SurfaceSunken;
        canvas.FillRoundedRectangle(0, 0, width, height, radius);

        canvas.FillColor = ThemeColors.AccentDefault;
        if (IsIndeterminate)
        {
            float indicatorWidth = Math.Max(height, width / 3f);
            float x = MotionPreferences.IsReducedMotionEnabled
                ? (width - indicatorWidth) / 2f
                : _offset - indicatorWidth;
            canvas.SaveState();
            canvas.ClipRectangle(0, 0, width, height);
            canvas.FillRoundedRectangle(x, 0, indicatorWidth, height, radius);
            canvas.RestoreState();
            return;
        }

        float progress = GetProgress();
        float fillWidth = width * progress;
        if (fillWidth > 0)
        {
            float fillRadius = Math.Min(radius, fillWidth / 2f);
            canvas.FillRoundedRectangle(0, 0, fillWidth, height, fillRadius);
        }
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
        HeightRequest = Size switch
        {
            ProgressBarSize.Small => 4,
            ProgressBarSize.Large => 12,
            _ => 8,
        };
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
        _offset = 0;
        Invalidate();
    }

    private void OnTick(object? sender, EventArgs e)
    {
        if (MotionPreferences.IsReducedMotionEnabled)
        {
            StopAnimation();
            return;
        }

        float width = (float)Math.Max(Width, 220);
        float indicatorWidth = Math.Max(12f, width / 3f);
        _offset += Math.Max(4f, width / 60f);
        if (_offset > width + indicatorWidth)
        {
            _offset = -indicatorWidth;
        }

        Invalidate();
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var progressBar = (ProgressBar)bindable;
        progressBar.UpdateSemantics();
        progressBar.Invalidate();
    }

    private static void OnIndeterminateChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var progressBar = (ProgressBar)bindable;
        if ((bool)newValue && progressBar._loaded)
        {
            progressBar.StartAnimation();
        }
        else
        {
            progressBar.StopAnimation();
        }

        progressBar.UpdateSemantics();
        progressBar.Invalidate();
    }

    private static void OnSizeChanged(BindableObject bindable, object oldValue, object newValue)
    {
        ((ProgressBar)bindable).ApplyTheme();
    }
}
