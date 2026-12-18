namespace Basalto.Core.Charts;

/// <summary>
/// Maps values from a data domain to a render range (and back for continuous scales).
/// Supports linear, time (Unix epoch milliseconds), logarithmic and categorical band scales,
/// including reversed domains and ranges.
/// </summary>
public sealed class Scale
{
    private const long UnixEpochTicks = 621355968000000000L;
    private readonly double _logMin;
    private readonly double _logMax;

    private Scale(
        ScaleKind kind,
        double domainMin,
        double domainMax,
        double rangeMin,
        double rangeMax,
        string[] categories,
        double padding)
    {
        Kind = kind;
        DomainMin = domainMin;
        DomainMax = domainMax;
        RangeMin = rangeMin;
        RangeMax = rangeMax;
        Categories = Array.AsReadOnly(categories);
        Padding = padding;

        if (kind == ScaleKind.Log)
        {
            _logMin = Math.Log(domainMin);
            _logMax = Math.Log(domainMax);
        }
    }

    /// <summary>Gets the scale family.</summary>
    public ScaleKind Kind { get; }

    /// <summary>Gets the minimum domain value (for category scales this is 0).</summary>
    public double DomainMin { get; }

    /// <summary>Gets the maximum domain value (for category scales this is the category count).</summary>
    public double DomainMax { get; }

    /// <summary>Gets the start of the render range.</summary>
    public double RangeMin { get; }

    /// <summary>Gets the end of the render range.</summary>
    public double RangeMax { get; }

    /// <summary>Gets the category labels for a category scale, or an empty list for continuous scales.</summary>
    public IReadOnlyList<string> Categories { get; }

    /// <summary>Gets the inner band padding ratio (0..1 exclusive) for category scales; 0 for continuous scales.</summary>
    public double Padding { get; }

    /// <summary>
    /// Gets the positive width of each category band, or 0 for continuous scales and empty category scales.
    /// </summary>
    public double BandWidth
    {
        get
        {
            if (Kind != ScaleKind.Category || Categories.Count == 0)
            {
                return 0;
            }

            return Math.Abs((RangeMax - RangeMin) / Categories.Count * (1.0 - Padding));
        }
    }

    /// <summary>
    /// Creates a linear scale.
    /// </summary>
    /// <param name="domainMin">Minimum domain value.</param>
    /// <param name="domainMax">Maximum domain value. Must differ from <paramref name="domainMin"/>.</param>
    /// <param name="rangeMin">Start of the render range.</param>
    /// <param name="rangeMax">End of the render range. Must differ from <paramref name="rangeMin"/>.</param>
    /// <returns>The created scale.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a bound is not finite or domain/range bounds are equal.</exception>
    public static Scale Linear(double domainMin, double domainMax, double rangeMin, double rangeMax)
    {
        ValidateContinuousBounds(domainMin, domainMax, rangeMin, rangeMax);
        return new Scale(ScaleKind.Linear, domainMin, domainMax, rangeMin, rangeMax, [], 0);
    }

    /// <summary>
    /// Creates a time scale whose domain is expressed in Unix epoch milliseconds.
    /// </summary>
    /// <param name="domainMin">Start of the domain as a <see cref="DateTimeOffset"/>.</param>
    /// <param name="domainMax">End of the domain as a <see cref="DateTimeOffset"/>. Must differ from <paramref name="domainMin"/>.</param>
    /// <param name="rangeMin">Start of the render range.</param>
    /// <param name="rangeMax">End of the render range. Must differ from <paramref name="rangeMin"/>.</param>
    /// <returns>The created time scale. Its numeric domain is in Unix epoch milliseconds.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a range bound is not finite, the domain bounds are equal or the range bounds are equal.</exception>
    public static Scale Time(DateTimeOffset domainMin, DateTimeOffset domainMax, double rangeMin, double rangeMax)
    {
        double min = ToEpochMilliseconds(domainMin);
        double max = ToEpochMilliseconds(domainMax);
        ValidateContinuousBounds(min, max, rangeMin, rangeMax);
        return new Scale(ScaleKind.Time, min, max, rangeMin, rangeMax, [], 0);
    }

