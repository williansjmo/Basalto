using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class FilterDescriptorTests
{
    [Fact]
    public void Create_WithValidKeyAndOperator_SetsProperties()
    {
        var descriptor = new FilterDescriptor("name", FilterOperator.Equals, "Juan");

        Assert.Equal("name", descriptor.Key);
        Assert.Equal(FilterOperator.Equals, descriptor.Operator);
        Assert.Equal("Juan", descriptor.Value);
        Assert.False(descriptor.IsGlobal);
    }

    [Fact]
    public void Create_WithStarKey_IsGlobalFilter()
    {
        var descriptor = new FilterDescriptor("*", FilterOperator.Contains, "mar");

        Assert.True(descriptor.IsGlobal);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithInvalidKey_ThrowsArgumentException(string? key)
    {
        Assert.Throws<ArgumentException>(() => new FilterDescriptor(key!, FilterOperator.Equals, "valor"));
    }

    [Fact]
    public void Record_IsValueEqualityBased()
    {
        var a = new FilterDescriptor("age", FilterOperator.GreaterThan, 30);
        var b = new FilterDescriptor("age", FilterOperator.GreaterThan, 30);

        Assert.Equal(a, b);
    }

    [Fact]
    public void Record_WithNullValue_IsAllowed()
    {
        var descriptor = new FilterDescriptor("deletedAt", FilterOperator.Equals, null);

        Assert.Null(descriptor.Value);
        Assert.Equal(FilterOperator.Equals, descriptor.Operator);
    }

    [Theory]
    [InlineData(FilterOperator.Equals)]
    [InlineData(FilterOperator.NotEquals)]
    [InlineData(FilterOperator.GreaterThan)]
    [InlineData(FilterOperator.LessThan)]
    [InlineData(FilterOperator.Contains)]
    [InlineData(FilterOperator.StartsWith)]
    public void AllOperators_AreDefined(FilterOperator op)
    {
        Assert.True(Enum.IsDefined(typeof(FilterOperator), op));
    }
}
