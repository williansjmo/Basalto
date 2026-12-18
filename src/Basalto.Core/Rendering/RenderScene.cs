namespace Basalto.Core.Rendering;

/// <summary>
/// A self-contained vector scene in device-independent pixels (DIP): its size, ordered nodes and
/// optional accessible title and description. Nodes are drawn in list order.
/// </summary>
public sealed class RenderScene
{
    /// <summary>
    /// Initializes a render scene.
    /// </summary>
    /// <param name="size">Scene size. Both dimensions must be finite and positive.</param>
    /// <param name="nodes">Nodes in drawing order. Entries must not be null.</param>
    /// <param name="title">Optional accessible title; cannot be empty or whitespace when provided.</param>
    /// <param name="description">Optional accessible description; cannot be empty or whitespace when provided.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="nodes"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a node entry is null or a title/description is whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the scene width or height is zero.</exception>
    public RenderScene(
        SceneSize size,
        IEnumerable<SceneNode> nodes,
        string? title = null,
        string? description = null)
    {
        ArgumentNullException.ThrowIfNull(nodes);
        if (size.Width <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size.Width, "Scene width must be greater than zero.");
        }

        if (size.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(size), size.Height, "Scene height must be greater than zero.");
        }

        if (title is not null && string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Scene title cannot be empty or whitespace when provided.", nameof(title));
        }

        if (description is not null && string.IsNullOrWhiteSpace(description))
        {
            throw new ArgumentException("Scene description cannot be empty or whitespace when provided.", nameof(description));
        }

        List<SceneNode> snapshot = new();
        foreach (SceneNode? node in nodes)
        {
            if (node is null)
            {
                throw new ArgumentException("Scene nodes cannot contain null entries.", nameof(nodes));
            }

            snapshot.Add(node);
        }

        Size = size;
        Nodes = snapshot.AsReadOnly();
        Title = title;
        Description = description;
    }

    /// <summary>Gets the scene size.</summary>
    public SceneSize Size { get; }

    /// <summary>Gets the immutable nodes in drawing order.</summary>
    public IReadOnlyList<SceneNode> Nodes { get; }

    /// <summary>Gets the optional accessible title.</summary>
    public string? Title { get; }

    /// <summary>Gets the optional accessible description.</summary>
    public string? Description { get; }
}
