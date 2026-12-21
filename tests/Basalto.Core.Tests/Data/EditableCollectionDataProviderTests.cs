using Basalto.Core.Data;
using Basalto.Core.Validation;

namespace Basalto.Core.Tests.Data;

public sealed class Person
{
    public string? Name { get; set; }
    public int Age { get; set; }
    public decimal Salary { get; set; }
    public bool IsActive { get; set; }
}

public sealed class EditableCollectionDataProviderTests
{
    [Fact]
    public void Constructor_ThrowsWhenItemsIsNull()
    {
        Assert.Throws<ArgumentNullException>(() => new EditableCollectionDataProvider<Person>(null!));
    }

    [Fact]
    public void Count_ReturnsNumberOfItems()
    {
        var items = new List<Person> { new() { Name = "Ana" }, new() { Name = "Luis" } };
        var provider = new EditableCollectionDataProvider<Person>(items);
        Assert.Equal(2, provider.Count);
    }

    [Fact]
    public async Task GetPageAsync_ReturnsPagedItems()
    {
        var items = Enumerable.Range(1, 25).Select(i => new Person { Name = $"Person {i}", Age = i }).ToList();
        var provider = new EditableCollectionDataProvider<Person>(items);

        var result = await provider.GetPageAsync(new GridDataRequest { PageIndex = 1, PageSize = 10 });

        Assert.Equal(10, result.Items.Count);
        Assert.Equal(25, result.TotalCount);
        Assert.Equal("Person 11", result.Items[0].Name);
        Assert.Equal("Person 20", result.Items[9].Name);
    }

    [Fact]
    public async Task GetPageAsync_PageBeyondItems_ReturnsEmpty()
    {
        var items = new List<Person> { new() { Name = "Ana" } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var result = await provider.GetPageAsync(new GridDataRequest { PageIndex = 5, PageSize = 10 });

        Assert.Empty(result.Items);
        Assert.Equal(1, result.TotalCount);
    }

    [Fact]
    public void SetCellValue_UpdatesItemProperty()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        provider.SetCellValue(0, nameof(Person.Age), 31);

        Assert.Equal(31, provider.GetItem(0).Age);
    }

    [Fact]
    public void SetCellValue_ThrowsWhenRowIndexOutOfRange()
    {
        var items = new List<Person> { new() { Name = "Ana" } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        Assert.Throws<ArgumentOutOfRangeException>(() => provider.SetCellValue(5, nameof(Person.Name), "Luis"));
    }

    [Fact]
    public void SetCellValue_ThrowsWhenColumnKeyIsEmpty()
    {
        var items = new List<Person> { new() { Name = "Ana" } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        Assert.Throws<ArgumentException>(() => provider.SetCellValue(0, "", "Luis"));
    }

    [Fact]
    public void SetCellValue_ThrowsWhenPropertyDoesNotExist()
    {
        var items = new List<Person> { new() { Name = "Ana" } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        Assert.Throws<ArgumentException>(() => provider.SetCellValue(0, "NonExistent", "Luis"));
    }

    [Fact]
    public void GetCellValue_ReturnsEditedValue()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        provider.SetCellValue(0, nameof(Person.Name), "Luis");

        Assert.Equal("Luis", provider.GetCellValue(0, nameof(Person.Name)));
    }

    [Fact]
    public void GetCellValue_ReturnsOriginalValueWhenNoEdit()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        Assert.Equal("Ana", provider.GetCellValue(0, nameof(Person.Name)));
    }

    [Fact]
    public void ClearEdits_RestoresOriginalValues()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        provider.SetCellValue(0, nameof(Person.Name), "Luis");
        provider.ClearEdits();

        Assert.Equal("Ana", provider.GetCellValue(0, nameof(Person.Name)));
    }

    [Fact]
    public void Edits_ReturnsAllAppliedEdits()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 }, new() { Name = "Luis", Age = 25 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        provider.SetCellValue(0, nameof(Person.Name), "Ana Updated");
        provider.SetCellValue(1, nameof(Person.Age), 99);

        Assert.Equal(2, provider.Edits.Count);
        Assert.Equal("Ana Updated", provider.Edits[(0, nameof(Person.Name))]);
        Assert.Equal(99, provider.Edits[(1, nameof(Person.Age))]);
    }

    #region IGridDataEditor tests

    [Fact]
    public void BeginEdit_ReturnsEditingContext()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var context = provider.BeginEdit(new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Name),
            CurrentItem = items[0],
            CurrentValue = "Ana",
        });

        Assert.Equal(CellEditState.Editing, context.State);
        Assert.Equal("Ana", context.CurrentValue);
        Assert.Equal("Ana", context.ProposedValue);
        Assert.Empty(context.Errors);
    }

    [Fact]
    public void CommitEdit_UpdatesValueAndReturnsCommitted()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var context = provider.BeginEdit(new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Name),
            CurrentItem = items[0],
            CurrentValue = "Ana",
        });
        context.ProposedValue = "Luis";

        var result = provider.CommitEdit(context);

        Assert.Equal(CellEditResult.Committed, result);
        Assert.Equal("Luis", items[0].Name);
    }

    [Fact]
    public void CommitEdit_WithValidationError_ReturnsValidationError()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var context = provider.BeginEdit(new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Age),
            CurrentItem = items[0],
            CurrentValue = 30,
        });
        context.ProposedValue = "not-a-number";

        var result = provider.CommitEdit(context);

        Assert.Equal(CellEditResult.ValidationError, result);
        Assert.Equal(30, items[0].Age); // Value unchanged
    }

    [Fact]
    public void CancelEdit_ReturnsCancelledContext()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var context = provider.BeginEdit(new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Name),
            CurrentItem = items[0],
            CurrentValue = "Ana",
            ProposedValue = "Luis",
        });

        var cancelled = provider.CancelEdit(context);

        Assert.Equal(CellEditState.Cancelled, cancelled.State);
        Assert.Equal("Ana", cancelled.ProposedValue);
        Assert.Equal("Ana", items[0].Name); // Item unchanged
    }

    [Fact]
    public void Validate_ReturnsErrorWhenValueTypeMismatch()
    {
        var items = new List<Person> { new() { Name = "Ana", Age = 30 } };
        var provider = new EditableCollectionDataProvider<Person>(items);

        var context = new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Age),
            CurrentItem = items[0],
            CurrentValue = 30,
            ProposedValue = "not-a-number",
        };

        var errors = provider.Validate(context);

        Assert.Single(errors);
        Assert.Contains("cannot be converted", errors[0].Message, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BeginEdit_ThrowsWhenContextIsNull()
    {
        var provider = new EditableCollectionDataProvider<Person>(new List<Person>());

        Assert.Throws<ArgumentNullException>(() => provider.BeginEdit(null!));
    }

    [Fact]
    public void BeginEdit_ThrowsWhenCurrentItemIsNull()
    {
        var provider = new EditableCollectionDataProvider<Person>(new List<Person>());

        Assert.Throws<ArgumentNullException>(() => provider.BeginEdit(new DataGridCellEditContext<Person, object?>
        {
            RowIndex = 0,
            ColumnIndex = 0,
            ColumnKey = nameof(Person.Name),
            CurrentItem = null!,
            CurrentValue = null,
        }));
    }

    #endregion
}
