using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;

namespace Basalto.Core.Controls;

/// <summary>
/// Nodo de un control de árbol. Representa un elemento jerárquico con etiqueta,
/// estado de expansión y selección, y opcionalmente una colección de nodos hijos.
/// </summary>
/// <typeparam name="TKey">Tipo de la clave única del nodo.</typeparam>
public sealed class TreeNode<TKey>
{
    /// <summary>Gets or sets the unique key of the node.</summary>
    public TKey Key { get; set; } = default!;

    /// <summary>Gets or sets the display label of the node.</summary>
    public string? Label { get; set; }

    /// <summary>Gets or sets whether the node is expanded (shows its children).</summary>
    public bool IsExpanded { get; set; }

    /// <summary>Gets or sets whether the node is selected.</summary>
    public bool IsSelected { get; set; }

    /// <summary>Gets or sets optional data associated with the node.</summary>
    public object? Data { get; set; }

    /// <summary>Gets the child nodes of this node.</summary>
    public List<TreeNode<TKey>> Children { get; } = [];

    /// <summary>Gets or sets whether the node can be selected.</summary>
    public bool CanSelect { get; set; } = true;

    /// <summary>Gets or sets whether the node can be expanded/collapsed.</summary>
    public bool CanExpand { get; set; } = true;

    /// <summary>Gets a value indicating whether the node has children.</summary>
    public bool HasChildren => Children.Count > 0;

    /// <summary>Creates a child node and adds it to this node's children.</summary>
    /// <param name="key">The unique key of the child node.</param>
    /// <param name="label">The display label of the child node.</param>
    /// <returns>The created child node.</returns>
    public TreeNode<TKey> AddChild(TKey key, string? label = null)
    {
        var child = new TreeNode<TKey> { Key = key, Label = label };
        Children.Add(child);
        return child;
    }

    /// <summary>Finds a node by key within this node and its descendants.</summary>
    /// <param name="key">The key to search for.</param>
    /// <returns>The matching node, or <see langword="null"/> when not found.</returns>
    public TreeNode<TKey>? Find(TKey key)
    {
        if (EqualityComparer<TKey>.Default.Equals(Key, key))
        {
            return this;
        }

        foreach (var child in Children)
        {
            var found = child.Find(key);
            if (found is not null)
            {
                return found;
            }
        }

        return null;
    }
}

/// <summary>
/// Helper methods for <see cref="TreeNode{TKey}"/> with a <see cref="string"/> key.
/// </summary>
public static class TreeNode
{
    /// <summary>Creates a new tree node with a <see cref="string"/> key.</summary>
    /// <param name="key">The unique key of the node.</param>
    /// <param name="label">The display label of the node.</param>
    [return: NotNullIfNotNull(nameof(key))]
    public static TreeNode<string>? Create(string? key, string? label = null) =>
        key is null ? null : new TreeNode<string> { Key = key, Label = label };
}
