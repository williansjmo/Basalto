using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;

namespace Basalto.Blazor.Components;

/// <summary>
/// A tree view with expandable/collapsible nodes, single selection and accessible
/// keyboard navigation.
/// </summary>
public partial class TreeView : IDisposable
{
    /// <summary>Gets or sets the root nodes of the tree.</summary>
    [Parameter]
    public IReadOnlyList<TreeNode<string>> Items { get; set; } = [];

    /// <summary>Gets or sets the key of the selected node.</summary>
    [Parameter]
    public string? SelectedKey { get; set; }

    /// <summary>Gets or sets the callback invoked when the selected node changes.</summary>
    [Parameter]
    public EventCallback<string?> SelectedKeyChanged { get; set; }

    /// <summary>Gets or sets whether the tree is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string WrapperCssClass =>
        $"bsl-treeview" + (Disabled ? " bsl-treeview--disabled" : "");

    private async Task HandleNodeSelected(TreeNode<string> node)
    {
        if (Disabled || string.Equals(node.Key, SelectedKey, StringComparison.Ordinal))
        {
            return;
        }

        await SelectedKeyChanged.InvokeAsync(node.Key);
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
