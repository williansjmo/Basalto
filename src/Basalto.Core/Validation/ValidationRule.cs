namespace Basalto.Core.Validation;

/// <summary>
/// A synchronous validation rule for a value of type <typeparamref name="T"/>.
/// When the predicate returns <see langword="false"/>, the rule reports its <see cref="Message"/> and optional <see cref="Code"/>.
/// </summary>
/// <typeparam name="T">Type of the value being validated.</typeparam>
public sealed class ValidationRule<T>
{
    private readonly Func<T, bool> _predicate;

    /// <summary>
    /// Initializes a rule from a predicate.
    /// </summary>
    /// <param name="predicate">Returns <see langword="true"/> when the value is valid.</param>
    /// <param name="message">Error message reported when <paramref name="predicate"/> returns <see langword="false"/>.</param>
    /// <param name="code">Optional machine-readable rule code.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="predicate"/> or <paramref name="message"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="message"/> is empty or whitespace, or when <paramref name="code"/> is empty or whitespace.</exception>
    public ValidationRule(Func<T, bool> predicate, string message, string? code = null)
    {
        ArgumentNullException.ThrowIfNull(predicate);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        if (code is not null)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(code);
        }

        _predicate = predicate;
        Message = message;
        Code = code;
    }

    /// <summary>Gets the error message reported when the rule fails.</summary>
    public string Message { get; }

    /// <summary>Gets the optional machine-readable rule code.</summary>
    public string? Code { get; }

    /// <summary>
    /// Evaluates whether a value satisfies the rule.
    /// </summary>
    /// <param name="value">Value to validate.</param>
    /// <returns><see langword="true"/> when the value is valid; otherwise <see langword="false"/>.</returns>
    public bool IsValid(T value) => _predicate(value);
}
