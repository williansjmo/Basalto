namespace Basalto.Core.Motion;

/// <summary>
/// A value transition driven either by a timed <see cref="AnimationSpec"/> (delay, duration and easing) or by
/// a physically based <see cref="SpringSpec"/>. Honors <see cref="MotionPreference.Reduced"/> by resolving
/// immediately to the final value.
/// </summary>
/// <remarks>
/// The <see langword="default"/> value is a timed instant transition (the <see cref="AnimationSpec"/> default).
/// </remarks>
public readonly record struct Transition
{
    private readonly bool _isSpring;
    private readonly AnimationSpec _animation;
    private readonly SpringSpec _spring;

    /// <summary>
    /// Initializes a timed transition.
    /// </summary>
    /// <param name="animation">Timed animation specification.</param>
    public Transition(AnimationSpec animation)
        : this(false, animation, default)
    {
    }

    /// <summary>
    /// Initializes a spring transition.
    /// </summary>
    /// <param name="spring">Spring specification.</param>
    public Transition(SpringSpec spring)
        : this(true, default, spring)
    {
    }

    private Transition(bool isSpring, AnimationSpec animation, SpringSpec spring)
    {
        _isSpring = isSpring;
        _animation = animation;
        _spring = spring;
    }

    /// <summary>Gets a value indicating whether the transition is driven by a <see cref="SpringSpec"/>.</summary>
    public bool IsSpring => _isSpring;

    /// <summary>Gets the timed animation specification (the <see langword="default"/> when <see cref="IsSpring"/> is <see langword="true"/>).</summary>
    public AnimationSpec Animation => _animation;

    /// <summary>Gets the spring specification (the <see langword="default"/> when <see cref="IsSpring"/> is <see langword="false"/>).</summary>
    public SpringSpec Spring => _spring;

    /// <summary>
    /// Evaluates the normalized transition value at <paramref name="elapsed"/>.
    /// </summary>
    /// <param name="elapsed">Elapsed time since the transition started.</param>
    /// <param name="preference">Motion preference. Defaults to <see cref="MotionPreference.Full"/>.</param>
    /// <returns>
    /// <see langword="1"/> immediately when motion is reduced or the transition completed; the eased or spring value otherwise.
    /// </returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="preference"/> is not defined or when a spring transition receives negative elapsed time.
    /// </exception>
    public double Evaluate(TimeSpan elapsed, MotionPreference preference = MotionPreference.Full)
    {
        if (preference is not (MotionPreference.Full or MotionPreference.Reduced))
        {
            throw new ArgumentOutOfRangeException(nameof(preference), preference, "Unknown motion preference.");
        }

        if (preference == MotionPreference.Reduced)
        {
            return 1.0;
        }

        if (!_isSpring)
        {
            return _animation.Evaluate(elapsed);
        }

        if (elapsed < TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(elapsed), elapsed, "Elapsed time cannot be negative.");
        }

        return _spring.Evaluate(elapsed.TotalSeconds);
    }

    /// <summary>
    /// Interpolates between <paramref name="from"/> and <paramref name="to"/> at <paramref name="elapsed"/>.
    /// </summary>
    /// <param name="from">Value at the start of the transition.</param>
    /// <param name="to">Value at the end of the transition.</param>
    /// <param name="elapsed">Elapsed time since the transition started.</param>
    /// <param name="preference">Motion preference. Defaults to <see cref="MotionPreference.Full"/>.</param>
    /// <returns>The interpolated value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a bound is not finite or the transition arguments are invalid.</exception>
    public double Interpolate(
        double from,
        double to,
        TimeSpan elapsed,
        MotionPreference preference = MotionPreference.Full)
    {
        if (!double.IsFinite(from))
        {
            throw new ArgumentOutOfRangeException(nameof(from), from, "Interpolation bounds must be finite.");
        }

        if (!double.IsFinite(to))
        {
            throw new ArgumentOutOfRangeException(nameof(to), to, "Interpolation bounds must be finite.");
        }

        return from + ((to - from) * Evaluate(elapsed, preference));
    }
}
