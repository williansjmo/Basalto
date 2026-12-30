using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class GroupDescriptorTests
{
    [Fact]
    public void Create_WithAllProperties_SetsProperties()
    {
        var descriptor = new GroupDescriptor
        {
            ColumnKey = "region",
            Direction = GroupDirection.Ascending,
            Aggregates = [AggregateFunction.Sum, AggregateFunction.Avg],
        };

        Assert.Equal("region", descriptor.ColumnKey);
        Assert.Equal(GroupDirection.Ascending, descriptor.Direction);
        Assert.Equal([AggregateFunction.Sum, AggregateFunction.Avg], descriptor.Aggregates);
    }

    [Theory]
    [InlineData(GroupDirection.Ascending)]
    [InlineData(GroupDirection.Descending)]
    public void AllDirections_AreDefined(GroupDirection direction)
    {
        Assert.True(Enum.IsDefined(typeof(GroupDirection), direction));
    }

    [Theory]
    [InlineData(AggregateFunction.Count)]
    [InlineData(AggregateFunction.Sum)]
    [InlineData(AggregateFunction.Avg)]
    [InlineData(AggregateFunction.Min)]
    [InlineData(AggregateFunction.Max)]
    public void AllAggregateFunctions_AreDefined(AggregateFunction function)
    {
        Assert.True(Enum.IsDefined(typeof(AggregateFunction), function));
    }

    [Fact]
    public void Record_WithSameProperties_HasEqualValues()
    {
        var aggregates = new List<AggregateFunction> { AggregateFunction.Count };
        var a = new GroupDescriptor { ColumnKey = "city", Direction = GroupDirection.Descending, Aggregates = aggregates };
        var b = new GroupDescriptor { ColumnKey = "city", Direction = GroupDirection.Descending, Aggregates = aggregates };

        Assert.Equal(a.ColumnKey, b.ColumnKey);
        Assert.Equal(a.Direction, b.Direction);
        Assert.Equal(a.Aggregates, b.Aggregates);
    }

    [Fact]
    public void GridDataGroupResult_CreatesWithGroups()
    {
        var group = new GridDataGroup<string>
        {
            ColumnKey = "region",
            KeyValue = "Norte",
            Items = ["item1", "item2"],
            Aggregates = new Dictionary<string, object?> { ["count"] = 2 },
        };

        var result = new GridDataGroupResult<string>
        {
            Groups = [group],
            TotalCount = 2,
            AppliedGroups = [new GroupDescriptor { ColumnKey = "region", Direction = GroupDirection.Ascending, Aggregates = [AggregateFunction.Count] }],
        };

        Assert.Single(result.Groups);
        Assert.Equal(2, result.TotalCount);
        Assert.Single(result.AppliedGroups);
        Assert.Equal("Norte", result.Groups[0].KeyValue);
        Assert.True(result.Groups[0].IsExpanded);
    }

    [Fact]
    public void GridDataGroup_CanCollapse()
    {
        var group = new GridDataGroup<string>
        {
            ColumnKey = "region",
            KeyValue = "Sur",
            Items = [],
            Aggregates = new Dictionary<string, object?>(),
        };

        Assert.True(group.IsExpanded);
        group.IsExpanded = false;
        Assert.False(group.IsExpanded);
    }
}
