using System.Globalization;
using Basalto.Core.Data;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Reusable pagination control with first/previous/next/last buttons, numbered pages with ellipsis,
/// configurable page-size selector and a "Mostrando X–Y de Z" summary. Used as the footer of
/// <see cref="DataGrid{TItem}"/> and available for independent use.
/// </summary>
public partial class BasaltoPagination
{
    private static readonly int[] DefaultPageSizeOptions = [10, 25, 50, 100];

    private PaginationState _state = new();
    private IReadOnlyList<int> _pageSizeOptions = DefaultPageSizeOptions;

    /// <summary>Gets or sets the zero-based current page index.</summary>
    [Parameter]
    public int PageIndex { get; set; }

    /// <summary>Gets or sets the callback invoked with the new zero-based page index when the user navigates.</summary>
    [Parameter]
    public EventCallback<int> PageChanged { get; set; }

    /// <summary>Gets or sets the number of rows per page. Defaults to 25.</summary>
    [Parameter]
    public int PageSize { get; set; } = PaginationState.DefaultPageSize;

    /// <summary>Gets or sets the callback invoked with the new page size when the user changes it. The page resets to zero.</summary>
    [Parameter]
    public EventCallback<int> PageSizeChanged { get; set; }

    /// <summary>Gets or sets the total number of rows, or <see langword="null"/> when unknown. The summary and numbered pages are hidden when unknown.</summary>
    [Parameter]
    public int? TotalCount { get; set; }

    /// <summary>Gets or sets the maximum number of visible page entries (pages plus ellipsis markers). Defaults to 7; minimum is 5.</summary>
    [Parameter]
    public int MaxVisiblePages { get; set; } = PaginationState.DefaultMaxVisiblePages;

    /// <summary>Gets or sets the page sizes offered by the selector. Defaults to 10, 25, 50 and 100. The current page size is always included.</summary>
    [Parameter]
    public IReadOnlyList<int>? PageSizeOptions { get; set; }

    /// <summary>Gets or sets a value indicating whether the page-size selector is rendered. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool ShowPageSizeSelector { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the range summary is rendered. Defaults to <see langword="true"/>.</summary>
    [Parameter]
    public bool ShowSummary { get; set; } = true;

    /// <summary>Gets or sets the accessible label of the navigation region. Defaults to <c>Paginación</c>.</summary>
    [Parameter]
    public string NavigationLabel { get; set; } = "Paginación";

    /// <summary>Gets or sets the visible label of the page-size selector. Defaults to <c>Filas por página</c>.</summary>
    [Parameter]
    public string PageSizeLabel { get; set; } = "Filas por página";

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string CssClass => ClassMerge.Merge("bsl-pagination", AdditionalAttributes);

    private string SummaryText =>
        $"Mostrando {_state.FirstItemNumber}–{_state.LastItemNumber} de {_state.TotalCount}";

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (PageIndex < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageIndex), PageIndex, "Page index must be zero or greater.");
        }

        if (PageSize <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(PageSize), PageSize, "Page size must be greater than zero.");
        }

        if (TotalCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(TotalCount), TotalCount, "Total count cannot be negative.");
        }

        if (MaxVisiblePages < PaginationState.MinimumMaxVisiblePages)
        {
            throw new ArgumentOutOfRangeException(
                nameof(MaxVisiblePages),
                MaxVisiblePages,
                $"At least {PaginationState.MinimumMaxVisiblePages} visible page entries are required.");
        }

        _state = new PaginationState(PageIndex, PageSize, TotalCount, MaxVisiblePages);
        _pageSizeOptions = BuildPageSizeOptions();
    }

    private IReadOnlyList<int> BuildPageSizeOptions()
    {
        var sizes = new List<int>();
        foreach (int candidate in PageSizeOptions ?? DefaultPageSizeOptions)
        {
            if (candidate <= 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(PageSizeOptions),
                    candidate,
                    "Page size options must be greater than zero.");
            }

            if (!sizes.Contains(candidate))
            {
                sizes.Add(candidate);
            }
        }

        if (!sizes.Contains(_state.PageSize))
        {
            sizes.Add(_state.PageSize);
        }

        sizes.Sort();
        return sizes;
    }

    private async Task GoToFirstAsync() => await GoToPageAsync(0);

    private async Task GoToPreviousAsync() => await GoToPageAsync(_state.PageIndex - 1);

    private async Task GoToNextAsync() => await GoToPageAsync(_state.PageIndex + 1);

    private async Task GoToLastAsync() =>
        await GoToPageAsync(_state.LastPageIndex ?? _state.PageIndex);

    private async Task GoToPageAsync(int pageIndex)
    {
        PaginationState next = _state.GoToPage(pageIndex);
        if (next.PageIndex == _state.PageIndex)
        {
            return;
        }

        _state = next;
        await PageChanged.InvokeAsync(_state.PageIndex);
    }

    private async Task HandlePageSizeChangeAsync(ChangeEventArgs args)
    {
        string? raw = args.Value?.ToString();
        if (!int.TryParse(raw, NumberStyles.None, CultureInfo.InvariantCulture, out int size)
            || size <= 0
            || !_pageSizeOptions.Contains(size)
            || size == _state.PageSize)
        {
            return;
        }

        _state = _state.WithPageSize(size);
        _pageSizeOptions = BuildPageSizeOptions();
        await PageSizeChanged.InvokeAsync(size);
    }
}
