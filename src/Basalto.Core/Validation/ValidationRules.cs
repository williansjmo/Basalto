using System.Globalization;
using System.Text.RegularExpressions;

namespace Basalto.Core.Validation;

/// <summary>
/// Factory helpers for common validation rules. Default messages are English; pass a custom message to localize them.
/// </summary>
public static class ValidationRules
{
    private static readonly TimeSpan RegexTimeout = TimeSpan.FromSeconds(1);

    private static readonly Regex EmailRegex = new(
        @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
        RegexOptions.CultureInvariant | RegexOptions.Compiled,
        RegexTimeout);

    /// <summary>
    /// Creates a rule that requires a non-null, non-empty and non-whitespace string.
    /// </summary>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>required</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    public static ValidationRule<string> Required(string? message = null, string? code = "required") =>
        new(
            value => !string.IsNullOrWhiteSpace(value),
            message ?? "This field is required.",
            code);

    /// <summary>
    /// Creates a rule that requires a string whose length is at least <paramref name="minLength"/>.
    /// A null value is treated as length 0.
    /// </summary>
    /// <param name="minLength">Minimum number of characters. Must be zero or greater.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>minLength</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="minLength"/> is negative.</exception>
    public static ValidationRule<string> MinLength(int minLength, string? message = null, string? code = "minLength")
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minLength);

        return new(
            value => (value?.Length ?? 0) >= minLength,
            message ?? string.Create(CultureInfo.InvariantCulture, $"Must be at least {minLength} characters."),
            code);
    }

    /// <summary>
    /// Creates a rule that requires a string whose length is at most <paramref name="maxLength"/>.
    /// A null value is treated as length 0.
    /// </summary>
    /// <param name="maxLength">Maximum number of characters. Must be zero or greater.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>maxLength</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="maxLength"/> is negative.</exception>
    public static ValidationRule<string> MaxLength(int maxLength, string? message = null, string? code = "maxLength")
    {
        ArgumentOutOfRangeException.ThrowIfNegative(maxLength);

        return new(
            value => (value?.Length ?? 0) <= maxLength,
            message ?? string.Create(CultureInfo.InvariantCulture, $"Must be at most {maxLength} characters."),
            code);
    }

    /// <summary>
    /// Creates a rule that requires a string whose length is between <paramref name="minLength"/> and <paramref name="maxLength"/> inclusive.
    /// A null value is treated as length 0.
    /// </summary>
    /// <param name="minLength">Minimum number of characters. Must be zero or greater.</param>
    /// <param name="maxLength">Maximum number of characters. Must be at least <paramref name="minLength"/>.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>length</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="minLength"/> is negative or <paramref name="maxLength"/> is less than <paramref name="minLength"/>.</exception>
    public static ValidationRule<string> Length(int minLength, int maxLength, string? message = null, string? code = "length")
    {
        ArgumentOutOfRangeException.ThrowIfNegative(minLength);
        if (maxLength < minLength)
        {
            throw new ArgumentOutOfRangeException(nameof(maxLength), maxLength, "Maximum length must be at least the minimum length.");
        }

        return new(
            value =>
            {
                int length = value?.Length ?? 0;
                return length >= minLength && length <= maxLength;
            },
            message ?? string.Create(CultureInfo.InvariantCulture, $"Must be between {minLength} and {maxLength} characters."),
            code);
    }

    /// <summary>
    /// Creates a rule that requires a non-null string matching a regular expression. Matching is case-sensitive and
    /// uses a one-second timeout; a timeout is reported as a validation failure.
    /// </summary>
    /// <param name="pattern">Regular expression pattern.</param>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>pattern</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="pattern"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="pattern"/> is not a valid regular expression.</exception>
    public static ValidationRule<string> Pattern(string pattern, string? message = null, string? code = "pattern")
    {
        ArgumentNullException.ThrowIfNull(pattern);
        var regex = new Regex(pattern, RegexOptions.CultureInvariant, RegexTimeout);

        return new(
            value => value is not null && IsMatch(regex, value),
            message ?? "Invalid format.",
            code);
    }

    /// <summary>
    /// Creates a rule that requires a non-null string with a basic email shape (<c>local@domain.tld</c>).
    /// </summary>
    /// <param name="message">Optional custom error message.</param>
    /// <param name="code">Rule code; defaults to <c>email</c>. Pass <see langword="null"/> to omit it.</param>
    /// <returns>The created rule.</returns>
    public static ValidationRule<string> Email(string? message = null, string? code = "email") =>
        new(
            value => value is not null && IsMatch(EmailRegex, value),
            message ?? "Enter a valid email address.",
            code);

    private static bool IsMatch(Regex regex, string value)
    {
        try
        {
            return regex.IsMatch(value);
        }
        catch (RegexMatchTimeoutException)
        {
            return false;
        }
    }
}
