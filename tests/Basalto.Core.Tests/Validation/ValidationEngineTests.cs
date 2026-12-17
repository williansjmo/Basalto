using Basalto.Core.Validation;

namespace Basalto.Core.Tests.Validation;

public sealed class ValidationEngineTests
{
    [Fact]
    public void NewEngine_HasNoFieldsErrorsAndIsValid()
    {
        var engine = new ValidationEngine();

        Assert.Empty(engine.Fields);
        Assert.Empty(engine.Errors);
        Assert.False(engine.HasErrors);
        Assert.True(engine.IsValid);
    }

    [Fact]
    public void RegisterField_InvalidArguments_Throw()
    {
        var engine = new ValidationEngine();
        ValidationRule<string> rule = ValidationRules.Required();

        Assert.Throws<ArgumentNullException>(() => engine.RegisterField(null!, () => "", rule));
        Assert.Throws<ArgumentException>(() => engine.RegisterField("", () => "", rule));
        Assert.Throws<ArgumentException>(() => engine.RegisterField("   ", () => "", rule));
        Assert.Throws<ArgumentNullException>(() => engine.RegisterField<string>("name", null!, rule));
        Assert.Throws<ArgumentNullException>(
            () => engine.RegisterField<string>("name", () => "", (ValidationRule<string>[])null!));
        Assert.Throws<ArgumentException>(
            () => engine.RegisterField<string>("name", () => "", Array.Empty<ValidationRule<string>>()));
        Assert.Throws<ArgumentException>(
            () => engine.RegisterField("name", () => "", new ValidationRule<string>[] { null! }));

        Assert.Empty(engine.Fields);
    }

    [Fact]
    public void RegisterField_AddsFieldWithoutErrorsUntilValidated()
    {
        string? value = null;
        var engine = new ValidationEngine();

        engine.RegisterField("email", () => value!, ValidationRules.Required(), ValidationRules.Email());

        Assert.Equal(new[] { "email" }, engine.Fields);
        Assert.Empty(engine.GetErrors("email"));
        Assert.Empty(engine.Errors);
        Assert.True(engine.IsValid);
    }

    [Fact]
    public void ValidateField_EvaluatesAllRulesAndReportsErrorsInRuleOrder()
    {
        string? value = null;
        var engine = new ValidationEngine();
        engine.RegisterField(
            "email",
            () => value!,
            ValidationRules.Required("Email is required.", "required"),
            ValidationRules.Email("Invalid email.", "email"),
            ValidationRules.MinLength(20, "Too short.", "short"));

        bool valid = engine.ValidateField("email");

        Assert.False(valid);
        Assert.True(engine.HasErrors);
        Assert.False(engine.IsValid);
        IReadOnlyList<ValidationError> errors = engine.GetErrors("email");
        Assert.Equal(
            new[]
            {
                new ValidationError("email", "Email is required.", "required"),
                new ValidationError("email", "Invalid email.", "email"),
                new ValidationError("email", "Too short.", "short"),
            },
            errors);
        Assert.Equal(errors, engine.Errors);

        value = "bad";
        Assert.False(engine.ValidateField("email"));
        Assert.Equal(
            new[]
            {
                new ValidationError("email", "Invalid email.", "email"),
                new ValidationError("email", "Too short.", "short"),
            },
            engine.GetErrors("email"));

        value = "person.longname@example.com";
        Assert.True(engine.ValidateField("email"));
        Assert.Empty(engine.GetErrors("email"));
        Assert.Empty(engine.Errors);
        Assert.True(engine.IsValid);
        Assert.False(engine.HasErrors);
    }

    [Fact]
    public void ValidateField_RuleWithoutCode_ReportsNullCode()
    {
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => "", ValidationRules.Required(code: null));

        Assert.False(engine.ValidateField("name"));

