using Basalto.Core.Theming;

namespace Basalto.Core.Motion;

/// <summary>
/// Damped harmonic spring specification (<c>m x'' + c x' + k x = 0</c>) normalized from 0 to 1.
/// Supports underdamped, critically damped and overdamped regimes; the defaults match the
/// generated <c>motion.spring.*</c> tokens.
/// </summary>
/// <remarks>
/// <c>new SpringSpec()</c> uses the token defaults; <see langword="default"/> produces an invalid zero-parameter
/// spring and evaluating it throws <see cref="InvalidOperationException"/>.
/// </remarks>
public readonly record struct SpringSpec
{
    /// <summary>
    /// Initializes a spring specification with the generated <c>motion.spring.*</c> token defaults.
    /// </summary>
    public SpringSpec()
        : this(DesignTokens.SpringStiffness, DesignTokens.SpringDamping, DesignTokens.SpringMass)
    {
    }

    /// <summary>
    /// Initializes a spring specification.
    /// </summary>
    /// <param name="stiffness">Spring constant <c>k</c>. Must be finite and greater than zero.</param>
    /// <param name="damping">Damping coefficient <c>c</c>. Must be finite and zero or greater.</param>
    /// <param name="mass">Oscillating mass <c>m</c>. Must be finite and greater than zero.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a parameter is not finite or is outside its valid range.</exception>
    public SpringSpec(double stiffness, double damping, double mass)
    {
        ValidatePositive(stiffness, nameof(stiffness));
        if (!double.IsFinite(damping) || damping < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(damping), damping, "Spring damping must be finite and zero or greater.");
        }

        ValidatePositive(mass, nameof(mass));
        Stiffness = stiffness;
        Damping = damping;
        Mass = mass;
    }

    /// <summary>Gets the spring constant <c>k</c>.</summary>
    public double Stiffness { get; }

    /// <summary>Gets the damping coefficient <c>c</c>.</summary>
    public double Damping { get; }

    /// <summary>Gets the oscillating mass <c>m</c>.</summary>
    public double Mass { get; }

    /// <summary>Gets the natural angular frequency <c>sqrt(k / m)</c> in radians per second.</summary>
    public double NaturalFrequency => IsValid ? Math.Sqrt(Stiffness / Mass) : double.NaN;

    /// <summary>Gets the damping ratio <c>c / (2 * sqrt(k * m))</c>; below 1 is underdamped, 1 critical, above 1 overdamped.</summary>
    public double DampingRatio => IsValid ? Damping / (2.0 * Math.Sqrt(Stiffness * Mass)) : double.NaN;

    private bool IsValid =>
        double.IsFinite(Stiffness) && Stiffness > 0
        && double.IsFinite(Damping) && Damping >= 0
        && double.IsFinite(Mass) && Mass > 0;

    /// <summary>
    /// Evaluates the normalized spring position at <paramref name="time"/> seconds, starting at 0 and
    /// settling at 1. Underdamped springs may overshoot beyond 1.
    /// </summary>
    /// <param name="time">Elapsed time in seconds. Must be finite and zero or greater.</param>
    /// <param name="initialVelocity">Initial velocity of the normalized position in units per second. Defaults to zero.</param>
    /// <returns>The normalized position at <paramref name="time"/>.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="time"/> is negative or not finite, or <paramref name="initialVelocity"/> is not finite.</exception>
    /// <exception cref="InvalidOperationException">Thrown when called on a default (uninitialized) <see cref="SpringSpec"/>.</exception>
    public double Evaluate(double time, double initialVelocity = 0)
    {
        if (!IsValid)
        {
            throw new InvalidOperationException("SpringSpec must be created with its constructor before evaluation.");
        }

        if (!double.IsFinite(time) || time < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(time), time, "Time must be finite and zero or greater.");
        }

        if (!double.IsFinite(initialVelocity))
        {
            throw new ArgumentOutOfRangeException(nameof(initialVelocity), initialVelocity, "Initial velocity must be finite.");
        }

        if (time == 0)
        {
            return 0.0;
        }

        double omega = Math.Sqrt(Stiffness / Mass);
        double zeta = Damping / (2.0 * Math.Sqrt(Stiffness * Mass));
        const double y0 = -1.0;
        double displacement;

        if (Math.Abs(zeta - 1.0) < 1e-9)
        {
            double decay = Math.Exp(-omega * time);
            displacement = (y0 + ((initialVelocity + (omega * y0)) * time)) * decay;
        }
        else if (zeta < 1.0)
        {
            double omegaDamped = omega * Math.Sqrt(1.0 - (zeta * zeta));
            double decay = Math.Exp(-zeta * omega * time);
            double cosineCoefficient = y0;
            double sineCoefficient = (initialVelocity + (zeta * omega * y0)) / omegaDamped;
            displacement = decay
                * ((cosineCoefficient * Math.Cos(omegaDamped * time))
                    + (sineCoefficient * Math.Sin(omegaDamped * time)));
        }
        else
        {
            double root = omega * Math.Sqrt((zeta * zeta) - 1.0);
            double r1 = (-zeta * omega) + root;
            double r2 = (-zeta * omega) - root;
            double a = (initialVelocity - (y0 * r2)) / (r1 - r2);
            double b = y0 - a;
            displacement = (a * Math.Exp(r1 * time)) + (b * Math.Exp(r2 * time));
        }

        return 1.0 + displacement;
    }

    /// <summary>
    /// Interpolates between <paramref name="from"/> and <paramref name="to"/> using the spring position at
    /// <paramref name="time"/> seconds.
    /// </summary>
    /// <param name="from">Value at time zero.</param>
    /// <param name="to">Settled value.</param>
    /// <param name="time">Elapsed time in seconds.</param>
    /// <param name="initialVelocity">Initial normalized velocity. Defaults to zero.</param>
    /// <returns>The interpolated value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when a bound or the initial velocity is not finite, or time is invalid.</exception>
    public double Interpolate(double from, double to, double time, double initialVelocity = 0)
    {
        if (!double.IsFinite(from))
        {
            throw new ArgumentOutOfRangeException(nameof(from), from, "Interpolation bounds must be finite.");
        }

        if (!double.IsFinite(to))
        {
            throw new ArgumentOutOfRangeException(nameof(to), to, "Interpolation bounds must be finite.");
        }

        return from + ((to - from) * Evaluate(time, initialVelocity));
    }

    private static void ValidatePositive(double value, string paramName)
    {
        if (!double.IsFinite(value) || value <= 0)
        {
            throw new ArgumentOutOfRangeException(paramName, value, "Spring parameters must be finite and greater than zero.");
        }
    }
}
