using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class GridQueryStringTests
{
    [Fact]
    public void Create_WithoutSorting_IncludesPageAndPageSize()
    {
        var pagination = new PaginationState(pageIndex: 0, pageSize: 25);

        string query = GridQueryString.Create(pagination);

        Assert.Equal("?page=1&pageSize=25", query);
    }

    [Fact]
    public void Create_ConvertsZeroBasedPageIndexToOneBasedAndSerializesSorts()
    {
        var pagination = new PaginationState(pageIndex: 1, pageSize: 25);
        SortDescriptor[] sorts =
        [
            new("name"),
            new("date", SortDirection.Descending, NullOrder.First),
        ];

        string query = GridQueryString.Create(pagination, sorts);

        Assert.Equal(
            "?page=2&pageSize=25&sort=name&dir=asc&sort=date&dir=desc&nulls=first",
            query);
    }

    [Fact]
    public void Create_FromRequest_MatchesCreateFromPaginationAndSorts()
    {
        var request = new GridDataRequest
        {
            PageIndex = 3,
            PageSize = 50,
            SortDescriptors = [new SortDescriptor("total", SortDirection.Descending)],
        };

        string fromRequest = GridQueryString.Create(request);
        string fromParts = GridQueryString.Create(
            new PaginationState(pageIndex: 3, pageSize: 50),
            request.SortDescriptors);

        Assert.Equal("?page=4&pageSize=50&sort=total&dir=desc", fromRequest);
        Assert.Equal(fromParts, fromRequest);
    }

    [Fact]
    public void Create_EscapesSpecialCharactersInKeys_RoundTripsThroughTryParse()
    {
        const string key = "a+b c&d=e/ü";
        var pagination = new PaginationState(pageIndex: 2, pageSize: 10);
        SortDescriptor[] sorts = [new(key, SortDirection.Descending, NullOrder.First)];

        string query = GridQueryString.Create(pagination, sorts);
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(2, request.PageIndex);
        Assert.Equal(10, request.PageSize);
        SortDescriptor descriptor = Assert.Single(request.SortDescriptors);
        Assert.Equal(key, descriptor.Key);
        Assert.Equal(SortDirection.Descending, descriptor.Direction);
        Assert.Equal(NullOrder.First, descriptor.NullOrder);
    }

    [Fact]
    public void Create_NullSortList_OmitsSortParameters()
    {
        var pagination = new PaginationState(pageSize: 10);

        string query = GridQueryString.Create(pagination, sortDescriptors: null);

        Assert.Equal("?page=1&pageSize=10", query);
    }

    [Fact]
    public void Create_NullPagination_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => GridQueryString.Create((PaginationState)null!));
    }

    [Fact]
    public void Create_NullRequest_Throws()
    {
        Assert.Throws<ArgumentNullException>(() => GridQueryString.Create((GridDataRequest)null!));
    }

    [Fact]
    public void Create_InvalidRequestPaging_Throws()
    {
        var request = new GridDataRequest { PageIndex = -1, PageSize = 10 };

        Assert.Throws<ArgumentOutOfRangeException>(() => GridQueryString.Create(request));
    }

    [Fact]
    public void Create_NullSortEntry_Throws()
    {
        var pagination = new PaginationState(pageSize: 10);
        SortDescriptor[] sorts = [null!];

        Assert.Throws<ArgumentException>(() => GridQueryString.Create(pagination, sorts));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("?")]
    [InlineData("&&")]
    public void TryParse_EmptyQuery_ReturnsDefaults(string? query)
    {
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(0, request.PageIndex);
        Assert.Equal(PaginationState.DefaultPageSize, request.PageSize);
        Assert.Empty(request.SortDescriptors);
    }

    [Fact]
    public void TryParse_MatchesDocumentedExample()
    {
        bool parsed = GridQueryString.TryParse("?page=2&pageSize=25&sort=name&dir=asc", out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(1, request.PageIndex);
        Assert.Equal(25, request.PageSize);
        SortDescriptor descriptor = Assert.Single(request.SortDescriptors);
        Assert.Equal(new SortDescriptor("name", SortDirection.Ascending, NullOrder.Last), descriptor);
    }

    [Fact]
    public void TryParse_WithoutLeadingQuestionMark_AndUnknownParametersIgnored()
    {
        bool parsed = GridQueryString.TryParse(
            "utm_source=test&page=3&filter=ignored&pageSize=15&sort=created&dir=desc",
            out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(2, request.PageIndex);
        Assert.Equal(15, request.PageSize);
        Assert.Equal(
            new SortDescriptor("created", SortDirection.Descending, NullOrder.Last),
            Assert.Single(request.SortDescriptors));
    }

    [Fact]
    public void TryParse_MissingDirectionDefaultsToAscendingAndNullsLast()
    {
        bool parsed = GridQueryString.TryParse("sort=name&sort=date", out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(2, request.SortDescriptors.Count);
        Assert.All(request.SortDescriptors, descriptor =>
        {
            Assert.Equal(SortDirection.Ascending, descriptor.Direction);
            Assert.Equal(NullOrder.Last, descriptor.NullOrder);
        });
    }

    [Theory]
    [InlineData("asc", SortDirection.Ascending)]
    [InlineData("ASC", SortDirection.Ascending)]
    [InlineData("ascending", SortDirection.Ascending)]
    [InlineData("desc", SortDirection.Descending)]
    [InlineData("DESC", SortDirection.Descending)]
    [InlineData("descending", SortDirection.Descending)]
    public void TryParse_DirectionAliases_AreCaseInsensitive(string value, SortDirection expected)
    {
        bool parsed = GridQueryString.TryParse($"sort=name&dir={value}", out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(expected, Assert.Single(request.SortDescriptors).Direction);
    }

    [Theory]
    [InlineData("first", NullOrder.First)]
    [InlineData("FIRST", NullOrder.First)]
    [InlineData("last", NullOrder.Last)]
    [InlineData("Last", NullOrder.Last)]
    public void TryParse_NullOrderAliases_AreCaseInsensitive(string value, NullOrder expected)
    {
        bool parsed = GridQueryString.TryParse($"sort=name&dir=asc&nulls={value}", out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(expected, Assert.Single(request.SortDescriptors).NullOrder);
    }

    [Fact]
    public void TryParse_OptionalDirectionAndNullOrderFollowTheMostRecentSort()
    {
        bool parsed = GridQueryString.TryParse(
            "sort=name&sort=date&nulls=first&sort=amount&dir=desc",
            out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(
            [
                new SortDescriptor("name", SortDirection.Ascending, NullOrder.Last),
                new SortDescriptor("date", SortDirection.Ascending, NullOrder.First),
                new SortDescriptor("amount", SortDirection.Descending, NullOrder.Last),
            ],
            request.SortDescriptors);
    }

    [Fact]
    public void TryParse_ParameterNames_AreCaseInsensitive()
    {
        bool parsed = GridQueryString.TryParse(
            "Page=2&PageSize=10&Sort=Name&DIR=DESC&Nulls=FIRST",
            out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(1, request.PageIndex);
        Assert.Equal(10, request.PageSize);
        var descriptor = Assert.Single(request.SortDescriptors);
        Assert.Equal("Name", descriptor.Key);
        Assert.Equal(SortDirection.Descending, descriptor.Direction);
        Assert.Equal(NullOrder.First, descriptor.NullOrder);
    }

    [Fact]
    public void TryParse_PlusSignsInUnescapedValues_AreSpaces()
    {
        bool parsed = GridQueryString.TryParse("sort=full+name", out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal("full name", Assert.Single(request.SortDescriptors).Key);
    }

    [Fact]
    public void TryParse_CustomDefaultAndMaximumPageSize_AreRespected()
    {
        bool usesDefault = GridQueryString.TryParse(
            "page=1",
            out GridDataRequest? defaulted,
            defaultPageSize: 10,
            maxPageSize: 200);

        Assert.True(usesDefault);
        Assert.NotNull(defaulted);
        Assert.Equal(10, defaulted.PageSize);

        bool accepts = GridQueryString.TryParse(
            "pageSize=150",
            out GridDataRequest? accepted,
            defaultPageSize: 10,
            maxPageSize: 200);

        Assert.True(accepts);
        Assert.NotNull(accepted);
        Assert.Equal(150, accepted.PageSize);

        bool rejects = GridQueryString.TryParse(
            "pageSize=201",
            out GridDataRequest? rejected,
            defaultPageSize: 10,
            maxPageSize: 200);

        Assert.False(rejects);
        Assert.Null(rejected);
    }

    [Theory]
    [InlineData("page=0")]
    [InlineData("page=-1")]
    [InlineData("page=abc")]
    [InlineData("page=1.5")]
    [InlineData("page=2147483648")]
    [InlineData("page=")]
    [InlineData("pageSize=0")]
    [InlineData("pageSize=-5")]
    [InlineData("pageSize=101")]
    [InlineData("pageSize=abc")]
    [InlineData("sort=")]
    [InlineData("sort=+++")]
    [InlineData("sort=name&dir=sideways")]
    [InlineData("sort=name&dir=")]
    [InlineData("sort=name&nulls=middle")]
    [InlineData("dir=asc")]
    [InlineData("dir=asc&sort=name")]
    [InlineData("nulls=first")]
    [InlineData("nulls=first&sort=name")]
    [InlineData("sort=name&dir=asc&dir=desc")]
    [InlineData("sort=name&nulls=first&nulls=last")]
    public void TryParse_InvalidOrInconsistentValues_ReturnFalse(string query)
    {
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request);

        Assert.False(parsed);
        Assert.Null(request);
    }

    [Fact]
    public void TryParse_InvalidArgumentsToParser_Throw()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => GridQueryString.TryParse("", out _, defaultPageSize: 0));

        Assert.Throws<ArgumentOutOfRangeException>(
            () => GridQueryString.TryParse("", out _, defaultPageSize: 50, maxPageSize: 25));
    }

    [Fact]
    public void CreateAndTryParse_FullRoundTrip_PreservesAllDescriptors()
    {
        var pagination = new PaginationState(pageIndex: 6, pageSize: 50);
        SortDescriptor[] sorts =
        [
            new("name", SortDirection.Ascending, NullOrder.Last),
            new("amount", SortDirection.Descending, NullOrder.First),
            new("city", SortDirection.Ascending, NullOrder.First),
        ];

        string query = GridQueryString.Create(pagination, sorts);
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request, defaultPageSize: 50, maxPageSize: 50);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(pagination.PageIndex, request.PageIndex);
        Assert.Equal(pagination.PageSize, request.PageSize);
        Assert.Equal(sorts, request.SortDescriptors);
    }

    [Fact]
    public void Create_WithFilterDescriptors_SerializesFilters()
    {
        var pagination = new PaginationState(pageIndex: 0, pageSize: 25);
        FilterDescriptor[] filters =
        [
            new("name", FilterOperator.Contains, "ana"),
            new("amount", FilterOperator.GreaterThan, 100),
        ];

        string query = GridQueryString.Create(pagination, null, filters);

        Assert.Equal(
            "?page=1&pageSize=25&filter=name&fop=co&fval=ana&filter=amount&fop=gt&fval=100",
            query);
    }

    [Fact]
    public void Create_FromRequest_IncludesFilterDescriptors()
    {
        var request = new GridDataRequest
        {
            PageIndex = 1,
            PageSize = 10,
            FilterDescriptors = [new FilterDescriptor("*", FilterOperator.Contains, "test")],
        };

        string query = GridQueryString.Create(request);

        Assert.Equal(
            "?page=2&pageSize=10&filter=%2A&fop=co&fval=test",
            query);
    }

    [Fact]
    public void TryParse_WithFilters_ParsesFilterDescriptors()
    {
        FilterDescriptor[] filters =
        [
            new("name", FilterOperator.Contains, "ana"),
            new("amount", FilterOperator.GreaterThan, "100"),
        ];

        bool parsed = GridQueryString.TryParse(
            "?page=1&pageSize=25&filter=name&fop=co&fval=ana&filter=amount&fop=gt&fval=100",
            out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(
            filters.ToArray(),
            request.FilterDescriptors.ToArray());
    }

    [Fact]
    public void TryParse_GlobalFilterKey_Asterisk_IsRecognized()
    {
        bool parsed = GridQueryString.TryParse(
            "filter=*&fop=co&fval=test",
            out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        FilterDescriptor descriptor = Assert.Single(request.FilterDescriptors);
        Assert.True(descriptor.IsGlobal);
        Assert.Equal("*", descriptor.Key);
        Assert.Equal(FilterOperator.Contains, descriptor.Operator);
        Assert.Equal("test", descriptor.Value);
    }

    [Theory]
    [InlineData("filter=")]
    [InlineData("filter=name&fop=sideways")]
    [InlineData("fop=eq")]
    [InlineData("fval=test")]
    public void TryParse_InvalidFilterValues_ReturnFalse(string query)
    {
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request);

        Assert.False(parsed);
        Assert.Null(request);
    }

    [Fact]
    public void CreateAndTryParse_FilterRoundTrip_PreservesAllDescriptors()
    {
        var pagination = new PaginationState(pageIndex: 2, pageSize: 10);
        FilterDescriptor[] filters =
        [
            new("customer", FilterOperator.StartsWith, "A"),
            new("amount", FilterOperator.Equals, "400"),
        ];

        string query = GridQueryString.Create(pagination, null, filters);
        bool parsed = GridQueryString.TryParse(query, out GridDataRequest? request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(pagination.PageIndex, request.PageIndex);
        Assert.Equal(pagination.PageSize, request.PageSize);
        Assert.Equal(filters.ToArray(), request.FilterDescriptors.ToArray());
    }
}
