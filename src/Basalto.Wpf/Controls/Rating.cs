using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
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
            new PropertyMetadata(RatingSize.Medium));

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
        for (int i = 1; i <= Max; i++)
        {
            _stars.Add(new RatingStar(i));
        }
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        _starsPanel = GetTemplateChild("PART_StarsPanel") as ItemsControl;
        _starsPanel!.ItemsSource = _stars;
        UpdateStars();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var rating = (Rating)d;
        rating.Value = Math.Clamp(rating.Value, 0, rating.Max);
        rating.UpdateStars();
    }

    private static void OnMaxChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var rating = (Rating)d;
        rating._stars.Clear();
        for (int i = 1; i <= rating.Max; i++)
        {
            rating._stars.Add(new RatingStar(i));
        }
        rating._starsPanel!.ItemsSource = rating._stars;
        rating.UpdateStars();
    }

    private void UpdateStars()
    {
        foreach (var star in _stars)
        {
            star.IsFilled = Value >= star.Index;
            star.IsHalf = Value > star.Index - 1 && Value < star.Index;
        }
    }

    private sealed class RatingStar : DependencyObject
    {
        public RatingStar(int index)
        {
            Index = index;
        }

        public int Index { get; }

        public bool IsFilled
        {
            get => (bool)GetValue(IsFilledProperty);
            set => SetValue(IsFilledProperty, value);
        }

        public static readonly DependencyProperty IsFilledProperty =
            DependencyProperty.Register(nameof(IsFilled), typeof(bool), typeof(RatingStar),
                new PropertyMetadata(false));

        public bool IsHalf
        {
            get => (bool)GetValue(IsHalfProperty);
            set => SetValue(IsHalfProperty, value);
        }

        public static readonly DependencyProperty IsHalfProperty =
            DependencyProperty.Register(nameof(IsHalf), typeof(bool), typeof(RatingStar),
                new PropertyMetadata(false));
    }
}
