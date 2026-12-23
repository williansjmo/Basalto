using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A tab bar with an active tab indicator, styled with Basalto tokens.
/// </summary>
[TemplatePart(Name = "PART_TabList", Type = typeof(ItemsControl))]
[TemplatePart(Name = "PART_Content", Type = typeof(ContentPresenter))]
public class Tabs : Control
{
    static Tabs()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(Tabs), new FrameworkPropertyMetadata(typeof(Tabs)));
    }

    private ItemsControl? _tabList;
    private ContentPresenter? _content;

    /// <summary>Gets or sets the tab labels.</summary>
    public static readonly DependencyProperty ItemsProperty =
        DependencyProperty.Register(nameof(Items), typeof(IList<string>), typeof(Tabs),
            new FrameworkPropertyMetadata(null, OnItemsChanged));

    /// <summary>Gets or sets the tab labels.</summary>
    public IList<string> Items
    {
        get => (IList<string>)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>Gets or sets the active tab label.</summary>
    public static readonly DependencyProperty SelectedValueProperty =
        DependencyProperty.Register(nameof(SelectedValue), typeof(string), typeof(Tabs),
            new FrameworkPropertyMetadata(null, OnSelectedValueChanged));

    /// <summary>Gets or sets the active tab label.</summary>
    public string? SelectedValue
    {
        get => (string?)GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    /// <summary>Gets or sets the content shown for the active tab.</summary>
    public static readonly DependencyProperty ContentProperty =
        DependencyProperty.Register(nameof(Content), typeof(object), typeof(Tabs), new PropertyMetadata(null));

    /// <summary>Gets or sets the content shown for the active tab.</summary>
    public object? Content
    {
        get => GetValue(ContentProperty);
        set => SetValue(ContentProperty, value);
    }

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    public static readonly DependencyProperty IsVerticalProperty =
        DependencyProperty.Register(nameof(IsVertical), typeof(bool), typeof(Tabs), new PropertyMetadata(false));

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    public bool IsVertical
    {
        get => (bool)GetValue(IsVerticalProperty);
        set => SetValue(IsVerticalProperty, value);
    }

    /// <summary>Gets or sets whether the tabs are disabled.</summary>
    public new static readonly DependencyProperty IsEnabledProperty = UIElement.IsEnabledProperty.AddOwner(typeof(Tabs));

    /// <summary>Raised when the active tab changes.</summary>
    public event EventHandler? SelectionChanged;

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _tabList = GetTemplateChild("PART_TabList") as ItemsControl;
        _content = GetTemplateChild("PART_Content") as ContentPresenter;

        if (_tabList is not null)
        {
            _tabList.MouseLeftButtonUp -= OnTabListMouseLeftButtonUp;
            _tabList.MouseLeftButtonUp += OnTabListMouseLeftButtonUp;
        }

        UpdateContent();
    }

    private static void OnItemsChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tabs = (Tabs)d;
        if (e.OldValue is INotifyCollectionChanged oldColl)
        {
            oldColl.CollectionChanged -= tabs.OnItemsCollectionChanged;
        }

        if (e.NewValue is INotifyCollectionChanged newColl)
        {
            newColl.CollectionChanged += tabs.OnItemsCollectionChanged;
        }

        tabs.UpdateContent();
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => UpdateContent();

    private static void OnSelectedValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var tabs = (Tabs)d;
        tabs.UpdateContent();
        tabs.SelectionChanged?.Invoke(tabs, EventArgs.Empty);
    }

    private void OnTabListMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!IsEnabled)
        {
            return;
        }

        if (e.OriginalSource is FrameworkElement element && element.DataContext is string label)
        {
            SelectedValue = label;
        }
    }

    private void UpdateContent()
    {
        if (_content is not null)
        {
            _content.Content = Content;
        }
    }
}
