using Basalto.Core.Data;

namespace Basalto.Core.Tests.Data;

public sealed class GridQueryStringFilterTests
{
    [Fact]
    public void Create_WithFilterDescriptors_SerializesFilters()
    {
        var pagination = new PaginationState(pageIndex: 0, pageSize: 25);
        IReadOnlyList<FilterDescriptor> filters =
        [
            new FilterDescriptor("region", FilterOperator.Equals, "Norte"),
            new FilterDescriptor("*", FilterOperator.Contains, "mar"),
        ];

        string query = GridQueryString.Create(pagination, null, filters);

        Assert.Contains("page=1", query);
        Assert.Contains("pageSize=25", query);
        Assert.Contains("filter=region", query);
        Assert.Contains("fop=eq", query);
        Assert.Contains("fval=Norte", query);
    }

    [Fact]
    public void TryParse_WithFilters_ParsesFilterDescriptors()
    {
        string query = "?page=1&pageSize=25&filter=region&fop=eq&fval=Norte&filter=*&fop=co&fval=mar";

        bool parsed = GridQueryString.TryParse(query, out var request);

        Assert.True(parsed);
        Assert.NotNull(request);
        Assert.Equal(2, request.FilterDescriptors.Count);
        Assert.Equal("region", request.FilterDescriptors[0].Key);
        Assert.Equal(FilterOperator.Equals, request.FilterDescriptors[0].Operator);
        Assert.Equal("Norte", request.FilterDescriptors[0].Value);
        Assert.True(request.FilterDescriptors[1].IsGlobal);
        Assert.Equal(FilterOperator.Contains, request.FilterDescriptors[1].Operator);
        Assert.Equal("mar", request.FilterDescriptors[1].Value);
    }

    [Fact]
    public void TryParse_WithInvalidFilterOperator_ReturnsFalse()
    {
        string query = "?page=1&pageSize=25&filter=region&fop=invalid&fval=Norte";

        bool parsed = GridQueryString.TryParse(query, out var request);

        Assert.False(parsed);
        Assert.Null(request);
    }

    [Fact]
    public void Create_FromRequest_IncludesFilterDescriptors()
    {
        var request = new GridDataRequest
        {
            PageIndex = 2,
            PageSize = 10,
            FilterDescriptors =
            [
                new FilterDescriptor("name", FilterOperator.StartsWith, "Sof"),
            ],
        };

        string query = GridQueryString.Create(request);

        Assert.Contains("page=3", query);
        Assert.Contains("filter=name", query);
        Assert.Contains("fop=sw", query);
        Assert.Contains("fval=Sof", query);
    }
}
