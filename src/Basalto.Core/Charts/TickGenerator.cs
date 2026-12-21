namespace Basalto.Core.Charts;

/// <summary>
/// Generates axis tick values: numeric 1/2/5 ticks for linear or logarithmic domains and calendar-aware
/// ticks for time domains expressed in Unix epoch milliseconds.
/// </summary>
/// <remarks>
/// Numeric ticks use a 1/2/5 × 10^n step chosen so the domain is covered by at most approximately
/// <c>targetTickCount + 2</c> ticks whose first and last values are multiples of the step extending
/// slightly beyond the domain. Time ticks are aligned to UTC boundaries (multiples of the fixed step,
/// or UTC month starts aligned to January 1970 for calendar intervals) and cover the domain in the same
/// way, except that boundaries outside the representable <see cref="DateTimeOffset"/> range are omitted.
/// Reversed domains are accepted and produce ascending ticks.
/// </remarks>
public static class TickGenerator
{
    /// <summary>Maximum accepted value for a target tick count parameter.</summary>
    public const int MaxTargetTickCount = 10_000;

    private const double IndexEpsilon = 1e-12;
    private const double StepFractionEpsilon = 1e-12;
    private const double MillisecondsPerDay = 86_400_000.0;
    private const double AverageMonthMilliseconds = 30.436875 * MillisecondsPerDay;
    private const double AverageYearMilliseconds = 365.2425 * MillisecondsPerDay;
    private const long MinCalendarMonthIndex = -23628;
    private const long MaxCalendarMonthIndex = 96359;
    private const long MinTimeMilliseconds = -62_135_596_800_000;
    private const long MaxTimeMilliseconds = 253_402_300_799_999;

    private static readonly long[] FixedTimeStepsMilliseconds =
    [
        1, 2, 5, 10, 20, 50, 100, 200, 500,
        1_000, 2_000, 5_000, 10_000, 15_000, 30_000,
        60_000, 120_000, 300_000, 600_000, 900_000, 1_800_000,
        3_600_000, 7_200_000, 10_800_000, 21_600_000, 43_200_000,
        86_400_000, 172_800_000, 604_800_000, 1_209_600_000,
    ];

    private static readonly int[] MonthTimeSteps = [1, 3, 6, 12];

    /// <summary>
    /// Selects the smallest "nice" step (1, 2 or 5 times a power of ten) that is greater than or equal to
    /// <paramref name="range"/> divided by <paramref name="targetTickCount"/>.
    /// </summary>
    /// <param name="range">Non-zero span of the domain. Must be finite and greater than zero.</param>
    /// <param name="targetTickCount">Approximate number of intervals to cover, between 1 and <see cref="MaxTargetTickCount"/>.</param>
    /// <returns>The selected tick step.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="range"/> is not finite or is not positive, when the step cannot be
    /// represented, or when <paramref name="targetTickCount"/> is outside 1..<see cref="MaxTargetTickCount"/>.
    /// </exception>
    public static double NiceStep(double range, int targetTickCount)
    {
        if (!double.IsFinite(range) || range <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(range), range, "The tick range must be finite and greater than zero.");
        }

