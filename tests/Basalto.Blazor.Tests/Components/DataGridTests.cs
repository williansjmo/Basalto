using System.Collections.ObjectModel;
using System.Globalization;
using Basalto.Blazor.Components;
using Basalto.Core.Data;
using Basalto.Core.Selection;
using Basalto.Core.Validation;
using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Tests.Components;

public sealed class DataGridTests
{
    private static readonly Row[] SampleRows =
    [
        new Row(1, "C", 30),
        new Row(2, "A", 20),
        new Row(3, "B", 10),
        new Row(4, "D", 40),
    ];

    private static GridColumn<Row>[] Columns() =>
    [
        new GridColumn<Row>
        {
            Key = "id",
            Header = "Id",
            TextSelector = row => row.Id.ToString(CultureInfo.InvariantCulture),
            SortKeySelector = row => row.Id,
            Alignment = GridColumnAlignment.End,
        },
        new GridColumn<Row>
        {
            Key = "name",
            Header = "Nombre",
            TextSelector = row => row.Name,
            SortKeySelector = row => row.Name,
        },
        new GridColumn<Row>
        {
            Key = "amount",
            Header = "Importe",
            TextSelector = row => row.Amount.ToString(CultureInfo.InvariantCulture),
            SortKeySelector = row => row.Amount,
            Alignment = GridColumnAlignment.Center,
        },
    ];

    private static Row[] SequentialRows(int count) =>
        Enumerable.Range(1, count)
            .Select(i => new Row(i, $"Fila {i:00}", i * 10))
            .ToArray();

    private static int[] RenderedRowIndexes(IRenderedComponent<DataGrid<Row>> cut) =>
        cut.FindAll("tr.bsl-datagrid__row")
            .Select(row => int.Parse(row.GetAttribute("data-row")!, CultureInfo.InvariantCulture))
            .ToArray();

    private static string[] ColumnTexts(IRenderedComponent<DataGrid<Row>> cut, int column) =>
        cut.FindAll($"tbody td[data-col='{column}']").Select(td => td.TextContent).ToArray();