    /// <summary>
    /// Creates a time scale whose domain is expressed in Unix epoch milliseconds.
    /// </summary>
    /// <param name="domainMinUnixMilliseconds">Start of the domain in Unix epoch milliseconds.</param>
    /// <param name="domainMaxUnixMilliseconds">End of the domain in Unix epoch milliseconds. Must differ from the start.</param>
    /// <param name="rangeMin">Start of the render range.</param>
    /// <param name="rangeMax">End of the render range. Must differ from <paramref name="rangeMin"/>.</param>
    /// <returns>The created time scale.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a bound is not finite or domain/range bounds are equal.</exception>
    public static Scale Time(double domainMinUnixMilliseconds, double domainMaxUnixMilliseconds, double rangeMin, double rangeMax)
    {
        ValidateContinuousBounds(domainMinUnixMilliseconds, domainMaxUnixMilliseconds, rangeMin, rangeMax);
        return new Scale(ScaleKind.Time, domainMinUnixMilliseconds, domainMaxUnixMilliseconds, rangeMin, rangeMax, [], 0);
    }

    /// <summary>
    /// Creates a logarithmic scale over strictly positive domain values.
    /// </summary>
    /// <param name="domainMin">Minimum positive domain value.</param>
    /// <param name="domainMax">Maximum positive domain value. Must differ from <paramref name="domainMin"/>.</param>
    /// <param name="rangeMin">Start of the render range.</param>
    /// <param name="rangeMax">End of the render range. Must differ from <paramref name="rangeMin"/>.</param>
    /// <returns>The created scale.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a bound is not finite, a domain value is not positive, or domain/range bounds are equal.</exception>
    public static Scale Log(double domainMin, double domainMax, double rangeMin, double rangeMax)
    {
        if (!double.IsFinite(domainMin) || domainMin <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(domainMin), domainMin, "Log scale domain bounds must be finite and greater than zero.");
        }

