using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Text;

namespace Basalto.Core.Data;

/// <summary>
/// Builds and parses the GET query string used by server-rendered grids for pagination, sorting and filtering.
/// </summary>
/// <remarks>
/// The URL parameter <c>page</c> is one-based (<c>?page=2</c> is the second page), while
/// <see cref="GridDataRequest.PageIndex"/> is zero-based. Sort descriptors are serialized as
/// adjacent <c>sort</c>, <c>dir</c> and optional <c>nulls</c> parameters:
/// <c>?page=1&amp;pageSize=25&amp;sort=name&amp;dir=asc&amp;sort=date&amp;dir=desc</c>.
/// Each <c>dir</c> or <c>nulls</c> parameter applies to the most recent <c>sort</c> parameter;
/// when omitted, direction defaults to <c>asc</c> and null placement defaults to <c>last</c>.
/// Filter descriptors are serialized as adjacent <c>filter</c>, <c>fop</c> and optional <c>fval</c> parameters:
/// <c>?filter=name&amp;fop=co&amp;fval=ana&amp;filter=amount&amp;fop=gt&amp;fval=100</c>.
/// Each <c>fop</c> or <c>fval</c> parameter applies to the most recent <c>filter</c> parameter;
/// when omitted, operator defaults to <c>eq</c> and value defaults to empty.
/// Filter operators: <c>eq</c> (=), <c>ne</c> (!=), <c>gt</c> (&gt;), <c>lt</c> (&lt;),
/// <c>co</c> (contains), <c>sw</c> (startsWith).
/// </remarks>
public static class GridQueryString
{
    /// <summary>Query-string parameter name for the one-based page number.</summary>
    public const string PageParameter = "page";

    /// <summary>Query-string parameter name for the page size.</summary>
    public const string PageSizeParameter = "pageSize";

    /// <summary>Query-string parameter name for a sort column key.</summary>
    public const string SortParameter = "sort";

    /// <summary>Query-string parameter name for a sort direction (<c>asc</c> or <c>desc</c>).</summary>
    public const string DirectionParameter = "dir";

    /// <summary>Query-string parameter name for null placement (<c>first</c> or <c>last</c>).</summary>
    public const string NullOrderParameter = "nulls";

    /// <summary>Query-string parameter name for a filter column key (use <c>*</c> for global search).</summary>
    public const string FilterParameter = "filter";

    /// <summary>Query-string parameter name for a filter operator (<c>eq</c>, <c>ne</c>, <c>gt</c>, <c>lt</c>, <c>co</c>, <c>sw</c>).</summary>
    public const string FilterOperatorParameter = "fop";

    /// <summary>Query-string parameter name for a filter value.</summary>
    public const string FilterValueParameter = "fval";

    /// <summary>Default upper bound accepted for <c>pageSize</c> when parsing, to limit provider work from untrusted URLs.</summary>
    public const int DefaultMaxPageSize = 100;

    /// <summary>
    /// Builds the query string for a pagination state and optional sort descriptors.
    /// </summary>
    /// <param name="pagination">Pagination state whose page index and page size are serialized.</param>
    /// <param name="sortDescriptors">Sort descriptors, primary first; <see langword="null"/> or empty for no sorting.</param>
    /// <returns>A query string beginning with <c>?</c>, for example <c>?page=1&amp;pageSize=25&amp;sort=name&amp;dir=asc</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="pagination"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="sortDescriptors"/> contains a null entry.</exception>
    public static string Create(PaginationState pagination, IReadOnlyList<SortDescriptor>? sortDescriptors = null)
    {
        return Create(pagination, sortDescriptors, null);
    }