    [Fact]
    public void Render_InMemorySource_ShowsHeadersRowsAndPagination()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.AriaLabel, "Pedidos")
            .AddUnmatched("id", "grid-pedidos")
            .AddUnmatched("class", "mi-grid"));

        var root = cut.Find(".bsl-datagrid");
        Assert.Equal("grid-pedidos", root.GetAttribute("id"));
        Assert.Contains("mi-grid", root.GetAttribute("class"));

        var table = cut.Find("table[role='grid']");
        Assert.Equal("Pedidos", table.GetAttribute("aria-label"));
        Assert.Equal("5", table.GetAttribute("aria-rowcount"));
        Assert.Equal("3", table.GetAttribute("aria-colcount"));
        Assert.False(table.HasAttribute("aria-multiselectable"));
        Assert.False(table.HasAttribute("aria-busy"));
        Assert.Contains("--_bsl-datagrid-row-height: 36px", table.GetAttribute("style"));

        var headers = cut.FindAll("th[role='columnheader']");
        Assert.Equal(["Id", "Nombre", "Importe"], headers.Select(h => h.TextContent.Trim()));
        Assert.Contains("bsl-datagrid__header--end", headers[0].GetAttribute("class"));
        Assert.Contains("bsl-datagrid__header--center", headers[2].GetAttribute("class"));
        Assert.All(headers, header => Assert.False(header.HasAttribute("aria-sort")));

        Assert.Equal([0, 1, 2, 3], RenderedRowIndexes(cut));
        Assert.Equal(4, cut.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Empty(cut.FindAll(".bsl-datagrid__spacer"));
        Assert.Equal(["C", "A", "B", "D"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.Equal("Mostrando 1–4 de 4", cut.Find(".bsl-pagination__summary").TextContent);
    }

    [Fact]
    public void Render_PageSizeAndAlignment_AppliesClassesAndLimitsRows()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(25))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10));

        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, 9], RenderedRowIndexes(cut));
        Assert.Equal("Mostrando 1–10 de 25", cut.Find(".bsl-pagination__summary").TextContent);
        var firstRow = cut.Find("tbody tr[data-row='0']");
        Assert.Contains("bsl-datagrid__cell--end", firstRow.QuerySelectorAll("td")[0].GetAttribute("class"));
        Assert.Contains("bsl-datagrid__cell--center", firstRow.QuerySelectorAll("td")[2].GetAttribute("class"));
        Assert.Equal(3, cut.FindAll(".bsl-pagination__page, .bsl-pagination__ellipsis").Count);
    }

    [Fact]
    public void Render_CellTemplateAndSortableFalse_RendersTemplateAndPlainHeader()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        GridColumn<Row>[] columns =
        [
            new GridColumn<Row>
            {
                Key = "name",
                Header = "Nombre",
                TextSelector = row => row.Name,
                Sortable = false,
            },
            new GridColumn<Row>
            {
                Key = "id",
                Header = "Id",
                TextSelector = row => row.Id.ToString(CultureInfo.InvariantCulture),
                CellTemplate = row => builder =>
                {
                    builder.OpenElement(0, "strong");
                    builder.AddContent(1, $"#{row.Id}");
                    builder.CloseElement();
                },
            },
        ];

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, columns));

        Assert.Single(cut.FindAll("button.bsl-datagrid__sort"));
        Assert.Equal("Id", cut.Find("button.bsl-datagrid__sort .bsl-datagrid__sort-label").TextContent);
        Assert.Equal("Nombre", cut.FindAll("th")[0].TextContent.Trim());
        Assert.Equal("#1", cut.Find("tbody tr[data-row='0'] td[data-col='1'] strong").TextContent);
    }

    [Fact]
    public void Render_NoSourceOrColumns_ShowsEmptyMessage()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.Columns, Columns())
            .Add(x => x.EmptyText, "Sin resultados"));

        Assert.Equal("Sin resultados", cut.Find(".bsl-datagrid__message").TextContent);
        Assert.Equal("3", cut.Find(".bsl-datagrid__message").GetAttribute("colspan"));
        Assert.Empty(cut.FindAll("tr.bsl-datagrid__row"));

        var withoutColumns = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows));

        Assert.Equal("No hay datos para mostrar.", withoutColumns.Find(".bsl-datagrid__message").TextContent);
        Assert.Equal("1", withoutColumns.Find(".bsl-datagrid__message").GetAttribute("colspan"));
    }

    [Fact]
    public void Render_InvalidParameters_Throw()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.DataProvider, new DeferredProvider())
            .Add(x => x.Columns, Columns())));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.MaxVisiblePages, 4)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.RowHeight, double.NaN)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.RowHeight, 0)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.Overscan, -1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, (SelectionMode)99)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionUnit, (GridSelectionUnit)99)));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.EditMode, (GridEditMode)99)));
    }

    [Fact]
    public void Render_InvalidColumns_Throw()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new GridColumn<Row>[] { null! })));
        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row> { Key = " ", Header = "Id", TextSelector = row => row.Name },
            })));
        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row> { Key = "id", Header = "", TextSelector = row => row.Name },
            })));
        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row> { Key = "id", Header = "Id", TextSelector = null! },
            })));
        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row> { Key = "id", Header = "Id", TextSelector = row => row.Name },
                new GridColumn<Row> { Key = "id", Header = "Otro", TextSelector = row => row.Amount.ToString(CultureInfo.InvariantCulture) },
            })));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row>
                {
                    Key = "id",
                    Header = "Id",
                    TextSelector = row => row.Name,
                    Alignment = (GridColumnAlignment)99,
                },
            })));
        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row>
                {
                    Key = "id",
                    Header = "Id",
                    TextSelector = row => row.Name,
                    Editable = true,
                },
            })));
        Assert.Throws<ArgumentOutOfRangeException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, new[]
            {
                new GridColumn<Row>
                {
                    Key = "id",
                    Header = "Id",
                    TextSelector = row => row.Name,
                    Editable = true,
                    EditValueSelector = row => row.Id,
                    EditorKind = (GridEditorKind)99,
                },
            })));
    }

    [Fact]
    public async Task Sort_SingleClick_CyclesAscendingDescendingUnsortedAndRaisesCallbacks()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Row[] rows = [new Row(1, "B", 30), new Row(2, "A", 20), new Row(3, "C", 10)];
        var sorting = new List<IReadOnlyList<SortDescriptor>>();
        var sorted = new List<IReadOnlyList<SortDescriptor>>();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.Sorting, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value => sorting.Add(value)))
            .Add(x => x.Sorted, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value => sorted.Add(value))));

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["A", "B", "C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.Equal("ascending", cut.FindAll("th[role='columnheader']")[1].GetAttribute("aria-sort"));
        Assert.Single(cut.FindAll(".bsl-datagrid__sort-icon svg"));
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], sorting[^1]);
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], sorted[^1]);
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], cut.Instance.SortDescriptors);

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["C", "B", "A"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.Equal("descending", cut.FindAll("th[role='columnheader']")[1].GetAttribute("aria-sort"));
        Assert.Equal([new SortDescriptor("name", SortDirection.Descending)], sorted[^1]);

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["B", "A", "C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.False(cut.FindAll("th[role='columnheader']")[1].HasAttribute("aria-sort"));
        Assert.Empty(cut.FindAll(".bsl-datagrid__sort-icon svg"));
        Assert.Empty(sorted[^1]);
        Assert.Equal(3, sorting.Count);
        Assert.Equal(3, sorted.Count);
    }

    [Fact]
    public async Task Sort_ShiftClick_BuildsAndCyclesMultiColumnSort()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Row[] rows = [new Row(1, "B", 20), new Row(2, "A", 30), new Row(3, "A", 10), new Row(4, "C", 5)];
        var sorted = new List<IReadOnlyList<SortDescriptor>>();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.Sorted, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value => sorted.Add(value))));

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());
        Assert.Equal(["2", "3", "1", "4"], ColumnTexts(cut, 0));

        await cut.FindAll("button.bsl-datagrid__sort")[2].ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal(["3", "2", "1", "4"], ColumnTexts(cut, 0));
        Assert.Equal("ascending", cut.FindAll("th[role='columnheader']")[1].GetAttribute("aria-sort"));
        Assert.Equal("ascending", cut.FindAll("th[role='columnheader']")[2].GetAttribute("aria-sort"));
        Assert.Equal(
            [new SortDescriptor("name", SortDirection.Ascending), new SortDescriptor("amount", SortDirection.Ascending)],
            cut.Instance.SortDescriptors);

        await cut.FindAll("button.bsl-datagrid__sort")[2].ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal(["2", "3", "1", "4"], ColumnTexts(cut, 0));
        Assert.Equal("descending", cut.FindAll("th[role='columnheader']")[2].GetAttribute("aria-sort"));
        Assert.Equal(
            [new SortDescriptor("name", SortDirection.Ascending), new SortDescriptor("amount", SortDirection.Descending)],
            sorted[^1]);

        await cut.FindAll("button.bsl-datagrid__sort")[2].ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal(["2", "3", "1", "4"], ColumnTexts(cut, 0));
        Assert.False(cut.FindAll("th[role='columnheader']")[2].HasAttribute("aria-sort"));
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], cut.Instance.SortDescriptors);

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal("descending", cut.FindAll("th[role='columnheader']")[1].GetAttribute("aria-sort"));
        Assert.Equal([new SortDescriptor("name", SortDirection.Descending)], cut.Instance.SortDescriptors);

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Empty(cut.Instance.SortDescriptors);
        Assert.Equal(["1", "2", "3", "4"], ColumnTexts(cut, 0));
    }

    [Fact]
    public async Task Sort_UsesCustomComparerWhenProvided()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Row[] rows = [new Row(1, "B", 30), new Row(2, "A", 20), new Row(3, "C", 10)];
        var comparer = new SortComparer<Row>()
            .AddKey("name", row => row.Id, Comparer<int>.Default);

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SortComparer, comparer));
        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal(["B", "A", "C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
    }

    [Fact]
    public async Task Sort_ResetsPageWhenConfiguredAndClearsSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var selectionChanges = new List<GridSelectionChange>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(25))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10)
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectionChanged, EventCallback.Factory.Create<GridSelectionChange>(this, value => selectionChanges.Add(value))));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 3']").ClickAsync(new MouseEventArgs());
        Assert.Equal(["21", "22", "23", "24", "25"], ColumnTexts(cut, 0));
        await cut.Find("td[data-row='0'][data-col='1']").ClickAsync(new MouseEventArgs());

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal("Mostrando 1–10 de 25", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal([0, 1, 2, 3, 4, 5, 6, 7, 8, 9], RenderedRowIndexes(cut));
        Assert.Equal("Fila 01", cut.Find("td[data-row='0'][data-col='1']").TextContent);
        Assert.Empty(selectionChanges[^1].RowIndices);
        Assert.Null(selectionChanges[^1].ActiveCell);
        Assert.Empty(cut.Instance.Selection.RowIndices);
    }

    [Fact]
    public async Task Sort_ResetPageOnSortFalse_PreservesCurrentPage()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(25))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10)
            .Add(x => x.ResetPageOnSort, false));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 3']").ClickAsync(new MouseEventArgs());
        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal("Mostrando 21–25 de 25", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal([0, 1, 2, 3, 4], RenderedRowIndexes(cut));
        Assert.Equal(["21", "22", "23", "24", "25"], ColumnTexts(cut, 0));
        Assert.Equal("Fila 21", cut.Find("td[data-row='0'][data-col='1']").TextContent);
        Assert.Equal(2, cut.Instance.Pagination.PageIndex);
        Assert.Equal("ascending", cut.FindAll("th[role='columnheader']")[1].GetAttribute("aria-sort"));
    }

    [Fact]
    public async Task Pagination_ClickPageAndChangeSize_RaisesPageChangedAndResetsSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var pageChanges = new List<GridPageChange>();
        var selectionChanges = new List<GridSelectionChange>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(25))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10)
            .Add(x => x.PageSizeOptions, [5, 10, 25])
            .Add(x => x.PageChanged, EventCallback.Factory.Create<GridPageChange>(this, value => pageChanges.Add(value)))
            .Add(x => x.SelectionChanged, EventCallback.Factory.Create<GridSelectionChange>(this, value => selectionChanges.Add(value))));

        await cut.Find("td[data-row='0'][data-col='1']").ClickAsync(new MouseEventArgs());
        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());

        Assert.Equal(["11", "12", "13", "14", "15", "16", "17", "18", "19", "20"], ColumnTexts(cut, 0));
        Assert.Equal("Mostrando 11–20 de 25", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal(new GridPageChange { PageIndex = 1, PageSize = 10, TotalCount = 25 }, pageChanges[^1]);
        Assert.Empty(selectionChanges[^1].RowIndices);
        Assert.Equal(1, cut.Instance.Pagination.PageIndex);

        await cut.Find("td[data-row='1'][data-col='1']").ClickAsync(new MouseEventArgs());
        await cut.Find("select.bsl-pagination__select").ChangeAsync(new ChangeEventArgs { Value = "5" });

        Assert.Equal(["1", "2", "3", "4", "5"], ColumnTexts(cut, 0));
        Assert.Equal("Mostrando 1–5 de 25", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal(new GridPageChange { PageIndex = 0, PageSize = 5, TotalCount = 25 }, pageChanges[^1]);
        Assert.Equal(0, cut.Instance.Pagination.PageIndex);
        Assert.Equal(5, cut.Instance.Pagination.PageSize);
        Assert.Empty(selectionChanges[^1].RowIndices);
        Assert.Equal(2, pageChanges.Count);
    }

    [Fact]
    public async Task Selection_RowSingle_ReplacesSelectionAndRaisesChanges()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<GridSelectionChange>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionChanged, EventCallback.Factory.Create<GridSelectionChange>(this, value => changes.Add(value))));

        Assert.All(cut.FindAll("tr.bsl-datagrid__row"), row => Assert.Equal("false", row.GetAttribute("aria-selected")));
        Assert.All(cut.FindAll("tbody td"), (cell, index) => Assert.Equal(index == 0 ? "0" : "-1", cell.GetAttribute("tabindex")));

        await cut.Find("td[data-row='1'][data-col='1']").ClickAsync(new MouseEventArgs());

        var row0 = cut.Find("tr.bsl-datagrid__row[data-row='0']");
        var row1 = cut.Find("tr.bsl-datagrid__row[data-row='1']");
        var row2 = cut.Find("tr.bsl-datagrid__row[data-row='2']");
        Assert.Equal("false", row0.GetAttribute("aria-selected"));
        Assert.Equal("true", row1.GetAttribute("aria-selected"));
        Assert.False(row0.HasAttribute("style"));
        Assert.Contains("bsl-datagrid__row--selected", row1.GetAttribute("class"));
        Assert.Equal("false", row2.GetAttribute("aria-selected"));
        Assert.Equal("-1", cut.Find("td[data-row='0'][data-col='0']").GetAttribute("tabindex"));
        Assert.Equal("0", cut.Find("td[data-row='1'][data-col='1']").GetAttribute("tabindex"));
        Assert.Equal([1], changes[^1].RowIndices);
        Assert.Empty(changes[^1].Cells);
        Assert.Equal(new GridCell(1, 1), changes[^1].ActiveCell);
        Assert.Equal([1], cut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(1, 1), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='2'][data-col='2']").ClickAsync(new MouseEventArgs());

        Assert.Equal([2], cut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(2, 2), cut.Instance.Selection.ActiveCell);
        Assert.Equal("false", cut.Find("tr[data-row='1']").GetAttribute("aria-selected"));
        Assert.Equal("true", cut.Find("tr[data-row='2']").GetAttribute("aria-selected"));
        Assert.Equal(2, changes.Count);

        await cut.Find("td[data-row='2'][data-col='2']").ClickAsync(new MouseEventArgs());
        Assert.Equal(2, changes.Count);
    }

    [Fact]
    public async Task Selection_RowMultiple_ToggleAndRangeExtension()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple));

        Assert.Equal("true", cut.Find("table[role='grid']").GetAttribute("aria-multiselectable"));

        await cut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='2'][data-col='0']").ClickAsync(new MouseEventArgs { CtrlKey = true });
        Assert.Equal([0, 2], cut.Instance.Selection.RowIndices);
        Assert.Equal("true", cut.Find("tr[data-row='2']").GetAttribute("aria-selected"));

        await cut.Find("td[data-row='2'][data-col='0']").ClickAsync(new MouseEventArgs { CtrlKey = true });
        Assert.Equal([0], cut.Instance.Selection.RowIndices);
        Assert.Equal("false", cut.Find("tr[data-row='2']").GetAttribute("aria-selected"));

        await cut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='3'][data-col='0']").ClickAsync(new MouseEventArgs { ShiftKey = true });
        Assert.Equal([0, 1, 2, 3], cut.Instance.Selection.RowIndices);
    }

    [Fact]
    public async Task Selection_RowMultiple_ShiftClickExtendsFromAnchor()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(6))
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple));

        await cut.Find("td[data-row='1'][data-col='0']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='4'][data-col='0']").ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal([1, 2, 3, 4], cut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(4, 0), cut.Instance.Selection.ActiveCell);
    }

    [Fact]
    public async Task Selection_None_AllowsActiveCellWithoutSelecting()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<GridSelectionChange>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.None)
            .Add(x => x.SelectionChanged, EventCallback.Factory.Create<GridSelectionChange>(this, value => changes.Add(value))));

        await cut.Find("td[data-row='1'][data-col='2']").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(1, 2), cut.Instance.Selection.ActiveCell);
        Assert.All(cut.FindAll("tr.bsl-datagrid__row"), row => Assert.Equal("false", row.GetAttribute("aria-selected")));
        Assert.Single(changes);
        Assert.Empty(changes[0].RowIndices);
        Assert.Equal(new GridCell(1, 2), changes[0].ActiveCell);
    }

    [Fact]
    public async Task Selection_CellMultiple_TracksCellsAndRows()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectionUnit, GridSelectionUnit.Cell));

        var allRows = cut.FindAll("tr.bsl-datagrid__row");
        Assert.All(allRows, row => Assert.False(row.HasAttribute("aria-selected")));
        Assert.All(cut.FindAll("tbody td"), cell => Assert.Equal("false", cell.GetAttribute("aria-selected")));

        await cut.Find("td[data-row='0'][data-col='1']").ClickAsync(new MouseEventArgs());

        Assert.Equal("true", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("aria-selected"));
        Assert.False(cut.Find("tr[data-row='0']").HasAttribute("aria-selected"));
        Assert.Contains("bsl-datagrid__cell--selected", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("class"));
        Assert.Equal([0], cut.Instance.Selection.RowIndices);
        Assert.Equal([new GridCell(0, 1)], cut.Instance.Selection.Cells);
        Assert.Equal(new GridCell(0, 1), cut.Instance.Selection.ActiveCell);
        Assert.Equal("false", cut.Find("td[data-row='0'][data-col='0']").GetAttribute("aria-selected"));
        Assert.Equal("true", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("aria-selected"));

        await cut.Find("td[data-row='2'][data-col='0']").ClickAsync(new MouseEventArgs { CtrlKey = true });

        Assert.Equal([0, 2], cut.Instance.Selection.RowIndices);
        Assert.Equal([new GridCell(0, 1), new GridCell(2, 0)], cut.Instance.Selection.Cells);
        Assert.Equal(new GridCell(2, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='2'][data-col='0']").ClickAsync(new MouseEventArgs { CtrlKey = true });
        Assert.Equal([new GridCell(0, 1)], cut.Instance.Selection.Cells);
    }

    [Fact]
    public async Task Selection_CellMultiple_ShiftClickExtendsRowMajorRange()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectionUnit, GridSelectionUnit.Cell));

        await cut.Find("td[data-row='0'][data-col='1']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='1'][data-col='2']").ClickAsync(new MouseEventArgs { ShiftKey = true });

        Assert.Equal(
            [new GridCell(0, 1), new GridCell(0, 2), new GridCell(1, 0), new GridCell(1, 1), new GridCell(1, 2)],
            cut.Instance.Selection.Cells);
        Assert.Equal([0, 1], cut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(1, 2), cut.Instance.Selection.ActiveCell);
    }

    [Fact]
    public async Task Selection_CellSingle_ReplacesPreviousCell()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionUnit, GridSelectionUnit.Cell));

        await cut.Find("td[data-row='0'][data-col='1']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='3'][data-col='2']").ClickAsync(new MouseEventArgs());

        Assert.Equal([new GridCell(3, 2)], cut.Instance.Selection.Cells);
        Assert.Equal([3], cut.Instance.Selection.RowIndices);
        Assert.Equal("false", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("aria-selected"));
        Assert.Equal("true", cut.Find("td[data-row='3'][data-col='2']").GetAttribute("aria-selected"));
    }

    [Fact]
    public async Task Keyboard_ArrowsHomeEndPageAndTab_MovesActiveCellAndSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(10))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10)
            .Add(x => x.Virtualize, false));

        await cut.InvokeAsync(() => cut.Instance.OnViewportMetrics(0, 72));

        await cut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown" });
        Assert.Equal(new GridCell(1, 0), cut.Instance.Selection.ActiveCell);
        Assert.Equal([1], cut.Instance.Selection.RowIndices);
        Assert.Equal("0", cut.Find("td[data-row='1'][data-col='0']").GetAttribute("tabindex"));

        await cut.Find("td[data-row='1'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowRight" });
        Assert.Equal(new GridCell(1, 1), cut.Instance.Selection.ActiveCell);
        Assert.Equal([1], cut.Instance.Selection.RowIndices);
        Assert.Equal("0", cut.Find("td[data-row='1'][data-col='1']").GetAttribute("tabindex"));

        await cut.Find("td[data-row='1'][data-col='1']").KeyDownAsync(new KeyboardEventArgs { Key = "End" });
        Assert.Equal(new GridCell(1, 2), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='1'][data-col='2']").KeyDownAsync(new KeyboardEventArgs { Key = "Home" });
        Assert.Equal(new GridCell(1, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='1'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "PageDown" });
        Assert.Equal(new GridCell(3, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='3'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "PageUp" });
        Assert.Equal(new GridCell(1, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='1'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "End", CtrlKey = true });
        Assert.Equal(new GridCell(9, 2), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='9'][data-col='2']").KeyDownAsync(new KeyboardEventArgs { Key = "Home", CtrlKey = true });
        Assert.Equal(new GridCell(0, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "Tab" });
        Assert.Equal(new GridCell(0, 1), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='0'][data-col='1']").KeyDownAsync(new KeyboardEventArgs { Key = "Tab", ShiftKey = true });
        Assert.Equal(new GridCell(0, 0), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='9'][data-col='2']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='9'][data-col='2']").KeyDownAsync(new KeyboardEventArgs { Key = "Tab" });
        Assert.Equal(new GridCell(9, 2), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='9'][data-col='2']").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowLeft" });
        Assert.Equal(new GridCell(9, 1), cut.Instance.Selection.ActiveCell);

        await cut.Find("td[data-row='9'][data-col='1']").KeyDownAsync(new KeyboardEventArgs { Key = "Unknown" });
        Assert.Equal(new GridCell(9, 1), cut.Instance.Selection.ActiveCell);
    }

    [Fact]
    public async Task Keyboard_ShiftArrows_ExtendsSelectionInRowAndCellModes()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var rowCut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(6))
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple));

        await rowCut.Find("td[data-row='1'][data-col='0']").ClickAsync(new MouseEventArgs());
        await rowCut.Find("td[data-row='1'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowDown", ShiftKey = true });
        Assert.Equal([1, 2], rowCut.Instance.Selection.RowIndices);
        Assert.Equal(new GridCell(2, 0), rowCut.Instance.Selection.ActiveCell);

        var cellCut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(6))
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectionUnit, GridSelectionUnit.Cell));

        await cellCut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        await cellCut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "ArrowRight", ShiftKey = true });
        Assert.Equal([new GridCell(0, 0), new GridCell(0, 1)], cellCut.Instance.Selection.Cells);
        Assert.Equal(new GridCell(0, 1), cellCut.Instance.Selection.ActiveCell);
    }

    [Fact]
    public async Task Keyboard_CtrlC_RaisesTsvForSelectedRowsAndCells()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var copies = new List<string>();
        var rowCut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, value => copies.Add(value))));

        await rowCut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        await rowCut.Find("td[data-row='2'][data-col='0']").ClickAsync(new MouseEventArgs { ShiftKey = true });
        await rowCut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "c", CtrlKey = true });

        Assert.Equal("1\tC\t30\r\n2\tA\t20\r\n3\tB\t10", copies[^1]);

        var cellCopies = new List<string>();
        var cellCut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.SelectionMode, SelectionMode.Multiple)
            .Add(x => x.SelectionUnit, GridSelectionUnit.Cell)
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, value => cellCopies.Add(value))));

        await cellCut.Find("td[data-row='0'][data-col='2']").ClickAsync(new MouseEventArgs());
        await cellCut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs { CtrlKey = true });
        await cellCut.Find("td[data-row='2'][data-col='1']").ClickAsync(new MouseEventArgs { CtrlKey = true });
        await cellCut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "c", MetaKey = true });

        Assert.Equal("1\t30\r\nB", cellCopies[^1]);
    }

    [Fact]
    public async Task Keyboard_CtrlCWithoutSelection_DoesNotRaiseCopyAndPlainTextUnchanged()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var copies = new List<string>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.OnCopy, EventCallback.Factory.Create<string>(this, value => copies.Add(value))));

        await cut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "c", CtrlKey = true });
        Assert.Empty(copies);

        await cut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='0'][data-col='0']").KeyDownAsync(new KeyboardEventArgs { Key = "c", CtrlKey = true });
        Assert.Equal(["1\tC\t30"], copies);
    }

    [Fact]
    public async Task Selection_ResetOnParametersSet_WhenItemsSourceReplaced()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        Row[] first = [new Row(1, "A", 10), new Row(2, "B", 20)];
        Row[] second = [new Row(3, "C", 30)];
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, first)
            .Add(x => x.Columns, Columns()));

        await cut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        Assert.Equal([0], cut.Instance.Selection.RowIndices);

        cut.Render(p => p
            .Add(x => x.ItemsSource, second)
            .Add(x => x.Columns, Columns()));

        Assert.Empty(cut.Instance.Selection.RowIndices);
        Assert.Equal(["C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
    }

    [Fact]
    public async Task ObservableCollection_ChangesReloadRowsAndClampPage()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var rows = new ObservableCollection<Row>(SequentialRows(15));
        var selectionChanges = new List<GridSelectionChange>();
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 10)
            .Add(x => x.SelectionChanged, EventCallback.Factory.Create<GridSelectionChange>(this, value => selectionChanges.Add(value))));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());
        await cut.Find("td[data-row='0'][data-col='0']").ClickAsync(new MouseEventArgs());
        Assert.Equal("Mostrando 11–15 de 15", cut.Find(".bsl-pagination__summary").TextContent);

        rows.Add(new Row(16, "Fila 16", 160));
        cut.WaitForAssertion(() => Assert.Equal("Mostrando 11–16 de 16", cut.Find(".bsl-pagination__summary").TextContent));
        Assert.Equal(6, cut.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Empty(cut.Instance.Selection.RowIndices);
        Assert.Empty(selectionChanges[^1].RowIndices);

        for (int i = rows.Count - 1; i >= 8; i--)
        {
            rows.RemoveAt(i);
        }

        cut.WaitForAssertion(() => Assert.Equal("Mostrando 1–8 de 8", cut.Find(".bsl-pagination__summary").TextContent));
        Assert.Equal(0, cut.Instance.Pagination.PageIndex);
        Assert.Equal(8, cut.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Equal("Fila 01", cut.Find("td[data-row='0'][data-col='1']").TextContent);
    }

    [Fact]
    public async Task RemoteProvider_LoadingThenReady_ShowsRowsAndSupportsPagination()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        Row[] page0 = [new Row(1, "Uno", 10), new Row(2, "Dos", 20)];
        Row[] page1 = [new Row(3, "Tres", 30)];

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 2)
            .Add(x => x.LoadingText, "Cargando pedidos…"));

        var table = cut.Find("table[role='grid']");
        Assert.Equal("true", table.GetAttribute("aria-busy"));
        Assert.Equal("Cargando pedidos…", cut.Find(".bsl-datagrid__message").TextContent);
        Assert.Empty(cut.FindAll("tr.bsl-datagrid__row"));

        DeferredCall initial = Assert.Single(provider.Calls);
        Assert.Equal(0, initial.Request.PageIndex);
        Assert.Equal(2, initial.Request.PageSize);
        Assert.Empty(initial.Request.SortDescriptors);
        Assert.False(initial.Token.IsCancellationRequested);

        initial.Complete(page0, totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("tr.bsl-datagrid__row").Count));

        Assert.False(cut.Find("table[role='grid']").HasAttribute("aria-busy"));
        Assert.Equal(["Uno", "Dos"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.Equal("Mostrando 1–2 de 3", cut.Find(".bsl-pagination__summary").TextContent);

        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());
        DeferredCall second = provider.Calls[^1];
        Assert.Equal(1, second.Request.PageIndex);
        Assert.Equal(2, second.Request.PageSize);

        second.Complete(page1, totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(["Tres"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));
        Assert.Equal("Mostrando 3–3 de 3", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.Equal(2, provider.Calls.Count);
    }

    [Fact]
    public async Task RemoteProvider_StaleResponseAfterPageChanges_IsIgnored()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        Row[] initialRows = [new Row(1, "Inicial", 1)];
        Row[] staleRows = [new Row(2, "Obsoleta", 2)];
        Row[] finalRows = [new Row(3, "Final", 3)];

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 1));

        provider.Calls[0].Complete(initialRows, totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(["Inicial"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());
        await cut.Find("button.bsl-pagination__page[aria-label='Página 3']").ClickAsync(new MouseEventArgs());

        Assert.Equal(3, provider.Calls.Count);
        Assert.Equal(1, provider.Calls[1].Request.PageIndex);
        Assert.Equal(2, provider.Calls[2].Request.PageIndex);
        Assert.True(provider.Calls[1].Token.IsCancellationRequested);
        Assert.False(provider.Calls[2].Token.IsCancellationRequested);

        provider.Calls[1].Complete(staleRows, totalCount: 10);
        provider.Calls[2].Complete(finalRows, totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(["Final"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));

        Assert.Equal(2, cut.Instance.Pagination.PageIndex);
        Assert.Equal("Mostrando 3–3 de 3", cut.Find(".bsl-pagination__summary").TextContent);
    }

    [Fact]
    public async Task RemoteProvider_ErrorKeepsPreviousRowsAndRetryRecovers()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        Row[] firstRows = [new Row(1, "Uno", 10)];

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 1)
            .Add(x => x.ErrorText, "Fallo de red"));

        provider.Calls[0].Complete(firstRows, totalCount: 2);
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("tr.bsl-datagrid__row")));

        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());
        provider.Calls[1].Fail(new InvalidOperationException("boom"));
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".bsl-datagrid__error")));

        Assert.Equal("Fallo de red", cut.Find(".bsl-datagrid__error-text").TextContent);
        Assert.Equal("Reintentar", cut.Find(".bsl-datagrid__retry").TextContent);
        Assert.Equal("alert", cut.Find(".bsl-datagrid__error").GetAttribute("role"));
        Assert.Equal(["Uno"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent));
        Assert.Empty(cut.FindAll(".bsl-datagrid__message"));

        await cut.Find(".bsl-datagrid__retry").ClickAsync(new MouseEventArgs());
        Assert.Equal(3, provider.Calls.Count);
        Assert.Equal(1, provider.Calls[2].Request.PageIndex);
        Assert.False(provider.Calls[2].Token.IsCancellationRequested);

        provider.Calls[2].Complete([new Row(2, "Dos", 20)], totalCount: 2);
        cut.WaitForAssertion(() => Assert.Equal(["Dos"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));
        Assert.Empty(cut.FindAll(".bsl-datagrid__error"));
        Assert.Equal("Mostrando 2–2 de 2", cut.Find(".bsl-pagination__summary").TextContent);
    }

    [Fact]
    public async Task RemoteProvider_InitialError_ShowsErrorWithoutMessageRow()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns()));

        provider.Calls[0].Fail(new InvalidOperationException("boom"));
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".bsl-datagrid__error")));

        Assert.Empty(cut.FindAll(".bsl-datagrid__message"));
        Assert.Empty(cut.FindAll("tr.bsl-datagrid__row"));
        Assert.Equal("No se pudieron cargar los datos.", cut.Find(".bsl-datagrid__error-text").TextContent);
        Assert.Equal("Reintentar", cut.Find(".bsl-datagrid__retry").TextContent);
    }

    [Fact]
    public async Task RemoteProvider_EmptyResult_ShowsEmptyText()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.EmptyText, "Nada por aquí"));

        provider.Calls[0].Complete([], totalCount: 0);
        cut.WaitForAssertion(() => Assert.Equal("Nada por aquí", cut.Find(".bsl-datagrid__message").TextContent));

        Assert.Equal("Mostrando 0–0 de 0", cut.Find(".bsl-pagination__summary").TextContent);
        Assert.False(cut.Find("table[role='grid']").HasAttribute("aria-busy"));
    }

    [Fact]
    public async Task RemoteProvider_UnknownTotal_HidesSummaryAndNumberedPages()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns()));

        provider.Calls[0].Complete([new Row(1, "Uno", 10)], totalCount: null);
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll("tr.bsl-datagrid__row")));

        Assert.Empty(cut.FindAll(".bsl-pagination__summary"));
        Assert.Empty(cut.FindAll(".bsl-pagination__page"));
        Assert.True(cut.Find("button[aria-label='Página siguiente']").HasAttribute("disabled"));
        Assert.Null(cut.Find("table[role='grid']").GetAttribute("aria-rowcount"));
    }

    [Fact]
    public async Task RemoteProvider_RefreshAsync_ReloadsCurrentPageAndSortAndClearsSelection()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        Row[] rows = [new Row(1, "B", 20), new Row(2, "A", 10), new Row(3, "C", 30)];
        var sorted = new List<IReadOnlyList<SortDescriptor>>();

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.Sorted, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value => sorted.Add(value))));

        provider.Calls[0].Complete(rows, totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("tr.bsl-datagrid__row").Count));

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());
        provider.Calls[1].Complete([new Row(2, "A", 10), new Row(1, "B", 20), new Row(3, "C", 30)], totalCount: 3);
        cut.WaitForAssertion(() => Assert.Equal(["A", "B", "C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], provider.Calls[1].Request.SortDescriptors);

        await cut.Find("td[data-row='1'][data-col='1']").ClickAsync(new MouseEventArgs());
        Assert.Equal([1], cut.Instance.Selection.RowIndices);

        Task refresh = cut.InvokeAsync(() => cut.Instance.RefreshAsync());
        Assert.Equal(3, provider.Calls.Count);
        Assert.Equal(0, provider.Calls[2].Request.PageIndex);
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], provider.Calls[2].Request.SortDescriptors);
        Assert.Empty(cut.Instance.Selection.RowIndices);

        provider.Calls[2].Complete([new Row(2, "A", 10), new Row(1, "B", 20), new Row(3, "C", 30)], totalCount: 3);
        await refresh;
        cut.WaitForAssertion(() => Assert.Equal(["A", "B", "C"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));
    }

    [Fact]
    public async Task RemoteProvider_SortRaisesSortingBeforeLoadAndSortedWithNewDescriptors()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        var events = new List<string>();
        IReadOnlyList<SortDescriptor>? sortingDescriptors = null;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.Sorting, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value =>
            {
                sortingDescriptors = value;
                events.Add("sorting:" + provider.Calls.Count);
            }))
            .Add(x => x.Sorted, EventCallback.Factory.Create<IReadOnlyList<SortDescriptor>>(this, value =>
            {
                events.Add("sorted:" + value.Count + ":" + provider.Calls.Count);
            })));

        provider.Calls[0].Complete([new Row(1, "B", 20), new Row(2, "A", 10)], totalCount: 2);
        cut.WaitForAssertion(() => Assert.Equal(2, cut.FindAll("tr.bsl-datagrid__row").Count));

        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], sortingDescriptors);
        Assert.Equal(["sorting:1", "sorted:1:2"], events);
        Assert.Equal(2, provider.Calls.Count);
        Assert.Equal(0, provider.Calls[1].Request.PageIndex);
        Assert.Equal([new SortDescriptor("name", SortDirection.Ascending)], provider.Calls[1].Request.SortDescriptors);

        provider.Calls[1].Complete([new Row(2, "A", 10), new Row(1, "B", 20)], totalCount: 2);
        cut.WaitForAssertion(() => Assert.Equal(["A", "B"], cut.FindAll("tbody td[data-col='1']").Select(td => td.TextContent)));
    }

    [Fact]
    public async Task Virtualization_FixedRowHeight_RendersWindowWithSpacers()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(100))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 100)
            .Add(x => x.RowHeight, 36)
            .Add(x => x.Overscan, 2));

        Assert.Equal(100, cut.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Empty(cut.FindAll(".bsl-datagrid__spacer"));
        Assert.Contains("bsl-datagrid__viewport--virtual", cut.Find(".bsl-datagrid__viewport").GetAttribute("class"));

        await cut.InvokeAsync(() => cut.Instance.OnViewportMetrics(360, 200));
        cut.WaitForAssertion(() => Assert.Equal(10, cut.FindAll("tr.bsl-datagrid__row").Count));

        Assert.Equal([8, 9, 10, 11, 12, 13, 14, 15, 16, 17], RenderedRowIndexes(cut));
        var spacers = cut.FindAll(".bsl-datagrid__spacer");
        Assert.Equal(2, spacers.Count);
        Assert.Contains("height: 288px", spacers[0].QuerySelector("td")!.GetAttribute("style"));
        Assert.Contains("height: 2952px", spacers[1].QuerySelector("td")!.GetAttribute("style"));
        Assert.Equal("true", spacers[0].GetAttribute("aria-hidden"));
        Assert.Equal("true", spacers[1].GetAttribute("aria-hidden"));
        Assert.Equal("Fila 09", cut.Find("td[data-row='8'][data-col='1']").TextContent);
    }

    [Fact]
    public async Task Virtualization_VariableRowHeights_UsesHeightIndexAndStyles()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(6))
            .Add(x => x.Columns, Columns())
            .Add(x => x.Virtualize, true)
            .Add(x => x.RowHeightSelector, (Func<Row, double>)(row => row.Id % 2 == 0 ? 40 : 60))
            .Add(x => x.Overscan, 0));

        Assert.Contains("bsl-datagrid__table--variable", cut.Find("table").GetAttribute("class"));

        await cut.InvokeAsync(() => cut.Instance.OnViewportMetrics(0, 150));
        cut.WaitForAssertion(() => Assert.Equal(3, cut.FindAll("tr.bsl-datagrid__row").Count));

        Assert.Equal([0, 1, 2], RenderedRowIndexes(cut));
        Assert.Equal("height: 60px", cut.Find("tr[data-row='0']").GetAttribute("style"));
        Assert.Equal("height: 40px", cut.Find("tr[data-row='1']").GetAttribute("style"));
        var spacers = cut.FindAll(".bsl-datagrid__spacer");
        Assert.Single(spacers);
        Assert.Contains("height: 140px", spacers[0].QuerySelector("td")!.GetAttribute("style"));
    }

    [Fact]
    public async Task Virtualization_DisabledOrUnmeasured_RendersAllRowsWithoutSpacers()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(30))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 30)
            .Add(x => x.Virtualize, false));

        await cut.InvokeAsync(() => cut.Instance.OnViewportMetrics(360, 200));

        Assert.Equal(30, cut.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Empty(cut.FindAll(".bsl-datagrid__spacer"));

        var unmeasured = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(30))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 30));

        await unmeasured.InvokeAsync(() => unmeasured.Instance.OnViewportMetrics(360, 0));
        Assert.Equal(30, unmeasured.FindAll("tr.bsl-datagrid__row").Count);
        Assert.Empty(unmeasured.FindAll(".bsl-datagrid__spacer"));
    }

    [Fact]
    public async Task Virtualization_KeyboardNavigation_OutsideWindowScrollsAndFocusesTarget()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SequentialRows(100))
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 100)
            .Add(x => x.RowHeight, 36)
            .Add(x => x.Overscan, 1));

        await cut.InvokeAsync(() => cut.Instance.OnViewportMetrics(0, 108));
        cut.WaitForAssertion(() => Assert.Equal(4, cut.FindAll("tr.bsl-datagrid__row").Count));
        Assert.Equal([0, 1, 2, 3], RenderedRowIndexes(cut));

        var visibleCell = cut.Find("td[data-row='2'][data-col='0']");
        await visibleCell.KeyDownAsync(new KeyboardEventArgs { Key = "PageDown" });
        cut.WaitForAssertion(() => Assert.Contains(5, RenderedRowIndexes(cut)));

        Assert.Equal(new GridCell(5, 0), cut.Instance.Selection.ActiveCell);
        Assert.Contains(5, RenderedRowIndexes(cut));
        Assert.Equal("0", cut.Find("td[data-row='5'][data-col='0']").GetAttribute("tabindex"));
        Assert.True(cut.FindAll(".bsl-datagrid__spacer").Count >= 1);
    }

    [Fact]
    public async Task Dispose_DetachesAndDisposesModuleWithoutErrors()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns()));

        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync();
    }

    private static EditableRow[] EditableRows() =>
    [
        new EditableRow { Id = 1, Name = "Uno", Amount = 10, Active = false, DueDate = new DateOnly(2026, 1, 15), Notes = "Nota 1" },
        new EditableRow { Id = 2, Name = "Dos", Amount = 20, Active = true, DueDate = new DateOnly(2026, 2, 20), Notes = "Nota 2" },
        new EditableRow { Id = 3, Name = "Tres", Amount = 30, Active = false, DueDate = new DateOnly(2026, 3, 25), Notes = "Nota 3" },
    ];

    private static GridColumn<EditableRow>[] EditableColumns(
        Func<object?, IReadOnlyList<string>>? nameValidator = null) =>
    [
        new GridColumn<EditableRow>
        {
            Key = "id",
            Header = "Id",
            TextSelector = row => row.Id.ToString(CultureInfo.InvariantCulture),
            SortKeySelector = row => row.Id,
        },
        new GridColumn<EditableRow>
        {
            Key = "name",
            Header = "Nombre",
            TextSelector = row => row.Name,
            SortKeySelector = row => row.Name,
            Editable = true,
            EditorKind = GridEditorKind.Text,
            EditValueSelector = row => row.Name,
            EditValueSetter = (row, value) => row.Name = value as string ?? string.Empty,
            EditValidator = nameValidator,
        },
        new GridColumn<EditableRow>
        {
            Key = "amount",
            Header = "Importe",
            TextSelector = row => row.Amount.ToString(CultureInfo.InvariantCulture),
            SortKeySelector = row => row.Amount,
            Editable = true,
            EditorKind = GridEditorKind.Number,
            EditValueType = typeof(int),
            EditValueSelector = row => row.Amount,
            EditValueSetter = (row, value) => row.Amount = Convert.ToInt32(value, CultureInfo.InvariantCulture),
        },
        new GridColumn<EditableRow>
        {
            Key = "active",
            Header = "Activo",
            TextSelector = row => row.Active ? "Sí" : "No",
            Editable = true,
            EditorKind = GridEditorKind.CheckBox,
            EditValueSelector = row => row.Active,
            EditValueSetter = (row, value) => row.Active = value is bool flag && flag,
        },
        new GridColumn<EditableRow>
        {
            Key = "due",
            Header = "Vence",
            TextSelector = row => row.DueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Editable = true,
            EditorKind = GridEditorKind.Date,
            EditValueType = typeof(DateOnly),
            EditValueSelector = row => row.DueDate,
            EditValueSetter = (row, value) => row.DueDate = value is DateOnly date ? date : default,
        },
        new GridColumn<EditableRow>
        {
            Key = "notes",
            Header = "Notas",
            TextSelector = row => row.Notes,
            Editable = true,
            EditorKind = GridEditorKind.Multiline,
            EditValueSelector = row => row.Notes,
            EditValueSetter = (row, value) => row.Notes = value as string ?? string.Empty,
        },
    ];

    [Fact]
    public async Task Editing_DisabledByDefault_RendersNoEditorsAndRejectsBeginEdit()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns()));

        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        await cut.Find("td[data-row='0'][data-col='1']").DoubleClickAsync(new MouseEventArgs());
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        Assert.Empty(cut.Instance.EditingCells);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1)));
    }

    [Fact]
    public async Task Editing_EnterStartsEditAndRecordsSnapshotAndRequestedEvent()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var requested = new List<DataGridCellEditRequestedEventArgs<EditableRow>>();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditRequested, EventCallback.Factory.Create<DataGridCellEditRequestedEventArgs<EditableRow>>(this, args => requested.Add(args))));

        await cut.Find("td[data-row='1'][data-col='1']").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        cut.WaitForAssertion(() => Assert.Single(cut.FindAll(".bsl-datagrid__editor")));

        var input = cut.Find("td[data-row='1'][data-col='1'] input.bsl-datagrid__editor");
        Assert.Equal("text", input.GetAttribute("type"));
        Assert.Equal("Dos", input.GetAttribute("value"));
        Assert.Equal("Nombre", input.GetAttribute("aria-label"));
        Assert.Contains("bsl-datagrid__cell--editing", cut.Find("td[data-row='1'][data-col='1']").GetAttribute("class"));

        var snapshot = Assert.Single(cut.Instance.EditingCells);
        Assert.Equal((1, 1), snapshot.Key);
        Assert.Equal(CellEditState.Editing, snapshot.Value.State);
        Assert.Equal("name", snapshot.Value.ColumnKey);
        Assert.Equal("Dos", snapshot.Value.CurrentValue);
        Assert.Same(rows[1], snapshot.Value.CurrentItem);

        var args = Assert.Single(requested);
        Assert.Equal(1, args.RowIndex);
        Assert.Equal(1, args.ColumnIndex);
        Assert.Equal("name", args.ColumnKey);
        Assert.Equal("Dos", args.CurrentValue);
        Assert.Equal(new GridCell(1, 1), cut.Instance.Selection.ActiveCell);
    }

    [Fact]
    public async Task Editing_CommitWithEnterAndEvents_UpdatesValueAndRestoresCellView()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var ending = new List<DataGridCellEditEndingEventArgs<EditableRow, object?>>();
        var ended = new List<DataGridCellEditEndedEventArgs<EditableRow, object?>>();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnding, EventCallback.Factory.Create<DataGridCellEditEndingEventArgs<EditableRow, object?>>(this, args => ending.Add(args)))
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input.bsl-datagrid__editor").InputAsync("Editado");
        await cut.Find("td[data-row='0'][data-col='1'] input.bsl-datagrid__editor").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal("Editado", rows[0].Name);
        Assert.Equal("Editado", cut.Find("td[data-row='0'][data-col='1']").TextContent);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        Assert.Empty(cut.Instance.EditingCells);
        Assert.NotNull(cut.Instance.Selection.ActiveCell);

        var endingArgs = Assert.Single(ending);
        Assert.Equal("Editado", endingArgs.Context.ProposedValue);
        Assert.Equal(CellEditState.Editing, endingArgs.Context.State);
        Assert.False(endingArgs.Cancel);

        var endedArgs = Assert.Single(ended);
        Assert.True(endedArgs.Committed);
        Assert.Equal(CellEditState.Committed, endedArgs.Context.State);
        Assert.Equal("Editado", endedArgs.Context.ProposedValue);
        Assert.Empty(endedArgs.Context.Errors);
    }

    [Fact]
    public async Task Editing_CancelWithEscape_DiscardsProposedValueAndRaisesCancelled()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var ended = new List<DataGridCellEditEndedEventArgs<EditableRow, object?>>();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Descartado");
        await cut.Find("td[data-row='0'][data-col='1'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Escape" });

        Assert.Equal("Uno", rows[0].Name);
        Assert.Equal("Uno", cut.Find("td[data-row='0'][data-col='1']").TextContent);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        var args = Assert.Single(ended);
        Assert.False(args.Committed);
        Assert.Equal(CellEditState.Cancelled, args.Context.State);
        Assert.Equal("Uno", args.Context.CurrentValue);
    }

    [Fact]
    public async Task Editing_EndingCancel_KeepsEditorOpenAndDoesNotMutate()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        int endingCalls = 0;
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnding, EventCallback.Factory.Create<DataGridCellEditEndingEventArgs<EditableRow, object?>>(this, args =>
            {
                endingCalls++;
                if (endingCalls == 1)
                {
                    Assert.Equal("Bloqueado", args.Context.ProposedValue);
                    args.Cancel = true;
                }
            })));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Bloqueado");
        await cut.Find("td[data-row='0'][data-col='1'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal("Uno", rows[0].Name);
        Assert.Single(cut.FindAll(".bsl-datagrid__editor"));
        Assert.Single(cut.Instance.EditingCells);
        Assert.Equal("Bloqueado", Assert.Single(cut.Instance.EditingCells).Value.ProposedValue);

        await cut.InvokeAsync(() => cut.Instance.CommitEditAsync());

        Assert.Equal("Bloqueado", rows[0].Name);
        Assert.Equal(2, endingCalls);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
    }

    [Fact]
    public async Task Editing_ValidationFailure_ShowsErrorStateAlertAndClearsOnRetry()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        ValidationRule<string> required = ValidationRules.Required("El nombre es obligatorio.");
        ValidationRule<string> minLength = ValidationRules.MinLength(3, "Mínimo 3 caracteres.");
        var ended = new List<DataGridCellEditEndedEventArgs<EditableRow, object?>>();
        GridColumn<EditableRow>[] columns = EditableColumns(value =>
        {
            string text = value as string ?? string.Empty;
            return new[] { required, minLength }
                .Where(rule => !rule.IsValid(text))
                .Select(rule => rule.Message)
                .ToArray();
        });
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, columns)
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("x");
        await cut.Find("td[data-row='0'][data-col='1'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal("Uno", rows[0].Name);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        var cell = cut.Find("td[data-row='0'][data-col='1']");
        Assert.Contains("bsl-datagrid__cell--error", cell.GetAttribute("class"));
        Assert.Equal("true", cell.GetAttribute("aria-invalid"));
        Assert.Contains("Mínimo 3 caracteres.", cell.GetAttribute("title"));
        var alert = cut.Find(".bsl-datagrid__validation");
        Assert.Equal("alert", alert.GetAttribute("role"));
        Assert.Equal("Mínimo 3 caracteres.", alert.TextContent);
        Assert.Equal(alert.GetAttribute("id"), cell.GetAttribute("aria-describedby"));

        var errorArgs = Assert.Single(ended);
        Assert.False(errorArgs.Committed);
        Assert.Equal(CellEditState.Error, errorArgs.Context.State);
        Assert.Single(errorArgs.Context.Errors);
        Assert.Equal("Mínimo 3 caracteres.", errorArgs.Context.Errors[0].Message);

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        Assert.DoesNotContain("bsl-datagrid__cell--error", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("class"));
        Assert.Empty(cut.FindAll(".bsl-datagrid__validation"));
        Assert.False(cut.Find("td[data-row='0'][data-col='1']").HasAttribute("aria-invalid"));
    }

    [Fact]
    public async Task Editing_NumericAndDateEditors_ParseValuesAndReportInvalidInput()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 2));
        var number = cut.Find("td[data-row='0'][data-col='2'] input");
        Assert.Equal("number", number.GetAttribute("type"));
        Assert.Equal("any", number.GetAttribute("step"));
        Assert.Equal("10", number.GetAttribute("value"));
        await number.InputAsync("no-es-numero");
        await number.KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        Assert.Equal(10, rows[0].Amount);
        Assert.NotNull(cut.Find(".bsl-datagrid__validation"));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 2));
        await cut.Find("td[data-row='0'][data-col='2'] input").InputAsync("42");
        await cut.Find("td[data-row='0'][data-col='2'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        Assert.Equal(42, rows[0].Amount);
        Assert.Equal("42", cut.Find("td[data-row='0'][data-col='2']").TextContent);

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 4));
        var dateInput = cut.Find("td[data-row='0'][data-col='4'] input");
        Assert.Equal("date", dateInput.GetAttribute("type"));
        Assert.Equal("2026-01-15", dateInput.GetAttribute("value"));
        await dateInput.InputAsync("2026-12-31");
        await dateInput.KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        Assert.Equal(new DateOnly(2026, 12, 31), rows[0].DueDate);
    }

    [Fact]
    public async Task Editing_CheckBoxAndMultilineEditors_CommitByToggleAndCtrlEnter()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 3));
        var checkbox = cut.Find("td[data-row='0'][data-col='3'] input");
        Assert.Equal("checkbox", checkbox.GetAttribute("type"));
        Assert.False(checkbox.HasAttribute("checked"));
        await checkbox.ChangeAsync(new ChangeEventArgs { Value = true });
        Assert.True(rows[0].Active);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 5));
        var textarea = cut.Find("td[data-row='0'][data-col='5'] textarea");
        Assert.Equal("1", textarea.GetAttribute("rows"));
        Assert.Equal("Nota 1", textarea.TextContent);
        await textarea.InputAsync("Línea 1");
        await textarea.KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });
        Assert.Single(cut.FindAll(".bsl-datagrid__editor"));
        await textarea.KeyDownAsync(new KeyboardEventArgs { Key = "Enter", CtrlKey = true });
        Assert.Equal("Línea 1", rows[0].Notes);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
    }

    [Fact]
    public async Task Editing_CustomFormatterParserAndEndingValue_AreApplied()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        string? proposed = null;
        GridColumn<EditableRow>[] columns = EditableColumns().ToArray();
        columns[1] = new GridColumn<EditableRow>
        {
            Key = "name",
            Header = "Nombre",
            TextSelector = row => row.Name,
            Editable = true,
            EditorKind = GridEditorKind.Text,
            EditValueSelector = row => row.Name,
            EditValueSetter = (row, value) => row.Name = value as string ?? string.Empty,
            EditValueFormatter = value => $"[{value}]",
            EditValueParser = text => (text ?? string.Empty).Trim('[', ']'),
            EditValidator = value => value is string name && name.Length > 0 ? [] : ["Requerido."],
        };
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, columns)
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnding, EventCallback.Factory.Create<DataGridCellEditEndingEventArgs<EditableRow, object?>>(this, args =>
            {
                proposed = args.Context.ProposedValue as string;
                args.Context.ProposedValue = "Modificado";
            })));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        Assert.Equal("[Uno]", cut.Find("td[data-row='0'][data-col='1'] input").GetAttribute("value"));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("[Editado]");
        await cut.Find("td[data-row='0'][data-col='1'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        Assert.Equal("Editado", proposed);
        Assert.Equal("Modificado", rows[0].Name);
        Assert.Equal("Modificado", cut.Find("td[data-row='0'][data-col='1']").TextContent);
        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
    }

    [Fact]
    public async Task Editing_CustomParserException_ReportsValidationError()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        bool setterCalled = false;
        GridColumn<EditableRow>[] columns = EditableColumns().ToArray();
        columns[1] = new GridColumn<EditableRow>
        {
            Key = "name",
            Header = "Nombre",
            TextSelector = row => row.Name,
            Editable = true,
            EditorKind = GridEditorKind.Text,
            EditValueSelector = row => row.Name,
            EditValueSetter = (row, value) =>
            {
                setterCalled = true;
                row.Name = value as string ?? string.Empty;
            },
            EditValueParser = _ => throw new FormatException("Formato personalizado inválido."),
        };
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, columns)
            .Add(x => x.EditMode, GridEditMode.Cell));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("valor");
        await cut.Find("td[data-row='0'][data-col='1'] input").KeyDownAsync(new KeyboardEventArgs { Key = "Enter" });

        Assert.False(setterCalled);
        Assert.Equal("Uno", rows[0].Name);
        Assert.Equal("Formato personalizado inválido.", cut.Find(".bsl-datagrid__validation").TextContent);
        Assert.Equal("true", cut.Find("td[data-row='0'][data-col='1']").GetAttribute("aria-invalid"));
    }

    [Fact]
    public async Task Editing_AutoCommitOnFocusLost_BlurOrCellChangeCommitsOrCancels()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var ended = new List<DataGridCellEditEndedEventArgs<EditableRow, object?>>();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Por foco");
        await cut.Find("td[data-row='0'][data-col='1'] input").BlurAsync(new FocusEventArgs());
        Assert.Equal("Por foco", rows[0].Name);
        Assert.Single(ended);
        Assert.True(ended[0].Committed);

        var noCommitCut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.AutoCommitOnFocusLost, false)
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await noCommitCut.InvokeAsync(() => noCommitCut.Instance.BeginEditAsync(0, 1));
        await noCommitCut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Sin foco");
        await noCommitCut.Find("td[data-row='0'][data-col='1'] input").BlurAsync(new FocusEventArgs());
        Assert.Equal("Por foco", rows[0].Name);
        Assert.Single(noCommitCut.FindAll(".bsl-datagrid__editor"));

        await noCommitCut.Find("td[data-row='2'][data-col='1']").ClickAsync(new MouseEventArgs());
        Assert.Equal("Por foco", rows[0].Name);
        Assert.Empty(noCommitCut.FindAll(".bsl-datagrid__editor"));
        Assert.Equal(CellEditState.Cancelled, ended[^1].Context.State);
        Assert.False(ended[^1].Committed);
    }

    [Fact]
    public async Task Editing_PageChangeAndSort_DiscardActiveEdit()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = Enumerable.Range(1, 12)
            .Select(index => new EditableRow
            {
                Id = index,
                Name = $"Fila {index:00}",
                Amount = index * 10,
                Active = index % 2 == 0,
                DueDate = new DateOnly(2026, 1, 1),
                Notes = $"Nota {index}",
            })
            .ToArray();
        var ended = new List<DataGridCellEditEndedEventArgs<EditableRow, object?>>();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns((Func<object?, IReadOnlyList<string>>?)null))
            .Add(x => x.EditMode, GridEditMode.Cell)
            .Add(x => x.PageSize, 10)
            .Add(x => x.CellEditEnded, EventCallback.Factory.Create<DataGridCellEditEndedEventArgs<EditableRow, object?>>(this, args => ended.Add(args))));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Pendiente");
        await cut.Find("button.bsl-pagination__page[aria-label='Página 2']").ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        Assert.Equal("Fila 01", rows[0].Name);
        Assert.Equal(CellEditState.Cancelled, ended[^1].Context.State);
        Assert.Equal("11", cut.Find("td[data-row='0'][data-col='0']").TextContent);

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Pendiente 2");
        await cut.FindAll("button.bsl-datagrid__sort")[1].ClickAsync(new MouseEventArgs());

        Assert.Empty(cut.FindAll(".bsl-datagrid__editor"));
        Assert.Equal("Fila 11", rows[10].Name);
        Assert.Equal(CellEditState.Cancelled, ended[^1].Context.State);
    }

    [Fact]
    public async Task Editing_BeginEditValidation_ThrowsForInvalidTarget()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        EditableRow[] rows = EditableRows();
        var cut = context.Render<DataGrid<EditableRow>>(p => p
            .Add(x => x.ItemsSource, rows)
            .Add(x => x.Columns, EditableColumns())
            .Add(x => x.EditMode, GridEditMode.Cell));

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 0)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => cut.InvokeAsync(() => cut.Instance.BeginEditAsync(-1, 1)));
        await Assert.ThrowsAsync<ArgumentOutOfRangeException>(
            () => cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 99)));

        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(0, 1));
        await cut.Find("td[data-row='0'][data-col='1'] input").InputAsync("Cambio");
        await cut.InvokeAsync(() => cut.Instance.BeginEditAsync(1, 1));

        Assert.Equal("Cambio", rows[0].Name);
        Assert.Equal("Dos", cut.Find("td[data-row='1'][data-col='1'] input").GetAttribute("value"));
        var snapshot = Assert.Single(cut.Instance.EditingCells);
        Assert.Equal((1, 1), snapshot.Key);
    }

    [Fact]
    public void Filter_InMemorySource_AppliesColumnFiltersBeforePaging()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.PageSize, 2)
            .Add(x => x.FilterDescriptors, new[]
            {
                new FilterDescriptor("name", FilterOperator.Contains, "a"),
                new FilterDescriptor("amount", FilterOperator.GreaterThan, 15),
            }));

        Assert.Equal(["A"], ColumnTexts(cut, 1));
        Assert.Equal("Mostrando 1–1 de 1", cut.Find(".bsl-pagination__summary").TextContent);
    }

    [Fact]
    public void Filter_GlobalDescriptor_MatchesAcrossProperties()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.FilterDescriptors, new[]
            {
                new FilterDescriptor("*", FilterOperator.Contains, "b"),
            }));

        Assert.Equal(["B"], ColumnTexts(cut, 1));
        Assert.Equal("Mostrando 1–1 de 1", cut.Find(".bsl-pagination__summary").TextContent);
    }

    [Fact]
    public void Filter_InvalidDescriptors_Throw()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;

        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.FilterDescriptors, new[]
            {
                new FilterDescriptor("name", FilterOperator.Contains, "a"),
                new FilterDescriptor("name", FilterOperator.Equals, "A"),
            })));

        Assert.Throws<ArgumentException>(() => context.Render<DataGrid<Row>>(p => p
            .Add(x => x.ItemsSource, SampleRows)
            .Add(x => x.Columns, Columns())
            .Add(x => x.FilterDescriptors, new FilterDescriptor[] { null! })));
    }

    [Fact]
    public void Filter_RemoteProvider_ForwardsDescriptorsAndUpdatesWhenChanged()
    {
        using var context = new BunitContext();
        context.JSInterop.Mode = JSRuntimeMode.Loose;
        var provider = new DeferredProvider();
        FilterDescriptor first = new("name", FilterOperator.Contains, "a");
        FilterDescriptor second = new("*", FilterOperator.StartsWith, "z");

        var cut = context.Render<DataGrid<Row>>(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.FilterDescriptors, new[] { first }));

        DeferredCall initial = Assert.Single(provider.Calls);
        Assert.Equal([first], initial.Request.FilterDescriptors);
        initial.Complete([new Row(2, "A", 20)], totalCount: 1);
        cut.WaitForAssertion(() => Assert.Equal(["A"], ColumnTexts(cut, 1)));

        cut.Render(p => p
            .Add(x => x.DataProvider, provider)
            .Add(x => x.Columns, Columns())
            .Add(x => x.FilterDescriptors, new[] { second }));
        cut.WaitForAssertion(() => Assert.Equal(2, provider.Calls.Count));
        DeferredCall updated = provider.Calls[^1];
        Assert.Equal([second], updated.Request.FilterDescriptors);
        Assert.Equal(0, updated.Request.PageIndex);
    }

    public sealed record Row(int Id, string Name, int Amount);

    private sealed class EditableRow
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int Amount { get; set; }

        public bool Active { get; set; }

        public DateOnly DueDate { get; set; }

        public string Notes { get; set; } = string.Empty;
    }

    private sealed class DeferredProvider : IGridDataProvider<Row>
    {
        private readonly object _gate = new();
        private readonly List<DeferredCall> _calls = [];

        public IReadOnlyList<DeferredCall> Calls
        {
            get
            {
                lock (_gate)
                {
                    return _calls.ToArray();
                }
            }
        }

        public ValueTask<GridDataResult<Row>> GetPageAsync(
            GridDataRequest request,
            CancellationToken cancellationToken = default)
        {
            var call = new DeferredCall(request, cancellationToken);
            cancellationToken.Register(() => call.Completion.TrySetCanceled(cancellationToken));
            lock (_gate)
            {
                _calls.Add(call);
            }

            return new ValueTask<GridDataResult<Row>>(call.Completion.Task);
        }
    }

    private sealed class DeferredCall(GridDataRequest request, CancellationToken token)
    {
        public GridDataRequest Request { get; } = request;

        public CancellationToken Token { get; } = token;

        public TaskCompletionSource<GridDataResult<Row>> Completion { get; } =
            new(TaskCreationOptions.RunContinuationsAsynchronously);

        public void Complete(IReadOnlyList<Row> items, int? totalCount)
        {
            Completion.TrySetResult(new GridDataResult<Row>
            {
                Items = items,
                TotalCount = totalCount,
            });
        }

        public void Fail(Exception exception)
        {
            Completion.TrySetException(exception);
        }
    }
}
