using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;

namespace Basalto.Maui.Controls;

/// <summary>
/// A tree view with expandable/collapsible nodes and single selection, styled with Basalto theming.
/// </summary>
public class TreeView : ContentView
{
    /// <summary>Identifies the <see cref="Items"/> bindable property.</summary>
    public static readonly BindableProperty ItemsProperty = BindableProperty.Create(
        nameof(Items),
        typeof(IList<TreeNode<string>>),
        typeof(TreeView),
        null,
        propertyChanged: OnItemsChanged);

    /// <summary>Identifies the <see cref="SelectedKey"/> bindable property.</summary>
    public static readonly BindableProperty SelectedKeyProperty = BindableProperty.Create(
        nameof(SelectedKey),
        typeof(string),
        typeof(TreeView),
        null,
        BindingMode.TwoWay,
        propertyChanged: OnSelectedKeyChanged);

    private readonly VerticalStackLayout _root = new() { Spacing = 0 };

    /// <summary>Gets or sets the root nodes of the tree.</summary>
    public IList<TreeNode<string>>? Items
    {
        get => (IList<TreeNode<string>>?)GetValue(ItemsProperty);
        set => SetValue(ItemsProperty, value);
    }

    /// <summary>Gets or sets the key of the selected node.</summary>
    public string? SelectedKey
    {
        get => (string?)GetValue(SelectedKeyProperty);
        set => SetValue(SelectedKeyProperty, value);
    }

    /// <summary>Raised when the selected node changes.</summary>
    public event EventHandler<string?>? SelectedKeyChanged;

    /// <summary>Initializes a new instance of the <see cref="TreeView"/> class.</summary>
    public TreeView()
    {
        Content = _root;
        ApplyTheme();
    }

    private void ApplyTheme()
    {
        _root.Children.Clear();

        if (Items is null)
        {
            return;
        }

        foreach (var item in Items)
        {
            _root.Children.Add(BuildNode(item, 0));
        }
    }

    private VerticalStackLayout BuildNode(TreeNode<string> node, int level)
    {
        var layout = new VerticalStackLayout { Spacing = 0 };
        var isSelected = string.Equals(node.Key, SelectedKey, StringComparison.Ordinal);

        var header = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star },
            },
            ColumnSpacing = 4,
            Margin = new Thickness(level * 16, 0, 0, 0),
            Padding = new Thickness(8, 4),
            BackgroundColor = isSelected ? ThemeColors.SelectionContainer : Colors.Transparent,
        };

        var expander = new Button
        {
            Text = node.HasChildren ? (node.IsExpanded ? "▾" : "▸") : string.Empty,
            WidthRequest = 24,
            HeightRequest = 24,
            FontSize = 12,
            BackgroundColor = Colors.Transparent,
            BorderColor = Colors.Transparent,
            TextColor = ThemeColors.OnSurfaceSecondary,
            IsVisible = node.HasChildren && node.CanExpand,
            IsEnabled = node.CanExpand && IsEnabled,
        };
        expander.Clicked += (_, _) =>
        {
            if (!IsEnabled || !node.CanExpand || !node.HasChildren)
            {
                return;
            }

            node.IsExpanded = !node.IsExpanded;
            ApplyTheme();
        };

        var label = new Label
        {
            Text = node.Label,
            TextColor = isSelected ? ThemeColors.SelectionOnContainer
                : (IsEnabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled),
            FontAttributes = isSelected ? FontAttributes.Bold : FontAttributes.None,
            VerticalOptions = LayoutOptions.Center,
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) =>
        {
            if (!IsEnabled || !node.CanSelect || string.Equals(node.Key, SelectedKey, StringComparison.Ordinal))
            {
                return;
            }

            SelectedKey = node.Key;
            SelectedKeyChanged?.Invoke(this, node.Key);
        };
        label.GestureRecognizers.Add(tap);

        header.Add(expander, 0, 0);
        header.Add(label, 1, 0);

        layout.Children.Add(header);

        if (node.HasChildren && node.IsExpanded)
        {
            var childrenLayout = new VerticalStackLayout { Spacing = 0, Margin = new Thickness(24, 0, 0, 0) };
            foreach (var child in node.Children)
            {
                childrenLayout.Children.Add(BuildNode(child, level + 1));
            }
            layout.Children.Add(childrenLayout);
        }

        return layout;
    }

    private static void OnItemsChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tree = (TreeView)bindable;

        if (oldValue is INotifyCollectionChanged oldColl)
        {
            oldColl.CollectionChanged -= tree.OnItemsCollectionChanged;
        }

        if (newValue is INotifyCollectionChanged newColl)
        {
            newColl.CollectionChanged += tree.OnItemsCollectionChanged;
        }

        tree.ApplyTheme();
    }

    private void OnItemsCollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
    {
        ApplyTheme();
    }

    private static void OnSelectedKeyChanged(BindableObject bindable, object oldValue, object newValue)
    {
        var tree = (TreeView)bindable;
        tree.ApplyTheme();
        tree.SelectedKeyChanged?.Invoke(tree, (string?)newValue);
    }
}
