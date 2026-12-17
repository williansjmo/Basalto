namespace Basalto.Core.Validation;

/// <summary>
/// Describes one validation failure associated with a field.
/// </summary>
/// <param name="Field">Field key that failed validation.</param>
/// <param name="Message">Human-readable error message.</param>
/// <param name="Code">Optional machine-readable rule code.</param>
public sealed record ValidationError(string Field, string Message, string? Code = null)
{
    /// <summary>Gets the field key that failed validation.</summary>
    /// <exception cref="ArgumentException">Thrown when the field is null, empty or whitespace.</exception>
    public string Field { get; init; } = string.IsNullOrWhiteSpace(Field)
        ? throw new ArgumentException("A validation error requires a non-empty field key.", nameof(Field))
        : Field;

    /// <summary>Gets the human-readable error message.</summary>
    /// <exception cref="ArgumentException">Thrown when the message is null, empty or whitespace.</exception>
    public string Message { get; init; } = string.IsNullOrWhiteSpace(Message)
        ? throw new ArgumentException("A validation error requires a non-empty message.", nameof(Message))
        : Message;

    /// <summary>Gets the optional machine-readable rule code.</summary>
    /// <exception cref="ArgumentException">Thrown when the code is empty or whitespace.</exception>
    public string? Code { get; init; } = Code is not null && string.IsNullOrWhiteSpace(Code)
        ? throw new ArgumentException("A validation error code cannot be empty or whitespace.", nameof(Code))
        : Code;
}
