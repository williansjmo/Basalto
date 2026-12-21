namespace Basalto.Core.Charts;

/// <summary>
/// Immutable sparkline description: an ordered list of finite values and an optional title.
/// </summary>
public sealed class SparklineModel
{
    /// <summary>
    /// Initializes a sparkline model.
    /// </summary>
    /// <param name="values">Finite values in drawing order. The sequence is copied.</param>
    /// <param name="title">Optional title. When provided it cannot be empty or whitespace.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="values"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a value is not finite or <paramref name="title"/> is whitespace.</exception>
    public SparklineModel(IEnumerable<double> values, string? title = null)
    {
        ArgumentNullException.ThrowIfNull(values);
        if (title is not null && string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Sparkline title cannot be empty or whitespace when provided.", nameof(title));
        }

        List<double> snapshot = new();
        foreach (double value in values)
        {
            if (!double.IsFinite(value))
            {
                throw new ArgumentException("Sparkline values must be finite.", nameof(values));
            }

            snapshot.Add(value);
        }

        Values = snapshot.AsReadOnly();
        Title = title;
    }

    /// <summary>Gets the immutable values in drawing order.</summary>
    public IReadOnlyList<double> Values { get; }

    /// <summary>Gets the optional title, or <see langword="null"/> when none was provided.</summary>
    public string? Title { get; }

    /// <summary>Gets the number of values.</summary>
    public int Count => Values.Count;

    /// <summary>Gets a value indicating whether the model has no values to draw.</summary>
    public bool IsEmpty => Values.Count == 0;
}