        if (!double.IsFinite(domainMax) || domainMax <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(domainMax), domainMax, "Log scale domain bounds must be finite and greater than zero.");
        }

        ValidateDistinctAndFiniteRange(domainMin, domainMax, rangeMin, rangeMax);
        return new Scale(ScaleKind.Log, domainMin, domainMax, rangeMin, rangeMax, [], 0);
    }

    /// <summary>
    /// Creates a categorical band scale. Category indices run from 0 to <c>Categories.Count - 1</c>.
    /// </summary>
    /// <param name="categories">Ordered category labels. Must not be null and no label may be null, empty or whitespace.</param>
    /// <param name="rangeMin">Start of the render range.</param>
    /// <param name="rangeMax">End of the render range. Must differ from <paramref name="rangeMin"/>.</param>
    /// <param name="padding">Inner band padding ratio in [0, 1). Defaults to 0 (adjacent bands).</param>
    /// <returns>The created band scale.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="categories"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when a category label is null, empty or whitespace.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a range bound is not finite, the range bounds are equal, or padding is outside [0, 1).</exception>
    public static Scale Category(
        IReadOnlyList<string> categories,
        double rangeMin,
        double rangeMax,
        double padding = 0)
    {
        ArgumentNullException.ThrowIfNull(categories);
        string[] snapshot = new string[categories.Count];
        for (int i = 0; i < snapshot.Length; i++)
        {
            string? label = categories[i];
            if (string.IsNullOrWhiteSpace(label))
            {
                throw new ArgumentException("Category labels cannot be null, empty or whitespace.", nameof(categories));
            }

            snapshot[i] = label;
        }

        if (!double.IsFinite(rangeMin))
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMin), rangeMin, "Scale range bounds must be finite.");
        }

        if (!double.IsFinite(rangeMax))
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMax), rangeMax, "Scale range bounds must be finite.");
        }

        if (rangeMin == rangeMax)
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMax), rangeMax, "Scale range bounds must differ.");
        }

        if (!double.IsFinite(padding) || padding is < 0 or >= 1)
        {
            throw new ArgumentOutOfRangeException(nameof(padding), padding, "Category band padding must be in the [0, 1) interval.");
        }

        return new Scale(ScaleKind.Category, 0, snapshot.Length, rangeMin, rangeMax, snapshot, padding);
    }

    /// <summary>
    /// Maps a domain value to the render range. Continuous values are linearly (or logarithmically) extrapolated
    /// outside the domain; category values must be an integer index within the category count and map to the
    /// center of that band.
    /// </summary>
    /// <param name="value">Value in domain units (a category index for category scales).</param>
    /// <returns>The position in render range units.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="value"/> is not finite, is not positive on a log scale, or is not a valid category index.
    /// </exception>
    public double Map(double value)
    {
        if (!double.IsFinite(value))
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, "Scale input must be finite.");
        }

        switch (Kind)
        {
            case ScaleKind.Category:
                return MapCategoryIndex(value, nameof(value));
            case ScaleKind.Log:
                if (value <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value, "Log scale inputs must be greater than zero.");
                }

                return RangeMin + (((Math.Log(value) - _logMin) / (_logMax - _logMin)) * (RangeMax - RangeMin));
            default:
                return RangeMin + (((value - DomainMin) / (DomainMax - DomainMin)) * (RangeMax - RangeMin));
        }
    }

    /// <summary>
    /// Maps a timestamp to the render range. Only valid for time scales.
    /// </summary>
    /// <param name="value">Timestamp to map.</param>
    /// <returns>The position in render range units.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="Kind"/> is not <see cref="ScaleKind.Time"/>.</exception>
    public double Map(DateTimeOffset value)
    {
        if (Kind != ScaleKind.Time)
        {
            throw new InvalidOperationException("Only time scales accept DateTimeOffset values.");
        }

        return Map(ToEpochMilliseconds(value));
    }

    /// <summary>
    /// Inverts a continuous render position back to a domain value. Not supported for category scales.
    /// </summary>
    /// <param name="position">Position in render range units.</param>
    /// <returns>The domain value at <paramref name="position"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="position"/> is not finite.</exception>
    /// <exception cref="InvalidOperationException">Thrown for category scales, which use <see cref="CategoryIndexAt"/>.</exception>
    public double Invert(double position)
    {
        if (!double.IsFinite(position))
        {
            throw new ArgumentOutOfRangeException(nameof(position), position, "Scale input must be finite.");
        }

        if (Kind == ScaleKind.Category)
        {
            throw new InvalidOperationException("Category scales are banded; use CategoryIndexAt instead of Invert.");
        }

        double normalized = (position - RangeMin) / (RangeMax - RangeMin);
        if (Kind == ScaleKind.Log)
        {
            return Math.Exp(_logMin + (normalized * (_logMax - _logMin)));
        }

        return DomainMin + (normalized * (DomainMax - DomainMin));
    }

    /// <summary>
    /// Gets the starting position (lower or higher render coordinate depending on range direction) of a category band.
    /// </summary>
    /// <param name="index">Zero-based category index.</param>
    /// <returns>The band start in render range units.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="Kind"/> is not <see cref="ScaleKind.Category"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the category count.</exception>
    public double MapBandStart(int index)
    {
        if (Kind != ScaleKind.Category)
        {
            throw new InvalidOperationException("Band positions are only available on category scales.");
        }

        ValidateCategoryIndex(index, nameof(index));
        double slot = (RangeMax - RangeMin) / Categories.Count;
        double bandSize = slot * (1.0 - Padding);
        return RangeMin + (index * slot) + ((slot - bandSize) / 2.0);
    }

    /// <summary>
    /// Gets the center position of a category band.
    /// </summary>
    /// <param name="index">Zero-based category index.</param>
    /// <returns>The band center in render range units.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="Kind"/> is not <see cref="ScaleKind.Category"/>.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="index"/> is outside the category count.</exception>
    public double MapBandCenter(int index)
    {
        if (Kind != ScaleKind.Category)
        {
            throw new InvalidOperationException("Band positions are only available on category scales.");
        }

        ValidateCategoryIndex(index, nameof(index));
        double slot = (RangeMax - RangeMin) / Categories.Count;
        return RangeMin + (index * slot) + (slot / 2.0);
    }

    /// <summary>
    /// Finds the category index whose band contains <paramref name="position"/>.
    /// Padded bands are closed intervals; adjacent unpadded bands share boundaries, which are assigned to the
    /// next band in index order (the last band includes the outer end of the range).
    /// </summary>
    /// <param name="position">Position in render range units.</param>
    /// <returns>The zero-based category index, or -1 when the position is outside every band or is NaN.</returns>
    /// <exception cref="InvalidOperationException">Thrown when <see cref="Kind"/> is not <see cref="ScaleKind.Category"/>.</exception>
    public int CategoryIndexAt(double position)
    {
        if (Kind != ScaleKind.Category)
        {
            throw new InvalidOperationException("Category lookup is only available on category scales.");
        }

        if (double.IsNaN(position) || Categories.Count == 0)
        {
            return -1;
        }

        double slot = (RangeMax - RangeMin) / Categories.Count;
        double halfBand = BandWidth / 2.0;
        bool ascending = RangeMax > RangeMin;
        bool padded = Padding > 0;
        int lastIndex = Categories.Count - 1;
        for (int index = 0; index < Categories.Count; index++)
        {
            double center = RangeMin + ((index + 0.5) * slot);
            double low = center - halfBand;
            double high = center + halfBand;
            if (padded)
            {
                if (position >= low && position <= high)
                {
                    return index;
                }
            }
            else if (ascending)
            {
                if (position >= low && (position < high || (index == lastIndex && position <= high)))
                {
                    return index;
                }
            }
            else if (position <= high && (position > low || (index == lastIndex && position >= low)))
            {
                return index;
            }
        }

        return -1;
    }

    private double MapCategoryIndex(double value, string paramName)
    {
        if (value != Math.Truncate(value) || value < 0 || value >= Categories.Count)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Category values must be an integer index within the category count.");
        }

        return MapBandCenter((int)value);
    }

    private void ValidateCategoryIndex(int index, string paramName)
    {
        if (index < 0 || index >= Categories.Count)
        {
            throw new ArgumentOutOfRangeException(paramName, index, "Category index is outside the category count.");
        }
    }

    private static void ValidateContinuousBounds(double domainMin, double domainMax, double rangeMin, double rangeMax)
    {
        if (!double.IsFinite(domainMin))
        {
            throw new ArgumentOutOfRangeException(nameof(domainMin), domainMin, "Scale domain bounds must be finite.");
        }

        if (!double.IsFinite(domainMax))
        {
            throw new ArgumentOutOfRangeException(nameof(domainMax), domainMax, "Scale domain bounds must be finite.");
        }

        ValidateDistinctAndFiniteRange(domainMin, domainMax, rangeMin, rangeMax);
    }

    private static void ValidateDistinctAndFiniteRange(double domainMin, double domainMax, double rangeMin, double rangeMax)
    {
        if (domainMin == domainMax)
        {
            throw new ArgumentOutOfRangeException(nameof(domainMax), domainMax, "Scale domain bounds must differ.");
        }

        if (!double.IsFinite(rangeMin))
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMin), rangeMin, "Scale range bounds must be finite.");
        }

        if (!double.IsFinite(rangeMax))
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMax), rangeMax, "Scale range bounds must be finite.");
        }

        if (rangeMin == rangeMax)
        {
            throw new ArgumentOutOfRangeException(nameof(rangeMax), rangeMax, "Scale range bounds must differ.");
        }
    }

    private static double ToEpochMilliseconds(DateTimeOffset value) =>
        (value.UtcDateTime.Ticks - UnixEpochTicks) / (double)TimeSpan.TicksPerMillisecond;
}
