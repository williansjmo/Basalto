using Basalto.Core.Selection;

namespace Basalto.Core.Tests.Selection;

public sealed class GridKeyboardNavigatorTests
{
    private static GridNavigationResult Move(
        GridCell current,
        GridKey key,
        int rows = 5,
        int columns = 4,
        int pageRows = 2,
        GridNavigationModifiers modifiers = GridNavigationModifiers.None) =>
        GridKeyboardNavigator.Move(current, key, rows, columns, pageRows, modifiers);

    [Fact]
    public void ArrowKeys_MoveOneCellAndClampAtEdges()
    {
        var origin = new GridCell(2, 1);

        Assert.Equal(new GridCell(1, 1), Move(origin, GridKey.Up).Target);
        Assert.Equal(new GridCell(3, 1), Move(origin, GridKey.Down).Target);
        Assert.Equal(new GridCell(2, 0), Move(origin, GridKey.Left).Target);
        Assert.Equal(new GridCell(2, 2), Move(origin, GridKey.Right).Target);

        Assert.Equal(new GridCell(0, 1), Move(new GridCell(0, 1), GridKey.Up).Target);
        Assert.Equal(new GridCell(4, 1), Move(new GridCell(4, 1), GridKey.Down).Target);
        Assert.Equal(new GridCell(2, 0), Move(new GridCell(2, 0), GridKey.Left).Target);
        Assert.Equal(new GridCell(2, 3), Move(new GridCell(2, 3), GridKey.Right).Target);
    }

    [Fact]
    public void ArrowKeys_WithoutShift_ReturnReplaceIntentAndHandled()
    {
        GridNavigationResult result = Move(new GridCell(2, 1), GridKey.Right);

        Assert.True(result.Handled);
        Assert.Equal(SelectionIntent.Replace, result.SelectionIntent);
    }

    [Fact]
    public void ShiftArrowKeys_ReturnExtendIntent()
    {
        var origin = new GridCell(2, 1);

        foreach (GridKey key in new[] { GridKey.Up, GridKey.Down, GridKey.Left, GridKey.Right, GridKey.PageUp, GridKey.PageDown })
        {
            GridNavigationResult result = Move(origin, key, modifiers: GridNavigationModifiers.Shift);

            Assert.Equal(SelectionIntent.Extend, result.SelectionIntent);
            Assert.True(result.Handled);
        }
    }

    [Fact]
    public void HomeAndEnd_MoveWithinCurrentRow()
    {
        var origin = new GridCell(2, 2);

        GridNavigationResult home = Move(origin, GridKey.Home);
        GridNavigationResult end = Move(origin, GridKey.End);

        Assert.Equal(new GridCell(2, 0), home.Target);
        Assert.Equal(SelectionIntent.Replace, home.SelectionIntent);
        Assert.Equal(new GridCell(2, 3), end.Target);
        Assert.Equal(SelectionIntent.Replace, end.SelectionIntent);
    }

    [Fact]
    public void ControlHomeAndEnd_MoveToGridExtremes()
    {
        var origin = new GridCell(2, 2);

        GridNavigationResult home = Move(origin, GridKey.Home, modifiers: GridNavigationModifiers.Control);
        GridNavigationResult end = Move(origin, GridKey.End, modifiers: GridNavigationModifiers.Control);

        Assert.Equal(new GridCell(0, 0), home.Target);
        Assert.Equal(SelectionIntent.Replace, home.SelectionIntent);
        Assert.Equal(new GridCell(4, 3), end.Target);
        Assert.Equal(SelectionIntent.Replace, end.SelectionIntent);
    }

    [Fact]
    public void ControlShiftHomeAndEnd_ExtendToGridExtremes()
    {
        var origin = new GridCell(2, 2);
        GridNavigationModifiers modifiers = GridNavigationModifiers.Control | GridNavigationModifiers.Shift;

        GridNavigationResult home = Move(origin, GridKey.Home, modifiers: modifiers);
        GridNavigationResult end = Move(origin, GridKey.End, modifiers: modifiers);

        Assert.Equal(new GridCell(0, 0), home.Target);
        Assert.Equal(SelectionIntent.Extend, home.SelectionIntent);
        Assert.Equal(new GridCell(4, 3), end.Target);
        Assert.Equal(SelectionIntent.Extend, end.SelectionIntent);
    }

    [Fact]
    public void ControlAlone_DoesNotChangeArrowSemantics()
    {
        var origin = new GridCell(2, 2);

        GridNavigationResult result = Move(origin, GridKey.Left, modifiers: GridNavigationModifiers.Control);

        Assert.Equal(new GridCell(2, 1), result.Target);
        Assert.Equal(SelectionIntent.Replace, result.SelectionIntent);
        Assert.True(result.Handled);
    }

    [Fact]
    public void PageUpAndPageDown_MoveByPageRowsAndClamp()
    {
        Assert.Equal(new GridCell(3, 1), Move(new GridCell(5, 1), GridKey.PageUp, rows: 10, pageRows: 2).Target);
        Assert.Equal(new GridCell(0, 1), Move(new GridCell(1, 1), GridKey.PageUp, rows: 10, pageRows: 2).Target);
        Assert.Equal(new GridCell(7, 1), Move(new GridCell(5, 1), GridKey.PageDown, rows: 10, pageRows: 2).Target);
        Assert.Equal(new GridCell(9, 1), Move(new GridCell(8, 1), GridKey.PageDown, rows: 10, pageRows: 2).Target);
        Assert.Equal(new GridCell(4, 1), Move(new GridCell(0, 1), GridKey.PageDown, rows: 5, pageRows: 10).Target);
        Assert.Equal(new GridCell(0, 1), Move(new GridCell(4, 1), GridKey.PageUp, rows: 5, pageRows: 10).Target);
    }

