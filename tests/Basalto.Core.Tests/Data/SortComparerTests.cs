using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class SortComparerTests
{
    private sealed record Row(int Id, string? Name, int? Amount, DateOnly? Date);

    private static readonly Row[] SampleRows =
    [
        new(1, "Beta", 3, new DateOnly(2026, 1, 3)),
        new(2, "Alpha", null, null),
        new(3, "alpha", 1, new DateOnly(2026, 1, 1)),
        new(4, "Gamma", 2, new DateOnly(2026, 1, 2)),
        new(5, "Alpha", null, new DateOnly(2026, 1, 2)),
    ];

    private static SortComparer<Row> CreateComparer() => new SortComparer<Row>()
        .AddKey("id", row => row.Id)
        .AddKey("name", row => row.Name, StringComparer.Ordinal)
        .AddKey("amount", row => row.Amount)
        .AddKey("date", row => row.Date);

    [Fact]
    public void Sort_SingleAscendingString_UsesSelectedComparer()
    {
        SortComparer<Row> comparer = CreateComparer();
        Row[] rows = [new(1, "b", 0, null), new(2, "A", 0, null), new(3, "a", 0, null), new(4, "B", 0, null)];

        var sorted = comparer.Sort(rows, [new SortDescriptor("name")]);

        Assert.Equal(new[] { "A", "B", "a", "b" }, sorted.Select(row => row.Name));
    }

    [Fact]
    public void Sort_EqualKeys_AreStable()
    {
        SortComparer<Row> comparer = CreateComparer();
        Row[] rows =
        [
            new(1, "Same", 2, null),
            new(2, "Same", 1, null),
            new(3, "Other", 0, null),
            new(4, "Same", 3, null),
            new(5, "Same", 0, null),
        ];

        var sorted = comparer.Sort(rows, [new SortDescriptor("name", SortDirection.Ascending)]);

        int[] sameIds = sorted.Where(row => row.Name == "Same").Select(row => row.Id).ToArray();
        Assert.Equal(new[] { 1, 2, 4, 5 }, sameIds);
        Assert.Equal(3, sorted[0].Id);
    }

    [Theory]
    [InlineData(SortDirection.Ascending, NullOrder.Last, new[] { 1, 2, 3, -1, -1 })]
    [InlineData(SortDirection.Ascending, NullOrder.First, new[] { -1, -1, 1, 2, 3 })]
    [InlineData(SortDirection.Descending, NullOrder.Last, new[] { 3, 2, 1, -1, -1 })]
    [InlineData(SortDirection.Descending, NullOrder.First, new[] { -1, -1, 3, 2, 1 })]
    public void Sort_NullOrder_IsIndependentOfDirection(
        SortDirection direction,
        NullOrder nullOrder,
        int[] expectedAmounts)
    {
        SortComparer<Row> comparer = CreateComparer();
        Row[] rows =
        [
            new(1, null, 3, null),
            new(2, null, null, null),
            new(3, null, 1, null),
            new(4, null, null, null),
            new(5, null, 2, null),
        ];

        var sorted = comparer.Sort(rows, [new SortDescriptor("amount", direction, nullOrder)]);

        int[] actual = sorted.Select(row => row.Amount ?? -1).ToArray();
        Assert.Equal(expectedAmounts, actual);
    }

    [Fact]
    public void Sort_NullElements_OnNullableValueType_ArePlacedCorrectly()
    {
        SortComparer<Row> comparer = CreateComparer();
        Row[] rows = SampleRows;

        var sortedFirst = comparer.Sort(
            rows,
            [new SortDescriptor("date", SortDirection.Descending, NullOrder.First)]);

        Assert.Null(sortedFirst[0].Date);
        Assert.Equal(new DateOnly(2026, 1, 3), sortedFirst[1].Date);
        Assert.Equal(new DateOnly(2026, 1, 2), sortedFirst[2].Date);
        Assert.Equal(new DateOnly(2026, 1, 2), sortedFirst[3].Date);
        Assert.Equal(new DateOnly(2026, 1, 1), sortedFirst[4].Date);
    }

    [Fact]
    public void Sort_MultipleDescriptors_AppliesPrimaryThenSecondary()
    {
        SortComparer<Row> comparer = CreateComparer();
        Row[] rows =
        [
            new(1, "Same", 1, null),
            new(2, "Same", 3, null),
            new(3, "Other", 2, null),
            new(4, "Same", 3, null),
        ];

        var sorted = comparer.Sort(
            rows,
            [
                new SortDescriptor("name", SortDirection.Ascending, NullOrder.Last),
                new SortDescriptor("amount", SortDirection.Descending, NullOrder.Last),
            ]);

        Assert.Equal(new[] { 3, 2, 4, 1 }, sorted.Select(row => row.Id));
    }

    [Fact]
    public void Sort_WithNoDescriptors_ReturnsSnapshotInSourceOrder()
    {
        SortComparer<Row> comparer = CreateComparer();
        var source = new List<Row> { SampleRows[2], SampleRows[0], SampleRows[1] };

        var sorted = comparer.Sort(source, []);

        Assert.Equal(new[] { 3, 1, 2 }, sorted.Select(row => row.Id));
        source.Clear();
        Assert.Equal(3, sorted.Count);
    }

    [Fact]
    public void Sort_DoesNotMutateSource()
    {
        SortComparer<Row> comparer = CreateComparer();
        var source = new List<Row>(SampleRows);

        _ = comparer.Sort(source, [new SortDescriptor("name")]);

        Assert.Equal(SampleRows, source);
    }

    [Fact]
    public void For_UnknownKey_ThrowsInvalidOperationException()
    {
        SortComparer<Row> comparer = CreateComparer();

        var exception = Assert.Throws<InvalidOperationException>(
            () => comparer.For([new SortDescriptor("missing")]));

        Assert.Contains("missing", exception.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void Sort_UnknownKey_ThrowsInvalidOperationException()
    {
        SortComparer<Row> comparer = CreateComparer();

        Assert.Throws<InvalidOperationException>(
            () => comparer.Sort(SampleRows, [new SortDescriptor("missing")]));
    }

    [Fact]
    public void For_SnapshotsDescriptorsAndRegisteredKeys()
    {
        SortComparer<Row> comparer = CreateComparer();
        var descriptors = new List<SortDescriptor> { new("name") };
        IComparer<Row> bound = comparer.For(descriptors);

        descriptors[0] = new SortDescriptor("amount", SortDirection.Descending);
        comparer.AddKey("name", row => row.Id);

        Row[] rows = [new(10, "B", 2, null), new(20, "A", 1, null)];
        Array.Sort(rows, bound);

        Assert.Equal(new[] { 20, 10 }, rows.Select(row => row.Id));
    }

    [Fact]
    public void AddKey_InvalidArguments_Throw()
    {
        var comparer = new SortComparer<Row>();

        Assert.Throws<ArgumentException>(() => comparer.AddKey("", row => row.Id));
        Assert.Throws<ArgumentException>(() => comparer.AddKey("  ", row => row.Id));
        Assert.Throws<ArgumentNullException>(() => comparer.AddKey<int>("id", null!));
    }

    [Fact]
    public void AddKey_ReturnsSameInstanceForFluentRegistration()
    {
        var comparer = new SortComparer<Row>();

        Assert.Same(comparer, comparer.AddKey("id", row => row.Id));
    }

    [Fact]
    public void For_NullDescriptors_ThrowsArgumentNullException()
    {
        SortComparer<Row> comparer = CreateComparer();

        Assert.Throws<ArgumentNullException>(() => comparer.For(null!));
    }

    [Fact]
    public void For_NullDescriptorEntry_ThrowsArgumentException()
    {
        SortComparer<Row> comparer = CreateComparer();

        Assert.Throws<ArgumentException>(() => comparer.For([null!]));
        Assert.Throws<ArgumentException>(() => comparer.Sort(SampleRows, [new SortDescriptor("name"), null!]));
    }

    [Fact]
    public void Sort_NullArguments_ThrowArgumentNullException()
    {
        SortComparer<Row> comparer = CreateComparer();

        Assert.Throws<ArgumentNullException>(() => comparer.Sort(null!, []));
        Assert.Throws<ArgumentNullException>(() => comparer.Sort(SampleRows, null!));
    }

    [Fact]
    public void BoundComparer_HandlesNullRows()
    {
        SortComparer<Row> comparer = CreateComparer();
        IComparer<Row> bound = comparer.For([new SortDescriptor("id")]);
        var first = new Row(1, null, null, null);
        var second = new Row(2, null, null, null);

        Assert.True(bound.Compare(null, first) < 0);
        Assert.True(bound.Compare(first, null) > 0);
        Assert.Equal(0, bound.Compare(null, null));
        Assert.True(bound.Compare(first, second) < 0);
    }
}
