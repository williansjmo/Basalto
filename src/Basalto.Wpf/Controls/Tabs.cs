using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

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
    private readonly ObservableCollection<TabEntry> _entries = new();
    private bool _syncing;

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
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSelectedValueChanged));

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
            _tabList.ItemsSource = _entries;
            _tabList.RemoveHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnTabClick));
            _tabList.AddHandler(ButtonBase.ClickEvent, new RoutedEventHandler(OnTabClick));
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
        if (!tabs._syncing)
        {
            tabs.SelectionChanged?.Invoke(tabs, EventArgs.Empty);
        }
    }

    private void OnTabClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled)
        {
            return;
        }

        if (e.OriginalSource is FrameworkElement element)
        {
            if (element.DataContext is TabEntry entry)
            {
                SelectedValue = entry.Label;
            }
            else if (element.DataContext is string label)
            {
                SelectedValue = label;
            }
        }
    }

    private void UpdateContent()
    {
        if (_content is not null)
        {
            _content.Content = Content;
        }

        var items = Items;
        if (items is null || items.Count == 0)
        {
            _entries.Clear();
            return;
        }

        string? selected = SelectedValue;
        if (!_syncing && (string.IsNullOrEmpty(selected) || !items.Contains(selected)))
        {
            _syncing = true;
            try
            {
                SelectedValue = items[0];
            }
            finally
            {
                _syncing = false;
            }
            selected = SelectedValue;
        }

        if (_entries.Count != items.Count)
        {
            _entries.Clear();
            foreach (string label in items)
            {
                _entries.Add(new TabEntry(label));
            }
        }
        else
        {
            for (int i = 0; i < items.Count; i++)
            {
                if (!string.Equals(_entries[i].Label, items[i], StringComparison.Ordinal))
                {
                    _entries[i].Label = items[i];
                }
            }
        }

        foreach (TabEntry entry in _entries)
        {
            entry.IsSelected = string.Equals(entry.Label, selected, StringComparison.Ordinal);
        }
    }
}

internal sealed class TabEntry : INotifyPropertyChanged
{
    private string _label;
    private bool _isSelected;

    public TabEntry(string label)
    {
        _label = label;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    public string Label
    {
        get => _label;
        set
        {
            if (!string.Equals(_label, value, StringComparison.Ordinal))
            {
                _label = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Label)));
            }
        }
    }

    public bool IsSelected
    {
        get => _isSelected;
        set
        {
            if (_isSelected != value)
            {
                _isSelected = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsSelected)));
            }
        }
    }
}
