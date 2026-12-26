using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A rating control with star-based input, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_StarsPanel", Type = typeof(ItemsControl))]
public class Rating : Control
{
    static Rating()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Rating), new FrameworkPropertyMetadata(typeof(Rating)));
    }

    private ItemsControl? _starsPanel;

    /// <summary>Gets or sets the current rating value (0 to <see cref="Max"/>).</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(double), typeof(Rating),
            new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>Gets or sets the current rating value (0 to <see cref="Max"/>).</summary>
    public double Value
    {
        get => (double)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the maximum number of stars.</summary>
    public static readonly DependencyProperty MaxProperty =
        DependencyProperty.Register(nameof(Max), typeof(int), typeof(Rating),
            new PropertyMetadata(5, OnMaxChanged));

    /// <summary>Gets or sets the maximum number of stars.</summary>
    public int Max
    {
        get => (int)GetValue(MaxProperty);
        set => SetValue(MaxProperty, value);
    }

    /// <summary>Gets or sets the visual density.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(RatingSize), typeof(Rating),
            new PropertyMetadata(RatingSize.Medium, OnSizeChanged));

    /// <summary>Gets or sets the visual density.</summary>
    public RatingSize Size
    {
        get => (RatingSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets whether the rating is read-only.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(Rating),
            new PropertyMetadata(false));

    /// <summary>Gets or sets whether the rating is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    private readonly ObservableCollection<RatingStar> _stars = new();

    /// <summary>Initializes a new instance of the <see cref="Rating"/> class.</summary>
    public Rating()
    {
        RebuildStars();
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _starsPanel = GetTemplateChild("PART_StarsPanel") as ItemsControl;
        if (_starsPanel is not null)
        {
            _starsPanel.ItemsSource = _stars;
            _starsPanel.RemoveHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnStarClick));
            _starsPanel.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnStarClick));
        }

        UpdateStars();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var rating = (Rating)d;
        double clamped = Math.Clamp(rating.Value, 0, Math.Max(0, rating.Max));
        if (Math.Abs(clamped - rating.Value) > 0.0001)
        {
            rating.Value = clamped;
            return;
        }

        rating.UpdateStars();
    }

    private static void OnMaxChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var rating = (Rating)d;
        rating.RebuildStars();
        rating.Value = Math.Clamp(rating.Value, 0, Math.Max(0, rating.Max));
        rating.UpdateStars();
    }

    private static void OnSizeChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is Rating rating)
        {
            rating.UpdateStars();
        }
    }

    private void RebuildStars()
    {
        _stars.Clear();
        for (int i = 1; i <= Max; i++)
        {
            _stars.Add(new RatingStar(i));
        }
        UpdateStars();
    }

    private double ResolveStarSize()
    {
        return Size switch
        {
            RatingSize.Small => 16,
            RatingSize.Large => 32,
            _ => TryFindResource("BasaltoRatingStarSize") is double size && size > 0 ? size : 24,
        };
    }

    private void UpdateStars()
    {
        double starSize = ResolveStarSize();
        foreach (RatingStar star in _stars)
        {
            star.StarSize = starSize;
            star.IsFilled = Value >= star.Index;
            star.IsHalf = Value > star.Index - 1 && Value < star.Index;
        }
    }

    private void OnStarClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        if (e.OriginalSource is FrameworkElement element && element.DataContext is RatingStar star)
        {
            Focus();
            Value = star.Index;
        }
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        double next = Value;
        switch (e.Key)
        {
            case Key.Left:
            case Key.Down:
                next = Math.Max(0, Math.Floor(Value - 1));
                break;
            case Key.Right:
            case Key.Up:
                next = Math.Min(Max, Math.Floor(Value) + 1);
                break;
            case Key.Home:
                next = 0;
                break;
            case Key.End:
                next = Max;
                break;
            default:
                return;
        }

        Value = next;
        e.Handled = true;
    }
}

internal sealed class RatingStar : INotifyPropertyChanged
{
    private bool _isFilled;
    private bool _isHalf;
    private double _starSize = 24;

    public RatingStar(int index)
    {
        Index = index;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public int Index { get; }

    public bool IsFilled
    {
        get => _isFilled;
        set
        {
            if (_isFilled != value)
            {
                _isFilled = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsFilled)));
            }
        }
    }

    public bool IsHalf
    {
        get => _isHalf;
        set
        {
            if (_isHalf != value)
            {
                _isHalf = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsHalf)));
            }
        }
    }

    public double StarSize
    {
        get => _starSize;
        set
        {
            if (Math.Abs(_starSize - value) > 0.001)
            {
                _starSize = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StarSize)));
            }
        }
    }
}