    [Fact]
    public void Tab_MovesInRowMajorOrder()
    {
        GridNavigationResult result = Move(new GridCell(1, 1), GridKey.Tab, rows: 3, columns: 3);

        Assert.Equal(new GridCell(1, 2), result.Target);
        Assert.Equal(SelectionIntent.Replace, result.SelectionIntent);
        Assert.True(result.Handled);

        Assert.Equal(new GridCell(2, 0), Move(new GridCell(1, 2), GridKey.Tab, rows: 3, columns: 3).Target);
        Assert.Equal(new GridCell(1, 0), Move(new GridCell(0, 2), GridKey.Tab, rows: 3, columns: 3).Target);
    }

    [Fact]
    public void Tab_AtLastCell_IsNotHandledAndTargetStaysAtLastCell()
    {
        GridNavigationResult result = Move(new GridCell(2, 2), GridKey.Tab, rows: 3, columns: 3);

        Assert.False(result.Handled);
        Assert.Equal(new GridCell(2, 2), result.Target);
        Assert.Equal(SelectionIntent.Replace, result.SelectionIntent);
    }

    [Fact]
    public void ShiftTab_MovesBackwardsInRowMajorOrder()
    {
        GridNavigationResult result = Move(new GridCell(1, 0), GridKey.Tab, rows: 3, columns: 3, modifiers: GridNavigationModifiers.Shift);

        Assert.Equal(new GridCell(0, 2), result.Target);
        Assert.Equal(SelectionIntent.Replace, result.SelectionIntent);
        Assert.True(result.Handled);

        Assert.Equal(new GridCell(1, 0), Move(new GridCell(1, 1), GridKey.Tab, rows: 3, columns: 3, modifiers: GridNavigationModifiers.Shift).Target);

        GridNavigationResult atStart = Move(new GridCell(0, 0), GridKey.Tab, rows: 3, columns: 3, modifiers: GridNavigationModifiers.Shift);
        Assert.False(atStart.Handled);
        Assert.Equal(new GridCell(0, 0), atStart.Target);
        Assert.Equal(SelectionIntent.Replace, atStart.SelectionIntent);
    }

    [Fact]
    public void Tab_ShiftDoesNotExtendSelection()
    {
        GridNavigationResult forward = Move(new GridCell(0, 0), GridKey.Tab, modifiers: GridNavigationModifiers.Shift | GridNavigationModifiers.Control);
        Assert.Equal(SelectionIntent.Replace, forward.SelectionIntent);
    }

    [Fact]
    public void EmptyGrid_ReturnsNoTargetAndNotHandled()
    {
        GridNavigationResult noRows = Move(new GridCell(0, 0), GridKey.Down, rows: 0, columns: 4);
        GridNavigationResult noColumns = Move(new GridCell(0, 0), GridKey.Right, rows: 5, columns: 0);

        Assert.Null(noRows.Target);
        Assert.False(noRows.Handled);
        Assert.Equal(SelectionIntent.Replace, noRows.SelectionIntent);
        Assert.Null(noColumns.Target);
        Assert.False(noColumns.Handled);
        Assert.Equal(SelectionIntent.Replace, noColumns.SelectionIntent);
    }

    [Fact]
    public void CurrentCellBeyondBounds_IsClamped()
    {
        Assert.Equal(new GridCell(2, 2), Move(new GridCell(9, 9), GridKey.Down, rows: 3, columns: 3).Target);
        Assert.Equal(new GridCell(1, 2), Move(new GridCell(9, 9), GridKey.Up, rows: 3, columns: 3).Target);
        Assert.Equal(new GridCell(2, 1), Move(new GridCell(9, 9), GridKey.Left, rows: 3, columns: 3).Target);
    }

    [Fact]
    public void InvalidArguments_ThrowWithParameterNames()
    {
        Assert.Equal("current", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(-1, 0), GridKey.Down)).ParamName);
        Assert.Equal("current", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, -1), GridKey.Down)).ParamName);
        Assert.Equal("rowCount", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, 0), GridKey.Down, rows: -1)).ParamName);
        Assert.Equal("columnCount", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, 0), GridKey.Down, columns: -1)).ParamName);
        Assert.Equal("pageRowCount", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, 0), GridKey.Down, pageRows: 0)).ParamName);
        Assert.Equal("key", Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, 0), (GridKey)99)).ParamName);
        Assert.Equal(
            "modifiers",
            Assert.Throws<ArgumentOutOfRangeException>(() => Move(new GridCell(0, 0), GridKey.Down, modifiers: (GridNavigationModifiers)4)).ParamName);
    }

    [Fact]
    public void Result_IsValueEquatable()
    {
        var first = new GridNavigationResult(new GridCell(1, 2), SelectionIntent.Extend, true);
        var second = new GridNavigationResult(new GridCell(1, 2), SelectionIntent.Extend, true);
        var different = new GridNavigationResult(new GridCell(1, 2), SelectionIntent.Replace, true);

        Assert.Equal(first, second);
        Assert.NotEqual(first, different);
        Assert.Equal(new GridCell(1, 2), new GridCell(1, 2));
    }
}
