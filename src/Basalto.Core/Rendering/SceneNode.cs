namespace Basalto.Core.Rendering;

/// <summary>
/// Base type for vector primitives in a <see cref="RenderScene"/>.
/// </summary>
public abstract class SceneNode
{
    /// <summary>
    /// Initializes the node.
    /// </summary>
    /// <param name="title">Optional accessible/tooltip title. When provided it cannot be empty or whitespace.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="title"/> is whitespace.</exception>
    protected SceneNode(string? title)
    {
        if (title is not null && string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Scene node title cannot be empty or whitespace when provided.", nameof(title));
        }

        Title = title;
    }

    /// <summary>Gets the optional accessible/tooltip title of the node.</summary>
    public string? Title { get; }
}
