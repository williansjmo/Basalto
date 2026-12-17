namespace Basalto.Core.Validation;

/// <summary>
/// Headless multi-field validation coordinator. Fields are registered with a typed value provider and one or more
/// <see cref="ValidationRule{T}"/> instances; validation is explicit (on change, blur or submit) and errors are
/// aggregated across all fields for form summaries and ARIA live regions.
/// </summary>
/// <remarks>
/// <para>
/// Fields are stored in registration order with ordinal name comparison. Validation is explicit: a field without
/// errors (including one not yet validated) does not make <see cref="IsValid"/> false.
/// </para>
/// <para>
/// The engine is intended for the UI thread of a form and is not thread-safe. Rules run synchronously and all rules
/// of a field are evaluated so every failure is reported in rule order.
/// </para>
/// </remarks>
public sealed class ValidationEngine
{
    private readonly List<FieldRegistration> _fieldOrder = [];
    private readonly Dictionary<string, FieldRegistration> _fields = new(StringComparer.Ordinal);

    /// <summary>
    /// Raised after the error list of a field changes: when validation finds a different set of errors,
    /// or when errors are cleared by reset, unregistration or field re-registration.
    /// </summary>
    public event EventHandler<ValidationChangedEventArgs>? ValidationChanged;

    /// <summary>Gets the registered field names in registration order.</summary>
    public IReadOnlyList<string> Fields
    {
        get
        {
            var names = new string[_fieldOrder.Count];
            for (int i = 0; i < names.Length; i++)
            {
                names[i] = _fieldOrder[i].Name;
            }

            return Array.AsReadOnly(names);
        }
    }

    /// <summary>Gets a value indicating whether any registered field currently has errors.</summary>
    public bool HasErrors
    {
        get
        {
            foreach (FieldRegistration registration in _fieldOrder)
            {
                if (registration.Errors.Length != 0)
                {
                    return true;
                }
            }

            return false;
        }
    }

    /// <summary>Gets a value indicating whether no registered field currently has errors.</summary>
    public bool IsValid => !HasErrors;

    /// <summary>Gets the aggregated errors of every registered field in registration order.</summary>
    public IReadOnlyList<ValidationError> Errors
    {
        get
        {
            var all = new List<ValidationError>();
            foreach (FieldRegistration registration in _fieldOrder)
            {
                all.AddRange(registration.Errors);
            }

            return Array.AsReadOnly(all.ToArray());
        }
    }

    /// <summary>
    /// Registers a field with a typed value provider and its rules, replacing any previous registration for the same name.
    /// Replacing a field clears its errors and raises <see cref="ValidationChanged"/> if it had any.
    /// The rules array is copied, so later changes to the caller's array do not affect validation.
    /// </summary>
    /// <typeparam name="TField">Type of the field value.</typeparam>
    /// <param name="field">Non-empty field key (ordinal comparison).</param>
    /// <param name="valueProvider">Returns the current value to validate each time the field is validated.</param>
    /// <param name="rules">Rules evaluated in order. At least one rule is required.</param>
    /// <exception cref="ArgumentException">Thrown when <paramref name="field"/> is empty or whitespace, <paramref name="rules"/> is empty, or <paramref name="rules"/> contains a null entry.</exception>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="field"/>, <paramref name="valueProvider"/> or <paramref name="rules"/> is null.</exception>
    public void RegisterField<TField>(
        string field,
        Func<TField> valueProvider,
        params ValidationRule<TField>[] rules)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        ArgumentNullException.ThrowIfNull(valueProvider);
        ArgumentNullException.ThrowIfNull(rules);
        if (rules.Length == 0)
        {
            throw new ArgumentException("At least one validation rule is required.", nameof(rules));
        }

        foreach (ValidationRule<TField>? rule in rules)
        {
            if (rule is null)
            {
                throw new ArgumentException("Validation rules cannot contain null entries.", nameof(rules));
            }
        }

        ValidationRule<TField>[] snapshot = rules.ToArray();
        var registration = new FieldRegistration(field, () => Evaluate(field, valueProvider, snapshot));

