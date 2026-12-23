using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A tab bar with an active tab indicator, styled with Basalto theming.
/// </summary>
public class Tabs : ContentView
{
    /// <summary>Identifies the <see cref="Items"/> bindable property.</summary>
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(
        nameof(Items),
        typeof(IList<string>),
        typeof(Tabs),
        null,
        propertyChanged: OnItemsChanged);

    /// <summary>Identifies the <see cref="SelectedValue"/> bindable property.</summary>
    public static readonly BindableProperty SelectedValueProperty = BindableProperty.Create(
        nameof(SelectedValue),
        typeof(string),
        typeof(Tabs),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnSelectedValueChanged);

    /// <summary>Identifies the <see cref="ActiveContent"/> bindable property.</summary>
    public static readonly BindableProperty ActiveContentProperty = BindableProperty.Create(
        nameof(ActiveContent),
        typeof(View),
        typeof(Tabs),
        null);

    /// <summary>Identifies the <see cref="IsVertical"/> bindable property.</summary>
    public static readonly BindableProperty IsVerticalProperty = BindableProperty.Create(
        nameof(IsVertical),
        typeof(bool),
        typeof(Tabs),
        false,
        propertyChanged: OnVisualPropertyChanged);

    private readonly VerticalStackLayout _root = new() { Spacing = 0 };
    private readonly StackLayout _tabBar = new() { Spacing = 0 };
    private readonly ContentView _contentHost = new();

    /// <summary>Gets or sets the tab labels.</summary>
    public IList<string>? Items
    {
        get => (IList<string>?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>Gets or sets the active tab label.</summary>
    public string? SelectedValue
    {
        get => (string?)GetValue(SelectedValueProperty);
        set => SetValue(SelectedValueProperty, value);
    }

    /// <summary>Gets or sets the content shown for the active tab.</summary>
    public View? ActiveContent
    {
        get => (View?)GetValue(ActiveContentProperty);
        set => SetValue(ActiveContentProperty, value);
    }

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    public bool IsVertical
    {
        get => (bool)GetValue(IsVerticalProperty);
        set => SetValue(IsVerticalProperty, value);
    }

    /// <summary>Raised when the active tab changes.</summary>
    public event EventHandler? SelectionChanged;

    /// <summary>Initializes a new instance of the <see cref="Tabs"/> class.</summary>
    public Tabs()
    {
        _root.Children.Add(_tabBar);
        _root.Children.Add(_contentHost);
        Content = _root;

        ((INotifyCollectionChanged?)Items)?.CollectionChanged += OnItemsCollectionChanged;
    }

    private void ApplyTheme()
    {
        _tabBar.Orientation = IsVertical ? StackOrientation.Vertical : StackOrientation.Horizontal;
        _tabBar.Spacing = 4;

        RebuildTabs();

        _contentHost.Content = ActiveContent;
        _contentHost.IsVisible = ActiveContent is not null;
    }

    private void RebuildTabs()
    {
        _tabBar.Children.Clear();

        if (Items is null)
        {
            return;
        }

        foreach (var label in Items)
        {
            var isSelected = string.Equals(label, SelectedValue, StringComparison.Ordinal);
            var button = new Button
            {
                Text = label,
                BackgroundColor = isSelected ? ThemeColors.SelectionContainer : Colors.Transparent,
                TextColor = isSelected ? ThemeColors.SelectionOnContainer : ThemeColors.OnSurfacePrimary,
                BorderColor = isSelected ? ThemeColors.BorderControl : ThemeColors.BorderHairline,
                BorderWidth = isSelected ? 2 : 1,
                CornerRadius = 8,
                HeightRequest = 36,
                Margin = new Thickness(2),
                VerticalOptions = LayoutOptions.Center,
            };

            button.Clicked += (_, _) =>
            {
                if (!IsEnabled)
                {
                    return;
                }

                SelectedValue = label;
            };

            _tabBar.Children.Add(button);
        }
    }

    private static void OnItemsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tabs = (Tabs)bindable;

        if (oldValue is INotifyCollectionChanged oldColl)
        {
            oldColl.CollectionChanged -= tabs.OnItemsCollectionChanged;
        }

        if (newValue is INotifyCollectionChanged newColl)
        {
            newColl.CollectionChanged += tabs.OnItemsCollectionChanged;
        }

        tabs.RebuildTabs();
        tabs.UpdateSelectedValue();
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        RebuildTabs();
        UpdateSelectedValue();
    }

    private static void OnSelectedValueChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tabs = (Tabs)bindable;
        tabs.RebuildTabs();
        tabs.SelectionChanged?.Invoke(tabs, EventArgs.Empty);
    }

    private static void OnVisualPropertyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tabs = (Tabs)bindable;
        tabs.ApplyTheme();
    }

    private void UpdateSelectedValue()
    {
        if (string.IsNullOrEmpty(SelectedValue) && Items is { Count: > 0 })
        {
            SelectedValue = Items[0];
        }
        else if (!Contains(SelectedValue))
        {
            SelectedValue = null;
        }
    }

    private bool Contains(string? value) => value is not null && Items is not null && Items.Contains(value);
}
