using Basalto.Core.Validation;

namespace Basalto.Core.Tests.Validation;

public sealed class ValidationRuleTests
{
    [Fact]
    public void ValidationRule_EvaluatesPredicateAndExposesMetadata()
    {
        var rule = new ValidationRule<int>(value => value > 0, "Must be positive.", "positive");

        Assert.True(rule.IsValid(1));
        Assert.True(rule.IsValid(100));
        Assert.False(rule.IsValid(0));
        Assert.False(rule.IsValid(-5));
        Assert.Equal("Must be positive.", rule.Message);
        Assert.Equal("positive", rule.Code);
    }

    [Fact]
    public void ValidationRule_AllowsNullCode()
    {
        var rule = new ValidationRule<string>(value => value.Length > 0, "Required.");

        Assert.Null(rule.Code);
    }

    [Fact]
    public void ValidationRule_NullPredicate_Throws()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new ValidationRule<string>(null!, "Message."));

        Assert.Equal("predicate", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidationRule_InvalidMessage_Throws(string message)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new ValidationRule<string>(_ => true, message));

        Assert.Equal("message", exception.ParamName);
    }

    [Fact]
    public void ValidationRule_NullMessage_ThrowsArgumentNullException()
    {
        var exception = Assert.Throws<ArgumentNullException>(
            () => new ValidationRule<string>(_ => true, null!));

        Assert.Equal("message", exception.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidationRule_WhitespaceCode_Throws(string code)
    {
        var exception = Assert.Throws<ArgumentException>(
            () => new ValidationRule<string>(_ => true, "Message.", code));

        Assert.Equal("code", exception.ParamName);
    }

    [Fact]
    public void ValidationError_ExposesMetadataAndValueEquality()
    {
        var first = new ValidationError("email", "Invalid email.", "email");
        var second = new ValidationError("email", "Invalid email.", "email");
        var different = new ValidationError("email", "Invalid email.", "pattern");

        Assert.Equal("email", first.Field);
        Assert.Equal("Invalid email.", first.Message);
        Assert.Equal("email", first.Code);
        Assert.Equal(first, second);
        Assert.Equal(first.GetHashCode(), second.GetHashCode());
        Assert.NotEqual(first, different);
        Assert.Null(new ValidationError("name", "Required.").Code);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidationError_InvalidField_Throws(string? field)
    {
        Assert.Throws<ArgumentException>(() => new ValidationError(field!, "Message."));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidationError_InvalidMessage_Throws(string? message)
    {
        Assert.Throws<ArgumentException>(() => new ValidationError("field", message!));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void ValidationError_WhitespaceCode_Throws(string code)
    {
        Assert.Throws<ArgumentException>(() => new ValidationError("field", "Message.", code));
    }

    [Fact]
    public void Required_RejectsNullOrWhitespace()
    {
        ValidationRule<string> rule = ValidationRules.Required();

        Assert.False(rule.IsValid(null!));
        Assert.False(rule.IsValid(string.Empty));
        Assert.False(rule.IsValid("   "));
        Assert.False(rule.IsValid("\t\n"));
        Assert.True(rule.IsValid("a"));
        Assert.True(rule.IsValid(" value "));
        Assert.Equal("required", rule.Code);
        Assert.False(string.IsNullOrWhiteSpace(rule.Message));
    }

    [Fact]
    public void Required_AllowsCustomMessageAndOmittedCode()
    {
        ValidationRule<string> rule = ValidationRules.Required("Requerido.", code: null);

        Assert.Equal("Requerido.", rule.Message);
        Assert.Null(rule.Code);
    }

    [Fact]
    public void MinLength_ChecksLengthAndTreatsNullAsEmpty()
    {
        ValidationRule<string> rule = ValidationRules.MinLength(3);

        Assert.False(rule.IsValid(null!));
        Assert.False(rule.IsValid(string.Empty));
        Assert.False(rule.IsValid("ab"));
        Assert.True(rule.IsValid("abc"));
        Assert.True(rule.IsValid("abcd"));
        Assert.Equal("minLength", rule.Code);
        Assert.Contains("3", rule.Message);

        ValidationRule<string> zero = ValidationRules.MinLength(0);
        Assert.True(zero.IsValid(null!));
        Assert.True(zero.IsValid(string.Empty));
    }

    [Fact]
    public void MinLength_NegativeLength_Throws()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => ValidationRules.MinLength(-1));

        Assert.Equal("minLength", exception.ParamName);
    }

    [Fact]
    public void MaxLength_ChecksLengthAndAllowsNull()
    {
        ValidationRule<string> rule = ValidationRules.MaxLength(3);

        Assert.True(rule.IsValid(null!));
        Assert.True(rule.IsValid(string.Empty));
        Assert.True(rule.IsValid("abc"));
        Assert.False(rule.IsValid("abcd"));
        Assert.Equal("maxLength", rule.Code);
        Assert.Contains("3", rule.Message);

        ValidationRule<string> zero = ValidationRules.MaxLength(0);
        Assert.True(zero.IsValid(null!));
        Assert.True(zero.IsValid(string.Empty));
        Assert.False(zero.IsValid("a"));
    }

    [Fact]
    public void MaxLength_NegativeLength_Throws()
    {
        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => ValidationRules.MaxLength(-1));

        Assert.Equal("maxLength", exception.ParamName);
    }

    [Fact]
    public void Length_ChecksInclusiveRange()
    {
        ValidationRule<string> rule = ValidationRules.Length(2, 4);

        Assert.False(rule.IsValid(null!));
        Assert.False(rule.IsValid("a"));
        Assert.True(rule.IsValid("ab"));
        Assert.True(rule.IsValid("abc"));
        Assert.True(rule.IsValid("abcd"));
        Assert.False(rule.IsValid("abcde"));
        Assert.Equal("length", rule.Code);
        Assert.Contains("2", rule.Message);
        Assert.Contains("4", rule.Message);
    }

    [Fact]
    public void Length_InvalidArguments_Throw()
    {
        Assert.Equal(
            "minLength",
            Assert.Throws<ArgumentOutOfRangeException>(() => ValidationRules.Length(-1, 5)).ParamName);
        Assert.Equal(
            "maxLength",
            Assert.Throws<ArgumentOutOfRangeException>(() => ValidationRules.Length(5, 4)).ParamName);
    }

    [Fact]
    public void Pattern_MatchesRegularExpressionAgainstNonNullValues()
    {
        ValidationRule<string> rule = ValidationRules.Pattern("^[A-Z]{2}[0-9]{2}$");

        Assert.True(rule.IsValid("AB12"));
        Assert.False(rule.IsValid("ab12"));
        Assert.False(rule.IsValid("AB1"));
        Assert.False(rule.IsValid("AB123"));
        Assert.False(rule.IsValid(null!));
        Assert.Equal("pattern", rule.Code);
        Assert.False(string.IsNullOrWhiteSpace(rule.Message));
    }

    [Fact]
    public void Pattern_NullOrInvalidPattern_Throws()
    {
        Assert.Equal(
            "pattern",
            Assert.Throws<ArgumentNullException>(() => ValidationRules.Pattern(null!)).ParamName);
        Assert.ThrowsAny<ArgumentException>(() => ValidationRules.Pattern("["));
    }

    [Theory]
    [InlineData("user@example.com", true)]
    [InlineData("a.b+c@sub.domain.org", true)]
    [InlineData(null, false)]
    [InlineData("", false)]
    [InlineData("user", false)]
    [InlineData("user@", false)]
    [InlineData("@example.com", false)]
    [InlineData("user@example", false)]
    [InlineData("user name@example.com", false)]
    [InlineData("user@example .com", false)]
    public void Email_ValidatesBasicShape(string? value, bool expected)
    {
        ValidationRule<string> rule = ValidationRules.Email();

        Assert.Equal(expected, rule.IsValid(value!));
        Assert.Equal("email", rule.Code);
        Assert.False(string.IsNullOrWhiteSpace(rule.Message));
    }

    [Fact]
    public void Factories_RespectCustomMessageAndCode()
    {
        ValidationRule<string> min = ValidationRules.MinLength(2, "Too short.", "short");
        ValidationRule<string> max = ValidationRules.MaxLength(2, "Too long.", code: null);
        ValidationRule<string> length = ValidationRules.Length(1, 2, "Wrong length.", "len");
        ValidationRule<string> pattern = ValidationRules.Pattern("^a$", "Only a.", "onlyA");
        ValidationRule<string> email = ValidationRules.Email("Bad address.", code: null);

        Assert.Equal("Too short.", min.Message);
        Assert.Equal("short", min.Code);
        Assert.Equal("Too long.", max.Message);
        Assert.Null(max.Code);
        Assert.Equal("Wrong length.", length.Message);
        Assert.Equal("len", length.Code);
        Assert.Equal("Only a.", pattern.Message);
        Assert.Equal("onlyA", pattern.Code);
        Assert.Equal("Bad address.", email.Message);
        Assert.Null(email.Code);
    }
}
