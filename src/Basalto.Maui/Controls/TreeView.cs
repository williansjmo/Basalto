using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using Basalto.Core.Controls;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using Microsoft.Maui.Graphics;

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
        ThemeHelper.Attach(this, ApplyTheme);
        PropertyChanged += OnTreeViewPropertyChanged;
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
        bool enabled = IsEnabled;
        var isSelected = string.Equals(node.Key, SelectedKey, StringComparison.Ordinal);
        Color baseBackground = isSelected ? ThemeColors.SelectionContainer : Colors.Transparent;

        var header = new Grid
        {
            ColumnDefinitions =
            {
                new ColumnDefinition { Width = GridLength.Auto },
                new ColumnDefinition { Width = GridLength.Star },
            },
            ColumnSpacing = 4,
            Margin = new Thickness(level * 16, 0, 0, 0),
            Padding = new Thickness(8, 0),
            MinimumHeightRequest = 32,
            BackgroundColor = baseBackground,
        };

        var expander = new Grid
        {
            WidthRequest = 24,
            HeightRequest = 24,
            VerticalOptions = LayoutOptions.Center,
        };

        if (node.HasChildren && node.CanExpand)
        {
            var chevron = new Polyline
            {
                Points = new PointCollection { new Point(9, 6), new Point(15, 12), new Point(9, 18) },
                Stroke = new SolidColorBrush(enabled ? ThemeColors.OnSurfaceSecondary : ThemeColors.OnSurfaceDisabled),
                StrokeThickness = 1.75,
                StrokeLineCap = PenLineCap.Round,
                StrokeLineJoin = PenLineJoin.Round,
                Rotation = node.IsExpanded ? 90 : 0,
                HorizontalOptions = LayoutOptions.Center,
                VerticalOptions = LayoutOptions.Center,
            };
            expander.Children.Add(chevron);

            var expanderTap = new TapGestureRecognizer();
            expanderTap.Tapped += (_, _) =>
            {
                if (!IsEnabled || !node.CanExpand || !node.HasChildren)
                {
                    return;
                }

                node.IsExpanded = !node.IsExpanded;
                ApplyTheme();
            };
            expander.GestureRecognizers.Add(expanderTap);
        }

        var label = new Label
        {
            Text = node.Label,
            TextColor = isSelected
                ? ThemeColors.SelectionOnContainer
                : (enabled ? ThemeColors.OnSurfacePrimary : ThemeColors.OnSurfaceDisabled),
            FontAttributes = isSelected ? FontAttributes.Bold : FontAttributes.None,
            VerticalOptions = LayoutOptions.Center,
            LineBreakMode = LineBreakMode.TailTruncation,
        };
        var tap = new TapGestureRecognizer();
        tap.Tapped += (_, _) =>
        {
            if (!IsEnabled || !node.CanSelect || string.Equals(node.Key, SelectedKey, StringComparison.Ordinal))
            {
                return;
            }

            SelectedKey = node.Key;
        };
        label.GestureRecognizers.Add(tap);

        var pointer = new PointerGestureRecognizer();
        pointer.PointerEntered += (_, _) =>
        {
            if (IsEnabled && !isSelected)
            {
                header.BackgroundColor = ThemeColors.SurfaceSunken;
            }
        };
        pointer.PointerExited += (_, _) =>
        {
            header.BackgroundColor = baseBackground;
        };
        header.GestureRecognizers.Add(pointer);

        header.Add(expander, 0, 0);
        header.Add(label, 1, 0);

        layout.Children.Add(header);

        if (node.HasChildren && node.IsExpanded)
        {
            var childrenLayout = new VerticalStackLayout { Spacing = 0 };
            foreach (var child in node.Children)
            {
                childrenLayout.Children.Add(BuildNode(child, level + 1));
            }
            layout.Children.Add(childrenLayout);
        }

        return layout;
    }

    private void OnTreeViewPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == IsEnabledProperty.PropertyName)
        {
            ApplyTheme();
        }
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
