using Basalto.Core.Data;
using Basalto.Gallery.Shared;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Basalto.Gallery.Razor.Pages;

public class DataGridModel : PageModel
{
    public const int DefaultPageSize = 10;
    public const int MaxPageSize = 100;

    private static readonly string[] Customers =
    [
        "Ana Torres",
        "Luis Méndez",
        "Sofía Ramírez",
        "Carlos Ibáñez",
        "Marta Soler",
    ];

    private static readonly string[] Regions = ["Norte", "Centro", "Sur"];

    public string Theme { get; private set; } = "system";

    public bool InvalidQuery { get; private set; }

    public GridDataRequest GridRequest { get; private set; } = new() { PageSize = DefaultPageSize };

    public PaginationState Pagination { get; private set; } = new(pageSize: DefaultPageSize);

    public IReadOnlyList<OrderRow> Rows { get; private set; } = [];

    public int TotalCount { get; private set; }

    public PaginationState StandalonePagination { get; private set; } = new(pageSize: 10);

    public void OnGet(string? theme, int? standalonePage)
    {
        Theme = GalleryCatalog.NormalizeTheme(theme);

        if (!GridQueryString.TryParse(HttpContext.Request.QueryString.Value, out GridDataRequest? parsed, DefaultPageSize, MaxPageSize))
        {
            InvalidQuery = true;
            parsed = new GridDataRequest { PageIndex = 0, PageSize = DefaultPageSize };
        }

        GridRequest = parsed ?? new GridDataRequest { PageIndex = 0, PageSize = DefaultPageSize };
        IReadOnlyList<OrderRow> sorted = SortOrders(orders, GridRequest.SortDescriptors);
        TotalCount = sorted.Count;
        Pagination = new PaginationState(GridRequest.PageIndex, GridRequest.PageSize, TotalCount);
        Rows = sorted
            .Skip((int)Pagination.SkipCount)
            .Take(Pagination.PageSize)
            .ToArray();

        StandalonePagination = new PaginationState(
            pageIndex: Math.Max(0, standalonePage ?? 0),
            pageSize: 10,
            totalCount: 64);
    }

    private static readonly IReadOnlyList<OrderRow> orders = Enumerable.Range(1, 34)
        .Select(index => new OrderRow(
            $"PED-{1000 + index}",
            Customers[(index - 1) % Customers.Length],
            Regions[(index - 1) % Regions.Length],
            ((index * 137) % 900) + 100))
        .ToArray();

    public string SummaryText
    {
        get
        {
            if (TotalCount == 0)
            {
                return "Mostrando 0–0 de 0";
            }

            return $"Mostrando {Pagination.FirstItemNumber}–{Pagination.LastItemNumber} de {TotalCount}";
        }
    }

    public string? AriaSort(string key) => FindDescriptor(key)?.AriaSort;

    public string SortUrl(string key)
    {
        SortDescriptor? current = FindDescriptor(key);
        List<SortDescriptor> next = [];

        if (current is null)
        {
            next.Add(new SortDescriptor(key, SortDirection.Ascending));
        }
        else if (current.Direction == SortDirection.Ascending)
        {
            next.Add(new SortDescriptor(key, SortDirection.Descending));
        }

        foreach (SortDescriptor descriptor in GridRequest.SortDescriptors)
        {
            if (!string.Equals(descriptor.Key, key, StringComparison.Ordinal))
            {
                next.Add(descriptor);
            }
        }

        return GridQueryString.Create(new PaginationState(0, GridRequest.PageSize), next);
    }

    public string PageUrl(int pageIndex) =>
        GridQueryString.Create(Pagination.GoToPage(pageIndex), GridRequest.SortDescriptors);

    public string PageSizeUrl(int pageSize) =>
        GridQueryString.Create(Pagination.WithPageSize(pageSize), GridRequest.SortDescriptors);

    public string StandaloneUrl(int pageIndex) =>
        $"{HttpContext.Request.Path}?standalonePage={pageIndex}#paginacion-independiente";

    public IHtmlContent SortIcon(string key)
    {
        SortDescriptor? descriptor = FindDescriptor(key);
        if (descriptor is null)
        {
            return HtmlString.Empty;
        }

        string path = descriptor.Direction == SortDirection.Ascending
            ? "M6 15l6-6 6 6"
            : "M6 9l6 6 6-6";
        return new HtmlString($"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" width=\"14\" height=\"14\" class=\"bsl-icon\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><path d=\"{path}\"/></svg>");
    }

    public IHtmlContent NavIcon(bool doubleChevron, bool pointsLeft)
    {
        string path = pointsLeft ? "M14 6l-6 6 6 6" : "M10 6l6 6-6 6";
        string first = $"<svg xmlns=\"http://www.w3.org/2000/svg\" viewBox=\"0 0 24 24\" width=\"16\" height=\"16\" class=\"bsl-icon\" fill=\"none\" stroke=\"currentColor\" stroke-width=\"2\" stroke-linecap=\"round\" stroke-linejoin=\"round\" aria-hidden=\"true\"><path d=\"{path}\"/></svg>";
        if (!doubleChevron)
        {
            return new HtmlString(first);
        }

        return new HtmlString(first + first);
    }

    private static IReadOnlyList<OrderRow> SortOrders(
        IReadOnlyList<OrderRow> source,
        IReadOnlyList<SortDescriptor> descriptors)
    {
        if (descriptors.Count == 0)
        {
            return source;
        }

        IOrderedEnumerable<OrderRow>? ordered = null;
        foreach (SortDescriptor descriptor in descriptors)
        {
            Func<OrderRow, object> selector = descriptor.Key switch
            {
                "id" => order => order.Id,
                "customer" => order => order.Customer,
                "region" => order => order.Region,
                "amount" => order => order.Amount,
                _ => order => order.Id,
            };

            IComparer<object> comparer = descriptor.Direction == SortDirection.Descending
                ? DescendingComparer.Instance
                : Comparer<object>.Default;

            ordered = ordered is null
                ? source.OrderBy(selector, comparer)
                : ordered.ThenBy(selector, comparer);
        }

        return (ordered ?? source.AsEnumerable()).ToArray();
    }

    private SortDescriptor? FindDescriptor(string key) =>
        GridRequest.SortDescriptors.FirstOrDefault(descriptor => string.Equals(descriptor.Key, key, StringComparison.Ordinal));

    public sealed record OrderRow(string Id, string Customer, string Region, int Amount);

    private sealed class DescendingComparer : Comparer<object>
    {
        public static readonly DescendingComparer Instance = new();

        public override int Compare(object? x, object? y) => Comparer<object>.Default.Compare(y, x);
    }
}