    /// <summary>
    /// Builds the query string for a pagination state, optional sort descriptors and optional filter descriptors.
    /// </summary>
    /// <param name="pagination">Pagination state whose page index and page size are serialized.</param>
    /// <param name="sortDescriptors">Sort descriptors, primary first; <see langword="null"/> or empty for no sorting.</param>
    /// <param name="filterDescriptors">Filter descriptors, primary first; <see langword="null"/> or empty for no filtering.</param>
    /// <returns>A query string beginning with <c>?</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="pagination"/> is null.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="sortDescriptors"/> or <paramref name="filterDescriptors"/> contains a null entry.</exception>
    public static string Create(
        PaginationState pagination,
        IReadOnlyList<SortDescriptor>? sortDescriptors,
        IReadOnlyList<FilterDescriptor>? filterDescriptors)
    {
        ArgumentNullException.ThrowIfNull(pagination);

        var builder = new StringBuilder();
        builder.Append(
            CultureInfo.InvariantCulture,
            $"?{PageParameter}={(long)pagination.PageIndex + 1}&{PageSizeParameter}={pagination.PageSize}");

        if (sortDescriptors is not null)
        {
            foreach (SortDescriptor? descriptor in sortDescriptors)
            {
                if (descriptor is null)
                {
                    throw new ArgumentException("Sort descriptors cannot contain null entries.", nameof(sortDescriptors));
                }

                builder.Append('&').Append(SortParameter).Append('=').Append(Uri.EscapeDataString(descriptor.Key));
                builder.Append('&')
                    .Append(DirectionParameter)
                    .Append('=')
                    .Append(descriptor.Direction == SortDirection.Descending ? "desc" : "asc");

                if (descriptor.NullOrder == NullOrder.First)
                {
                    builder.Append('&').Append(NullOrderParameter).Append("=first");
                }
            }
        }

        if (filterDescriptors is not null)
        {
            foreach (FilterDescriptor? descriptor in filterDescriptors)
            {
                if (descriptor is null)
                {
                    throw new ArgumentException("Filter descriptors cannot contain null entries.", nameof(filterDescriptors));
                }

                builder.Append('&').Append(FilterParameter).Append('=').Append(Uri.EscapeDataString(descriptor.Key));
                builder.Append('&').Append(FilterOperatorParameter).Append('=').Append(FilterOperatorToString(descriptor.Operator));

                if (descriptor.Value is not null)
                {
                    builder.Append('&').Append(FilterValueParameter).Append('=').Append(Uri.EscapeDataString(descriptor.Value.ToString()!));
                }
            }
        }

        return builder.ToString();
    }

    /// <summary>
    /// Builds the query string for a grid data request.
    /// </summary>
    /// <param name="request">Request whose page index, page size, sort descriptors and filter descriptors are serialized.</param>
    /// <returns>A query string beginning with <c>?</c>.</returns>
    /// <exception cref="ArgumentNullException">Thrown when <paramref name="request"/> is null.</exception>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when the request has a negative page index or a non-positive page size.</exception>
    public static string Create(GridDataRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        var pagination = new PaginationState(pageIndex: request.PageIndex, pageSize: request.PageSize);
        return Create(pagination, request.SortDescriptors, request.FilterDescriptors);
    }

    /// <summary>
    /// Parses a grid query string. Missing parameters use defaults (page 1, <paramref name="defaultPageSize"/>, no sorting);
    /// unknown parameters are ignored. A leading <c>?</c> is optional.
    /// </summary>
    /// <param name="queryString">Query string to parse, with or without a leading <c>?</c>; may be empty or <see langword="null"/>.</param>
    /// <param name="request">On success, the parsed request with a zero-based page index; otherwise <see langword="null"/>.</param>
    /// <param name="defaultPageSize">Page size used when <c>pageSize</c> is absent. Must be greater than zero.</param>
    /// <param name="maxPageSize">Maximum accepted <c>pageSize</c>. Must be at least <paramref name="defaultPageSize"/>.</param>
    /// <returns><see langword="true"/> when the query string is valid; <see langword="false"/> when a known parameter has an invalid or inconsistent value.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="defaultPageSize"/> or <paramref name="maxPageSize"/> is out of range.</exception>
    public static bool TryParse(
        string? queryString,
        [NotNullWhen(true)] out GridDataRequest? request,
        int defaultPageSize = PaginationState.DefaultPageSize,
        int maxPageSize = DefaultMaxPageSize)
    {
        if (defaultPageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(defaultPageSize), defaultPageSize, "Default page size must be greater than zero.");
        }

        if (maxPageSize < defaultPageSize)
        {
            throw new ArgumentOutOfRangeException(nameof(maxPageSize), maxPageSize, "Maximum page size must be at least the default page size.");
        }

        request = null;

        int pageNumber = 1;
        int pageSize = defaultPageSize;
        var sortKeys = new List<string>();
        var sortDirections = new List<SortDirection>();
        var sortNullOrders = new List<NullOrder>();
        var directionSet = new List<bool>();
        var nullOrderSet = new List<bool>();
        var filterKeys = new List<string>();
        var filterOperators = new List<FilterOperator>();
        var filterValues = new List<object?>();
        var filterOperatorSet = new List<bool>();
        var filterValueSet = new List<bool>();

        string query = queryString ?? string.Empty;
        if (query.StartsWith('?'))
        {
            query = query[1..];
        }