        ValidateTargetTickCount(targetTickCount);
        double rawStep = range / targetTickCount;
        if (!double.IsFinite(rawStep) || rawStep <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(range), range, "The tick range is too small or too large for the requested tick count.");
        }

        double exponent = Math.Floor(Math.Log10(rawStep));
        double magnitude = Math.Pow(10.0, exponent);
        double fraction = rawStep / magnitude;
        double niceFraction = fraction switch
        {
            <= 1 + StepFractionEpsilon => 1.0,
            <= 2 + StepFractionEpsilon => 2.0,
            <= 5 + StepFractionEpsilon => 5.0,
            _ => 10.0,
        };
        double step = niceFraction * magnitude;
        if (!double.IsFinite(step) || step <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(range), range, "The tick range is too small or too large for the requested tick count.");
        }

        return step;
    }

    /// <summary>
    /// Generates ascending numeric ticks that cover a continuous domain with 1/2/5 steps.
    /// </summary>
    /// <param name="domainMin">One end of the domain. Must be finite.</param>
    /// <param name="domainMax">The other end of the domain. Must be finite.</param>
    /// <param name="targetTickCount">Approximate tick count, between 1 and <see cref="MaxTargetTickCount"/>.</param>
    /// <returns>
    /// Read-only ascending ticks whose first and last values are multiples of the step surrounding the domain,
    /// or a single tick when both ends are equal.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when a domain bound is not finite, <paramref name="targetTickCount"/> is outside its range,
    /// or no representable step exists for the span.
    /// </exception>
    public static IReadOnlyList<double> Generate(double domainMin, double domainMax, int targetTickCount)
    {
        ValidateDomain(domainMin, domainMax);
        ValidateTargetTickCount(targetTickCount);
        if (domainMin == domainMax)
        {
            return Array.AsReadOnly([domainMin]);
        }

        double low = Math.Min(domainMin, domainMax);
        double high = Math.Max(domainMin, domainMax);
        double span = high - low;
        if (!double.IsFinite(span))
        {
            throw new ArgumentOutOfRangeException(nameof(domainMax), domainMax, "Tick domain span must be finite.");
        }

        double step = NiceStep(span, targetTickCount);

        double firstIndex = Math.Floor((low / step) + IndexEpsilon);
        double lastIndex = Math.Ceiling((high / step) - IndexEpsilon);
        int intervals = (int)Math.Round(lastIndex - firstIndex);
        double baseTick = firstIndex * step;
        double[] ticks = new double[intervals + 1];
        for (int i = 0; i < ticks.Length; i++)
        {
            ticks[i] = NormalizeTick(baseTick + (i * step), step);
        }

        return Array.AsReadOnly(ticks);
    }

    /// <summary>
    /// Generates ascending UTC calendar-aware ticks for a time domain expressed in Unix epoch milliseconds.
    /// </summary>
    /// <param name="domainMinUnixMilliseconds">One end of the domain in Unix epoch milliseconds.</param>
    /// <param name="domainMaxUnixMilliseconds">The other end of the domain in Unix epoch milliseconds.</param>
    /// <param name="targetTickCount">Approximate tick count, between 1 and <see cref="MaxTargetTickCount"/>.</param>
    /// <returns>
    /// Read-only ascending tick timestamps in Unix epoch milliseconds, aligned to UTC fixed-duration or calendar-month boundaries.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when a domain bound is not finite, lies outside the representable <see cref="DateTimeOffset"/> range,
    /// or when <paramref name="targetTickCount"/> is outside its range.
    /// </exception>
    public static IReadOnlyList<double> GenerateTime(
        double domainMinUnixMilliseconds,
        double domainMaxUnixMilliseconds,
        int targetTickCount)
    {
        ValidateDomain(
            domainMinUnixMilliseconds,
            domainMaxUnixMilliseconds,
            nameof(domainMinUnixMilliseconds),
            nameof(domainMaxUnixMilliseconds));
        ValidateTargetTickCount(targetTickCount);
        if (domainMinUnixMilliseconds == domainMaxUnixMilliseconds)
        {
            ValidateTimeRange(domainMinUnixMilliseconds, domainMinUnixMilliseconds);
            return Array.AsReadOnly([domainMinUnixMilliseconds]);
        }

        double low = Math.Min(domainMinUnixMilliseconds, domainMaxUnixMilliseconds);
        double high = Math.Max(domainMinUnixMilliseconds, domainMaxUnixMilliseconds);
        ValidateTimeRange(low, high);

        double desiredStep = (high - low) / targetTickCount;
        if (desiredStep <= FixedTimeStepsMilliseconds[^1])
        {
            foreach (long candidate in FixedTimeStepsMilliseconds)
            {
                if (candidate >= desiredStep)
                {
                    return GenerateFixedTicks(low, high, candidate);
                }
            }
        }

        if (desiredStep <= 12 * AverageMonthMilliseconds)
        {
            foreach (int months in MonthTimeSteps)
            {
                if (months * AverageMonthMilliseconds >= desiredStep)
                {
                    return GenerateCalendarTicks(low, high, months);
                }
            }
        }

        double rawYears = desiredStep / AverageYearMilliseconds;
        double stepYears = NiceStep(rawYears, 1);
        int stepMonths = checked((int)Math.Round(stepYears * 12.0));
        if (stepMonths < 12)
        {
            stepMonths = 12;
        }

        return GenerateCalendarTicks(low, high, stepMonths);
    }

    /// <summary>
    /// Generates ascending UTC calendar-aware ticks for a <see cref="DateTimeOffset"/> domain.
    /// </summary>
    /// <param name="domainMin">One end of the domain.</param>
    /// <param name="domainMax">The other end of the domain.</param>
    /// <param name="targetTickCount">Approximate tick count, between 1 and <see cref="MaxTargetTickCount"/>.</param>
    /// <returns>Read-only ascending ticks with zero (UTC) offset.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="targetTickCount"/> is outside its range.</exception>
    public static IReadOnlyList<DateTimeOffset> GenerateTime(
        DateTimeOffset domainMin,
        DateTimeOffset domainMax,
        int targetTickCount)
    {
        ValidateTargetTickCount(targetTickCount);
        if (domainMin == domainMax)
        {
            return Array.AsReadOnly([domainMin.ToUniversalTime()]);
        }

        DateTimeOffset low = domainMin <= domainMax ? domainMin : domainMax;
        DateTimeOffset high = domainMin <= domainMax ? domainMax : domainMin;
        IReadOnlyList<double> milliseconds = GenerateTime(
            low.ToUnixTimeMilliseconds(),
            high.ToUnixTimeMilliseconds(),
            targetTickCount);
        DateTimeOffset[] ticks = new DateTimeOffset[milliseconds.Count];
        for (int i = 0; i < ticks.Length; i++)
        {
            ticks[i] = DateTimeOffset.FromUnixTimeMilliseconds((long)milliseconds[i]);
        }

        return Array.AsReadOnly(ticks);
    }

    private static IReadOnlyList<double> GenerateFixedTicks(double low, double high, long stepMilliseconds)
    {
        long firstIndex = (long)Math.Floor(low / stepMilliseconds);
        long lastIndex = (long)Math.Ceiling(high / stepMilliseconds);
        long count = lastIndex - firstIndex + 1;
        if (count <= 0 || count > MaxTargetTickCount + 3)
        {
            throw new InvalidOperationException("The selected time tick step produced an unexpected tick count.");
        }

        double[] ticks = new double[count];
        for (int i = 0; i < ticks.Length; i++)
        {
            ticks[i] = (firstIndex + i) * (double)stepMilliseconds;
        }

        return Array.AsReadOnly(ticks);
    }

    private static IReadOnlyList<double> GenerateCalendarTicks(double low, double high, int stepMonths)
    {
        long minMonth = ToUtcMonthIndex(Math.Floor(low));
        long maxMonth = ToUtcMonthIndex(Math.Floor(high));
        long firstStep = FloorDivide(minMonth, stepMonths);
        List<double> ticks = new();
        long maxIterations = MaxTargetTickCount + 4;

        for (long iteration = 0; iteration < maxIterations; iteration++)
        {
            long totalMonths = (firstStep + iteration) * stepMonths;
            if (totalMonths > MaxCalendarMonthIndex)
            {
                break;
            }

            if (totalMonths < MinCalendarMonthIndex)
            {
                continue;
            }

            DateTimeOffset boundary = DateTimeOffset.UnixEpoch.AddMonths(checked((int)totalMonths));
            double tickMilliseconds = boundary.ToUnixTimeMilliseconds();
            ticks.Add(tickMilliseconds);
            if (tickMilliseconds >= high)
            {
                break;
            }
        }

        return Array.AsReadOnly(ticks.ToArray());
    }

    private static long ToUtcMonthIndex(double milliseconds)
    {
        DateTimeOffset instant = DateTimeOffset.FromUnixTimeMilliseconds((long)milliseconds);
        return ((instant.UtcDateTime.Year - 1970L) * 12L) + (instant.UtcDateTime.Month - 1L);
    }

    private static long FloorDivide(long dividend, long divisor)
    {
        long quotient = dividend / divisor;
        long remainder = dividend % divisor;
        if (remainder < 0)
        {
            quotient--;
        }

        return quotient;
    }

    private static double NormalizeTick(double value, double step)
    {
        if (value == 0)
        {
            return 0.0;
        }

        int decimals = -(int)Math.Floor(Math.Log10(step));
        if (decimals is >= 1 and <= 12)
        {
            return Math.Round(value, decimals);
        }

        return value;
    }

    private static void ValidateDomain(
        double domainMin,
        double domainMax,
        string minParamName = "domainMin",
        string maxParamName = "domainMax")
    {
        if (!double.IsFinite(domainMin))
        {
            throw new ArgumentOutOfRangeException(minParamName, domainMin, "Tick domain bounds must be finite.");
        }

        if (!double.IsFinite(domainMax))
        {
            throw new ArgumentOutOfRangeException(maxParamName, domainMax, "Tick domain bounds must be finite.");
        }
    }

    private static void ValidateTargetTickCount(int targetTickCount)
    {
        if (targetTickCount is < 1 or > MaxTargetTickCount)
        {
            throw new ArgumentOutOfRangeException(
                nameof(targetTickCount),
                targetTickCount,
                $"Target tick count must be between 1 and {MaxTargetTickCount}.");
        }
    }

    private static void ValidateTimeRange(double low, double high)
    {
        if (low < MinTimeMilliseconds || high > MaxTimeMilliseconds)
        {
            throw new ArgumentOutOfRangeException(
                high > MaxTimeMilliseconds ? "domainMaxUnixMilliseconds" : "domainMinUnixMilliseconds",
                high > MaxTimeMilliseconds ? high : low,
                "Time tick domains must lie within the representable DateTimeOffset range.");
        }
    }
}
