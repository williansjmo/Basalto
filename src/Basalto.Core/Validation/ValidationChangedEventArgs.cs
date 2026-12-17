namespace Basalto.Core.Validation;

/// <summary>
/// Event data raised by <see cref="ValidationEngine.ValidationChanged"/> after a field's errors change.
/// </summary>
public sealed class ValidationChangedEventArgs : EventArgs
{
    /// <summary>
    /// Initializes the event data.
    /// </summary>
    /// <param name="field">Field whose errors changed.</param>
    /// <param name="fieldErrors">Current errors of that field.</param>
    /// <param name="errors">Aggregated errors of every registered field.</param>
    public ValidationChangedEventArgs(
        string field,
        IReadOnlyList<ValidationError> fieldErrors,
        IReadOnlyList<ValidationError> errors)
    {
        Field = field;
        FieldErrors = fieldErrors;
        Errors = errors;
    }

    /// <summary>Gets the field whose errors changed.</summary>
    public string Field { get; }

    /// <summary>Gets the current errors of <see cref="Field"/> in rule order.</summary>
    public IReadOnlyList<ValidationError> FieldErrors { get; }

    /// <summary>Gets the aggregated errors of every registered field in registration order.</summary>
    public IReadOnlyList<ValidationError> Errors { get; }

    /// <summary>Gets a value indicating whether any registered field currently has errors.</summary>
    public bool HasErrors => Errors.Count != 0;

    /// <summary>Gets a value indicating whether every registered field is free of errors.</summary>
    public bool IsValid => Errors.Count == 0;
}
