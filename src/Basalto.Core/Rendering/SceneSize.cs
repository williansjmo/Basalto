namespace Basalto.Core.Rendering;

/// <summary>
/// A scene dimension in device-independent pixels (DIP). The default value is a zero-sized scene.
/// </summary>
public readonly record struct SceneSize
{
    /// <summary>
    /// Initializes a size.
    /// </summary>
    /// <param name="width">Width. Must be finite and zero or greater.</param>
    /// <param name="height">Height. Must be finite and zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a dimension is not finite or is negative.</exception>
    public SceneSize(double width, double height)
    {
        if (!double.IsFinite(width) || width < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(width), width, "Scene dimensions must be finite and non-negative.");
        }

        if (!double.IsFinite(height) || height < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(height), height, "Scene dimensions must be finite and non-negative.");
        }

        Width = width;
        Height = height;
    }

    /// <summary>Gets the width.</summary>
    public double Width { get; }

    /// <summary>Gets the height.</summary>
    public double Height { get; }

    /// <summary>Deconstructs the size into its dimensions.</summary>
    /// <param name="width">Width.</param>
    /// <param name="height">Height.</param>
    public void Deconstruct(out double width, out double height)
    {
        width = Width;
        height = Height;
    }
}