        ValidationError error = Assert.Single(engine.GetErrors("name"));
        Assert.Null(error.Code);
    }

    [Fact]
    public void ValidateField_UnchangedErrors_DoesNotRaiseEvent()
    {
        string value = "a";
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, ValidationRules.MinLength(5, "Too short."));
        int events = 0;
        engine.ValidationChanged += (_, _) => events++;

        Assert.False(engine.ValidateField("name"));
        Assert.Equal(1, events);

        value = "ab";
        Assert.False(engine.ValidateField("name"));
        Assert.Equal(1, events);

        value = "abcde";
        Assert.True(engine.ValidateField("name"));
        Assert.Equal(2, events);
    }

    [Fact]
    public void ValidateField_UnknownField_ThrowsKeyNotFoundException()
    {
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => "ok", ValidationRules.Required());

        Assert.Throws<KeyNotFoundException>(() => engine.ValidateField("missing"));
        Assert.Throws<KeyNotFoundException>(() => engine.GetErrors("missing"));
        Assert.Throws<KeyNotFoundException>(() => engine.ResetField("missing"));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void FieldKeyOperations_EmptyKey_ThrowArgumentException(string field)
    {
        var engine = new ValidationEngine();

        Assert.Throws<ArgumentException>(() => engine.ValidateField(field));
        Assert.Throws<ArgumentException>(() => engine.GetErrors(field));
        Assert.Throws<ArgumentException>(() => engine.ResetField(field));
        Assert.Throws<ArgumentException>(() => engine.UnregisterField(field));
        Assert.Throws<ArgumentException>(
            () => engine.RegisterField(field, () => "value", ValidationRules.Required()));
    }

    [Fact]
    public void FieldKeyOperations_NullKey_ThrowArgumentNullException()
    {
        var engine = new ValidationEngine();

        Assert.Throws<ArgumentNullException>(() => engine.ValidateField(null!));
        Assert.Throws<ArgumentNullException>(() => engine.GetErrors(null!));
        Assert.Throws<ArgumentNullException>(() => engine.ResetField(null!));
        Assert.Throws<ArgumentNullException>(() => engine.UnregisterField(null!));
        Assert.Throws<ArgumentNullException>(
            () => engine.RegisterField(null!, () => "value", ValidationRules.Required()));
    }

    [Fact]
    public void GetErrors_ReturnsReadOnlySnapshotUnaffectedByLaterValidation()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, ValidationRules.Required("Required."));
        engine.ValidateField("name");

        IReadOnlyList<ValidationError> snapshot = engine.GetErrors("name");
        value = "valid";
        engine.ValidateField("name");

        Assert.Single(snapshot);
        Assert.Empty(engine.GetErrors("name"));
        Assert.True(((ICollection<ValidationError>)snapshot).IsReadOnly);
        Assert.Throws<NotSupportedException>(() => ((ICollection<ValidationError>)snapshot).Add(new ValidationError("x", "y")));
    }

    [Fact]
    public void ValidateAll_AggregatesErrorsInRegistrationOrder()
    {
        string first = "";
        string second = "";
        string third = "ok";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => first, ValidationRules.Required("First required."));
        engine.RegisterField("second", () => second, ValidationRules.Required("Second required."));
        engine.RegisterField("third", () => third, ValidationRules.Required("Third required."));

        Assert.Equal(new[] { "first", "second", "third" }, engine.Fields);

        bool valid = engine.ValidateAll();

        Assert.False(valid);
        Assert.Equal(
            new[]
            {
                new ValidationError("first", "First required.", "required"),
                new ValidationError("second", "Second required.", "required"),
            },
            engine.Errors);
        Assert.Empty(engine.GetErrors("third"));

        first = "one";
        second = "two";
        Assert.True(engine.ValidateAll());
        Assert.Empty(engine.Errors);
        Assert.True(engine.IsValid);
    }

    [Fact]
    public void ValidateAll_RaisesEventsOnlyForFieldsWhoseErrorsChanged()
    {
        string first = "";
        string second = "";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => first, ValidationRules.Required("First required."));
        engine.RegisterField("second", () => second, ValidationRules.Required("Second required."));
        engine.RegisterField("third", () => "ok", ValidationRules.Required("Third required."));
        var events = new List<(string Field, int FieldErrors, int AllErrors)>();
        engine.ValidationChanged += (_, args) =>
            events.Add((args.Field, args.FieldErrors.Count, args.Errors.Count));

        engine.ValidateAll();

        Assert.Equal(new[] { ("first", 1, 1), ("second", 1, 2) }, events);

        events.Clear();
        engine.ValidateAll();
        Assert.Empty(events);

        second = "fixed";
        events.Clear();
        engine.ValidateAll();
        Assert.Equal(new[] { ("second", 0, 1) }, events);
    }

    [Fact]
    public void ValidationChanged_ArgsReflectUpdatedEngineState()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, ValidationRules.Required("Required."));
        engine.ValidateField("name");
        value = "ok";
        ValidationChangedEventArgs? captured = null;
        engine.ValidationChanged += (sender, args) =>
        {
            Assert.Same(engine, sender);
            captured = args;
            Assert.Equal(args.FieldErrors, engine.GetErrors(args.Field));
            Assert.Equal(args.Errors, engine.Errors);
            Assert.Equal(engine.HasErrors, args.HasErrors);
            Assert.Equal(engine.IsValid, args.IsValid);
        };

        engine.ValidateField("name");

        Assert.NotNull(captured);
        Assert.Equal("name", captured.Field);
        Assert.Empty(captured.FieldErrors);
        Assert.Empty(captured.Errors);
        Assert.False(captured.HasErrors);
        Assert.True(captured.IsValid);
    }

    [Fact]
    public void ValidationChanged_WhenErrorsAppear_ReportsHasErrorsAndAggregatedErrors()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, ValidationRules.Required("Required."));
        ValidationChangedEventArgs? captured = null;
        engine.ValidationChanged += (_, args) => captured = args;

        engine.ValidateField("name");

        Assert.NotNull(captured);
        Assert.Equal("name", captured.Field);
        ValidationError error = Assert.Single(captured.FieldErrors);
        Assert.Equal("Required.", error.Message);
        Assert.Equal(captured.FieldErrors, captured.Errors);
        Assert.True(captured.HasErrors);
        Assert.False(captured.IsValid);
    }

    [Fact]
    public void RegisterField_ReplacingExistingField_KeepsOrderClearsErrorsAndRaisesEvent()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => value, ValidationRules.Required("Required."));
        engine.RegisterField("second", () => "ok", ValidationRules.Required("Second required."));
        engine.ValidateField("first");
        var events = new List<(string Field, int FieldErrors, int AllErrors)>();
        engine.ValidationChanged += (_, args) =>
            events.Add((args.Field, args.FieldErrors.Count, args.Errors.Count));

        engine.RegisterField("first", () => value, ValidationRules.MinLength(2, "Too short."));

        Assert.Equal(new[] { "first", "second" }, engine.Fields);
        Assert.Empty(engine.GetErrors("first"));
        Assert.Equal(new[] { ("first", 0, 0) }, events);

        Assert.False(engine.ValidateField("first"));
        ValidationError error = Assert.Single(engine.GetErrors("first"));
        Assert.Equal("Too short.", error.Message);

        events.Clear();
        engine.RegisterField("first", () => value, ValidationRules.MinLength(5, "Too short."));
        Assert.Equal(new[] { ("first", 0, 0) }, events);

        events.Clear();
        engine.RegisterField("first", () => value, ValidationRules.MinLength(5, "Too short."));
        Assert.Empty(events);
    }

    [Fact]
    public void RegisterField_ReplacingFieldWithoutErrors_DoesNotRaiseEvent()
    {
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => "ok", ValidationRules.Required());
        int events = 0;
        engine.ValidationChanged += (_, _) => events++;

        engine.RegisterField("name", () => "value", ValidationRules.Required());

        Assert.Equal(0, events);
        Assert.Equal(new[] { "name" }, engine.Fields);
    }

    [Fact]
    public void RegisterField_CopiesRulesArray()
    {
        string value = "";
        var rules = new[] { ValidationRules.Required("Required.") };
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, rules);

        rules[0] = ValidationRules.MaxLength(0, "Too long.");

        Assert.False(engine.ValidateField("name"));
        ValidationError error = Assert.Single(engine.GetErrors("name"));
        Assert.Equal("Required.", error.Message);
    }

    [Fact]
    public void ValidateField_UsesLatestProviderValue()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("name", () => value, ValidationRules.Required("Required."));

        Assert.False(engine.ValidateField("name"));
        value = "filled";
        Assert.True(engine.ValidateField("name"));
        value = "   ";
        Assert.False(engine.ValidateField("name"));
    }

    [Fact]
    public void UnregisterField_RemovesErrorsAndRaisesEventOnlyWhenNeeded()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => value, ValidationRules.Required("First required."));
        engine.RegisterField("second", () => value, ValidationRules.Required("Second required."));
        engine.RegisterField("third", () => "ok", ValidationRules.Required("Third required."));
        engine.ValidateAll();
        var events = new List<(string Field, int FieldErrors, int AllErrors)>();
        engine.ValidationChanged += (_, args) =>
            events.Add((args.Field, args.FieldErrors.Count, args.Errors.Count));

        bool removed = engine.UnregisterField("first");

        Assert.True(removed);
        Assert.Equal(new[] { "second", "third" }, engine.Fields);
        Assert.Equal(new[] { ("first", 0, 1) }, events);
        Assert.Throws<KeyNotFoundException>(() => engine.GetErrors("first"));

        events.Clear();
        Assert.False(engine.UnregisterField("first"));
        Assert.True(engine.UnregisterField("third"));
        Assert.Empty(events);
        Assert.False(engine.UnregisterField("missing"));

        Assert.Equal(new[] { "second" }, engine.Fields);
        Assert.Single(engine.Errors);
    }

    [Fact]
    public void ResetField_ClearsOnlyThatFieldAndRaisesEventWhenItHadErrors()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => value, ValidationRules.Required("First required."));
        engine.RegisterField("second", () => value, ValidationRules.Required("Second required."));
        engine.ValidateAll();
        var events = new List<(string Field, int FieldErrors, int AllErrors)>();
        engine.ValidationChanged += (_, args) =>
            events.Add((args.Field, args.FieldErrors.Count, args.Errors.Count));

        engine.ResetField("first");

        Assert.Empty(engine.GetErrors("first"));
        Assert.Single(engine.GetErrors("second"));
        Assert.Equal(new[] { ("first", 0, 1) }, events);

        events.Clear();
        engine.ResetField("first");
        Assert.Empty(events);
    }

    [Fact]
    public void Reset_ClearsEveryFieldAndRaisesEventsForFieldsWithErrors()
    {
        string value = "";
        var engine = new ValidationEngine();
        engine.RegisterField("first", () => value, ValidationRules.Required("First required."));
        engine.RegisterField("second", () => "ok", ValidationRules.Required("Second required."));
        engine.RegisterField("third", () => value, ValidationRules.Required("Third required."));
        engine.ValidateAll();
        var events = new List<(string Field, int FieldErrors, int AllErrors)>();
        engine.ValidationChanged += (_, args) =>
            events.Add((args.Field, args.FieldErrors.Count, args.Errors.Count));

        engine.Reset();

        Assert.Equal(new[] { ("first", 0, 1), ("third", 0, 0) }, events);
        Assert.Empty(engine.Errors);
        Assert.True(engine.IsValid);

        events.Clear();
        engine.Reset();
        Assert.Empty(events);
    }
}