        if (_fields.TryGetValue(field, out FieldRegistration? previous))
        {
            int index = _fieldOrder.IndexOf(previous);
            _fieldOrder[index] = registration;
            _fields[field] = registration;

            if (previous.Errors.Length != 0)
            {
                RaiseChanged(field, Array.Empty<ValidationError>());
            }
        }
        else
        {
            _fieldOrder.Add(registration);
            _fields[field] = registration;
        }
    }

    /// <summary>
    /// Removes a field registration and its errors. Raises <see cref="ValidationChanged"/> when the removed field had errors.
    /// </summary>
    /// <param name="field">Field key.</param>
    /// <returns><see langword="true"/> when the field was registered and removed; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="field"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="field"/> is empty or whitespace.</exception>
    public bool UnregisterField(string field)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        if (!_fields.Remove(field, out FieldRegistration? registration))
        {
            return false;
        }

        _fieldOrder.Remove(registration);
        if (registration.Errors.Length != 0)
        {
            RaiseChanged(field, Array.Empty<ValidationError>());
        }

        return true;
    }

    /// <summary>
    /// Validates one registered field against its current value and updates its errors.
    /// </summary>
    /// <param name="field">Field key.</param>
    /// <returns><see langword="true"/> when the field has no errors after validation; otherwise <see langword="false"/>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="field"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="field"/> is empty or whitespace.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when no rules are registered for <paramref name="field"/>.</exception>
    public bool ValidateField(string field)
    {
        FieldRegistration registration = GetRegistration(field);
        ValidateRegistration(registration);
        return registration.Errors.Length == 0;
    }

    /// <summary>
    /// Validates every registered field in registration order and updates their errors.
    /// </summary>
    /// <returns><see langword="true"/> when no field has errors after validation; otherwise <see langword="false"/>.</returns>
    public bool ValidateAll()
    {
        foreach (FieldRegistration registration in _fieldOrder.ToArray())
        {
            ValidateRegistration(registration);
        }

        return !HasErrors;
    }

    /// <summary>
    /// Gets the current errors of a registered field.
    /// </summary>
    /// <param name="field">Field key.</param>
    /// <returns>The field errors in rule order, or an empty list when the field has no errors or has not been validated.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="field"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="field"/> is empty or whitespace.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when no rules are registered for <paramref name="field"/>.</exception>
    public IReadOnlyList<ValidationError> GetErrors(string field) =>
        Array.AsReadOnly(GetRegistration(field).Errors);

    /// <summary>
    /// Clears the errors of one registered field without re-running its rules.
    /// </summary>
    /// <param name="field">Field key.</param>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="field"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="field"/> is empty or whitespace.</exception>
    /// <exception cref="KeyNotFoundException">Thrown when no rules are registered for <paramref name="field"/>.</exception>
    public void ResetField(string field)
    {
        FieldRegistration registration = GetRegistration(field);
        ClearErrors(registration);
    }

    /// <summary>
    /// Clears the errors of every registered field without re-running their rules.
    /// </summary>
    public void Reset()
    {
        foreach (FieldRegistration registration in _fieldOrder.ToArray())
        {
            ClearErrors(registration);
        }
    }

    private static ValidationError[] Evaluate<TField>(
        string field,
        Func<TField> valueProvider,
        ValidationRule<TField>[] rules)
    {
        TField value = valueProvider();
        var errors = new List<ValidationError>();
        foreach (ValidationRule<TField> rule in rules)
        {
            if (!rule.IsValid(value))
            {
                errors.Add(new ValidationError(field, rule.Message, rule.Code));
            }
        }

        return errors.ToArray();
    }

    private static bool ErrorsEqual(ValidationError[] left, ValidationError[] right)
    {
        if (left.Length != right.Length)
        {
            return false;
        }

        for (int i = 0; i < left.Length; i++)
        {
            if (!left[i].Equals(right[i]))
            {
                return false;
            }
        }

        return true;
    }

    private FieldRegistration GetRegistration(string field)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        if (!_fields.TryGetValue(field, out FieldRegistration? registration))
        {
            throw new KeyNotFoundException($"No validation rules are registered for field '{field}'.");
        }

        return registration;
    }

    private void ValidateRegistration(FieldRegistration registration)
    {
        ValidationError[] newErrors = registration.Evaluate();
        if (!ErrorsEqual(registration.Errors, newErrors))
        {
            registration.Errors = newErrors;
            RaiseChanged(registration.Name, newErrors);
        }
    }

    private void ClearErrors(FieldRegistration registration)
    {
        if (registration.Errors.Length != 0)
        {
            registration.Errors = [];
            RaiseChanged(registration.Name, Array.Empty<ValidationError>());
        }
    }

    private void RaiseChanged(string field, IReadOnlyList<ValidationError> fieldErrors)
    {
        var args = new ValidationChangedEventArgs(field, fieldErrors, Errors);
        ValidationChanged?.Invoke(this, args);
    }

    private sealed class FieldRegistration(string name, Func<ValidationError[]> evaluate)
    {
        public string Name { get; } = name;

        public ValidationError[] Errors { get; set; } = [];

        public ValidationError[] Evaluate() => evaluate();
    }
}
