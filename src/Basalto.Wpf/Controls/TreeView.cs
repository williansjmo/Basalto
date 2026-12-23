using System.Windows;
using System.Windows.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A tree view with expandable/collapsible nodes and single selection, styled with Basalto tokens.
/// </summary>
[StyleTypedProperty(Property = nameof(ItemContainerStyle), StyleTargetType = typeof(TreeViewItem))]
public class TreeView : System.Windows.Controls.TreeView
{
    static TreeView()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(TreeView), new FrameworkPropertyMetadata(typeof(TreeView)));
    }

    /// <summary>Gets or sets whether the tree is disabled.</summary>
    public new bool IsEnabled
    {
        get => base.IsEnabled;
        set => base.IsEnabled = value;
    }
}
