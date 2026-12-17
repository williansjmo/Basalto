using Basalto.Core.Theming;

namespace Basalto.Core.Motion;

/// <summary>
/// Timed animation description: delay, duration and easing curve, plus helpers to sample eased progress
/// and interpolate values. Presets mirror the generated <c>motion.duration.*</c> tokens.
/// </summary>
/// <remarks>
/// The <see langword="default"/> value is an instant animation: zero delay, zero duration and linear easing.
/// </remarks>
public readonly record struct AnimationSpec
{
    /// <summary>
    /// Initializes a timed animation specification.
    /// </summary>
    /// <param name="duration">Animation duration. Must be zero or greater.</param>
    /// <param name="easing">Easing curve. Defaults to linear.</param>
    /// <param name="delay">Delay before the animation starts. Must be zero or greater.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="duration"/> or <paramref name="delay"/> is negative.</exception>
    public AnimationSpec(TimeSpan duration, Easing easing = default, TimeSpan delay = default)
    {
        if (duration < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(duration), duration, "Duration cannot be negative.");
        }

        if (delay < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(delay), delay, "Delay cannot be negative.");
        }

        Duration = duration;
        Easing = easing;
        Delay = delay;
    }

    /// <summary>Gets the instant preset (zero delay, zero duration, linear easing). This is the <see langword="default"/> value.</summary>
    public static AnimationSpec Instant => default;

    /// <summary>Gets the fast preset (100 ms, standard easing).</summary>
    public static AnimationSpec Fast =>
        new(TimeSpan.FromMilliseconds(DesignTokens.DurationFast), Easing.Standard);

    /// <summary>Gets the normal preset (150 ms, standard easing).</summary>
    public static AnimationSpec Normal =>
        new(TimeSpan.FromMilliseconds(DesignTokens.DurationNormal), Easing.Standard);

    /// <summary>Gets the slow preset (250 ms, standard easing).</summary>
    public static AnimationSpec Slow =>
        new(TimeSpan.FromMilliseconds(DesignTokens.DurationSlow), Easing.Standard);

    /// <summary>Gets the emphasized preset (400 ms, emphasized easing).</summary>
    public static AnimationSpec Emphasized =>
        new(TimeSpan.FromMilliseconds(DesignTokens.DurationEmphasized), Easing.Emphasized);

    /// <summary>Gets the animation duration.</summary>
    public TimeSpan Duration { get; }

    /// <summary>Gets the delay before the animation starts.</summary>
    public TimeSpan Delay { get; }

    /// <summary>Gets the easing curve applied to linear progress.</summary>
    public Easing Easing { get; }

    /// <summary>Gets the sum of <see cref="Delay"/> and <see cref="Duration"/>.</summary>
    public TimeSpan TotalDuration => Delay + Duration;

    /// <summary>
    /// Returns this specification when motion is enabled, or <see cref="Instant"/> when motion is reduced.
    /// </summary>
    /// <param name="preference">Motion preference to apply.</param>
    /// <returns>The effective animation specification.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="preference"/> is not defined.</exception>
    public AnimationSpec For(MotionPreference preference) => preference switch
    {
        MotionPreference.Full => this,
        MotionPreference.Reduced => Instant,
        _ => throw new ArgumentOutOfRangeException(nameof(preference), preference, "Unknown motion preference."),
    };

    /// <summary>
    /// Computes linear, unclamped-by-easing progress at <paramref name="elapsed"/>: 0 before <see cref="Delay"/>,
    /// 1 after <see cref="TotalDuration"/>, and clamped 0..1 in between.
    /// </summary>
    /// <param name="elapsed">Elapsed time since the animation was scheduled.</param>
    /// <returns>The linear progress in 0..1.</returns>
    public double NormalizedProgress(TimeSpan elapsed)
    {
        if (elapsed < Delay)
        {
            return 0.0;
        }

        if (Duration == TimeSpan.Zero || elapsed >= Delay + Duration)
        {
            return 1.0;
        }

        return (double)(elapsed - Delay).Ticks / Duration.Ticks;
    }

    /// <summary>
    /// Evaluates the eased progress at <paramref name="elapsed"/>.
    /// </summary>
    /// <param name="elapsed">Elapsed time since the animation was scheduled.</param>
    /// <returns>The eased progress value.</returns>
    public double Evaluate(TimeSpan elapsed) => Easing.Evaluate(NormalizedProgress(elapsed));

    /// <summary>
    /// Interpolates between <paramref name="from"/> and <paramref name="to"/> at <paramref name="elapsed"/>.
    /// </summary>
    /// <param name="from">Value at the start of the animation.</param>
    /// <param name="to">Value at the end of the animation.</param>
    /// <param name="elapsed">Elapsed time since the animation was scheduled.</param>
    /// <returns>The interpolated value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="from"/> or <paramref name="to"/> is not finite.</exception>
    public double Interpolate(double from, double to, TimeSpan elapsed)
    {
        if (!double.IsFinite(from))
        {
            throw new ArgumentOutOfRangeException(nameof(from), from, "Interpolation bounds must be finite.");
        }

        if (!double.IsFinite(to))
        {
            throw new ArgumentOutOfRangeException(nameof(to), to, "Interpolation bounds must be finite.");
        }

        return from + ((to - from) * Evaluate(elapsed));
    }
}