        foreach (string segment in query.Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            int separator = segment.IndexOf('=');
            string rawName = separator >= 0 ? segment[..separator] : segment;
            string rawValue = separator >= 0 ? segment[(separator + 1)..] : string.Empty;

            string name;
            string value;
            try
            {
                name = Uri.UnescapeDataString(rawName.Replace('+', ' '));
                value = Uri.UnescapeDataString(rawValue.Replace('+', ' '));
            }
            catch (UriFormatException)
            {
                return false;
            }

            if (string.Equals(name, PageParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out pageNumber) || pageNumber < 1)
                {
                    return false;
                }
            }
            else if (string.Equals(name, PageSizeParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out pageSize)
                    || pageSize <= 0
                    || pageSize > maxPageSize)
                {
                    return false;
                }
            }
            else if (string.Equals(name, SortParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }

                sortKeys.Add(value);
                sortDirections.Add(SortDirection.Ascending);
                sortNullOrders.Add(NullOrder.Last);
                directionSet.Add(false);
                nullOrderSet.Add(false);
            }
            else if (string.Equals(name, DirectionParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (sortKeys.Count == 0
                    || directionSet[^1]
                    || !TryParseDirection(value, out SortDirection direction))
                {
                    return false;
                }

                sortDirections[^1] = direction;
                directionSet[^1] = true;
            }
            else if (string.Equals(name, NullOrderParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (sortKeys.Count == 0
                    || nullOrderSet[^1]
                    || !TryParseNullOrder(value, out NullOrder nullOrder))
                {
                    return false;
                }

                sortNullOrders[^1] = nullOrder;
                nullOrderSet[^1] = true;
            }
            else if (string.Equals(name, FilterParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    return false;
                }

                filterKeys.Add(value);
                filterOperators.Add(FilterOperator.Equals);
                filterValues.Add(null);
                filterOperatorSet.Add(false);
                filterValueSet.Add(false);
            }
            else if (string.Equals(name, FilterOperatorParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (filterKeys.Count == 0
                    || filterOperatorSet[^1]
                    || !TryParseFilterOperator(value, out FilterOperator filterOperator))
                {
                    return false;
                }

                filterOperators[^1] = filterOperator;
                filterOperatorSet[^1] = true;
            }
            else if (string.Equals(name, FilterValueParameter, StringComparison.OrdinalIgnoreCase))
            {
                if (filterKeys.Count == 0 || filterValueSet[^1])
                {
                    return false;
                }

                filterValues[^1] = value;
                filterValueSet[^1] = true;
            }
        }

        var descriptors = new SortDescriptor[sortKeys.Count];
        for (int i = 0; i < sortKeys.Count; i++)
        {
            descriptors[i] = new SortDescriptor(sortKeys[i], sortDirections[i], sortNullOrders[i]);
        }

        var filterDescriptors = new FilterDescriptor[filterKeys.Count];
        for (int i = 0; i < filterKeys.Count; i++)
        {
            filterDescriptors[i] = new FilterDescriptor(filterKeys[i], filterOperators[i], filterValues[i]);
        }

        request = new GridDataRequest
        {
            PageIndex = pageNumber - 1,
            PageSize = pageSize,
            SortDescriptors = descriptors.Length == 0 ? [] : Array.AsReadOnly(descriptors),
            FilterDescriptors = filterDescriptors.Length == 0 ? [] : Array.AsReadOnly(filterDescriptors),
        };

        return true;
    }

    private static bool TryParseDirection(string value, out SortDirection direction)
    {
        if (string.Equals(value, "asc", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "ascending", StringComparison.OrdinalIgnoreCase))
        {
            direction = SortDirection.Ascending;
            return true;
        }

        if (string.Equals(value, "desc", StringComparison.OrdinalIgnoreCase)
            || string.Equals(value, "descending", StringComparison.OrdinalIgnoreCase))
        {
            direction = SortDirection.Descending;
            return true;
        }

        direction = default;
        return false;
    }

    private static bool TryParseNullOrder(string value, out NullOrder nullOrder)
    {
        if (string.Equals(value, "first", StringComparison.OrdinalIgnoreCase))
        {
            nullOrder = NullOrder.First;
            return true;
        }

        if (string.Equals(value, "last", StringComparison.OrdinalIgnoreCase))
        {
            nullOrder = NullOrder.Last;
            return true;
        }

        nullOrder = default;
        return false;
    }

    private static string FilterOperatorToString(FilterOperator op) => op switch
    {
        FilterOperator.Equals => "eq",
        FilterOperator.NotEquals => "ne",
        FilterOperator.GreaterThan => "gt",
        FilterOperator.LessThan => "lt",
        FilterOperator.Contains => "co",
        FilterOperator.StartsWith => "sw",
        _ => "eq",
    };

    private static bool TryParseFilterOperator(string value, out FilterOperator op)
    {
        if (string.Equals(value, "eq", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.Equals;
            return true;
        }

        if (string.Equals(value, "ne", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.NotEquals;
            return true;
        }

        if (string.Equals(value, "gt", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.GreaterThan;
            return true;
        }

        if (string.Equals(value, "lt", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.LessThan;
            return true;
        }

        if (string.Equals(value, "co", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.Contains;
            return true;
        }

        if (string.Equals(value, "sw", StringComparison.OrdinalIgnoreCase))
        {
            op = FilterOperator.StartsWith;
            return true;
        }

        op = default;
        return false;
    }
}
