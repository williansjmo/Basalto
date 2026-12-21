using Basalto.Core.Selection;

namespace Basalto.Core.Tests.Selection;

public sealed class SelectionModelTests
{
    [Fact]
    public void Constructor_Defaults_ToSingleModeWithNoItemsOrState()
    {
        var model = new SelectionModel();

        Assert.Equal(SelectionMode.Single, model.Mode);
        Assert.Equal(0, model.ItemCount);
        Assert.Equal(0, model.SelectedCount);
        Assert.False(model.HasSelection);
        Assert.Empty(model.SelectedIndices);
        Assert.Null(model.ActiveIndex);
        Assert.Null(model.AnchorIndex);
        Assert.False(model.IsSelected(0));
    }

    [Fact]
    public void Constructor_InvalidArguments_Throw()
    {
        Assert.Equal("mode", Assert.Throws<ArgumentOutOfRangeException>(() => new SelectionModel((SelectionMode)99)).ParamName);
        Assert.Equal("itemCount", Assert.Throws<ArgumentOutOfRangeException>(() => new SelectionModel(itemCount: -1)).ParamName);
    }

    [Fact]
    public void Apply_InvalidIntentOrIndex_Throws()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 3);

        Assert.Equal(
            "intent",
            Assert.Throws<ArgumentOutOfRangeException>(() => model.Apply(0, (SelectionIntent)99)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => model.Apply(-1, SelectionIntent.Replace)).ParamName);
        Assert.Equal(
            "index",
            Assert.Throws<ArgumentOutOfRangeException>(() => model.Apply(3, SelectionIntent.Replace)).ParamName);
        Assert.False(model.HasSelection);
        Assert.Null(model.ActiveIndex);
    }

    [Fact]
    public void SingleMode_EveryIntentSelectsOnlyTarget()
    {
        var model = new SelectionModel(SelectionMode.Single, 5);

        model.Apply(1, SelectionIntent.Replace);
        Assert.Equal(new[] { 1 }, model.SelectedIndices);
        Assert.Equal(1, model.ActiveIndex);
        Assert.Equal(1, model.AnchorIndex);
        Assert.True(model.IsSelected(1));

        model.Apply(2, SelectionIntent.Toggle);
        Assert.Equal(new[] { 2 }, model.SelectedIndices);
        Assert.Equal(2, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);

        model.Apply(4, SelectionIntent.Extend);
        Assert.Equal(new[] { 4 }, model.SelectedIndices);
        Assert.Equal(4, model.ActiveIndex);
        Assert.Equal(4, model.AnchorIndex);
        Assert.False(model.IsSelected(2));
    }

    [Fact]
    public void NoneMode_TracksActiveAndAnchorWithoutSelecting()
    {
        var model = new SelectionModel(SelectionMode.None, 3);
        var changes = new List<(int? Active, int? Anchor, int Selected)>();
        model.SelectionChanged += (_, args) =>
            changes.Add((args.ActiveIndex, args.AnchorIndex, args.SelectedCount));

        model.Apply(2, SelectionIntent.Replace);

        Assert.False(model.HasSelection);
        Assert.Empty(model.SelectedIndices);
        Assert.Equal(2, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);
        Assert.Equal(new (int? Active, int? Anchor, int Selected)[] { (2, 2, 0) }, changes);

        model.Apply(1, SelectionIntent.Toggle);
        model.Apply(0, SelectionIntent.Extend);
        model.SelectAll();

        Assert.False(model.HasSelection);
        Assert.Equal(0, model.ActiveIndex);
        Assert.Equal(0, model.AnchorIndex);
    }

    [Fact]
    public void MultipleMode_ReplaceClearsPreviousSelection()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        model.Apply(1, SelectionIntent.Replace);
        model.Apply(3, SelectionIntent.Toggle);

        model.Apply(4, SelectionIntent.Replace);

        Assert.Equal(new[] { 4 }, model.SelectedIndices);
        Assert.Equal(4, model.ActiveIndex);
        Assert.Equal(4, model.AnchorIndex);
    }

    [Fact]
    public void MultipleMode_ToggleAddsRemovesAndResetsAnchor()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);

        model.Apply(1, SelectionIntent.Toggle);
        model.Apply(3, SelectionIntent.Toggle);

        Assert.Equal(new[] { 1, 3 }, model.SelectedIndices);
        Assert.Equal(3, model.ActiveIndex);
        Assert.Equal(3, model.AnchorIndex);

        model.Apply(1, SelectionIntent.Toggle);

        Assert.Equal(new[] { 3 }, model.SelectedIndices);
        Assert.Equal(1, model.ActiveIndex);
        Assert.Equal(1, model.AnchorIndex);
        Assert.False(model.IsSelected(1));

        model.Apply(3, SelectionIntent.Extend);

        Assert.Equal(new[] { 1, 2, 3 }, model.SelectedIndices);
        Assert.Equal(3, model.ActiveIndex);
        Assert.Equal(1, model.AnchorIndex);
    }

    [Fact]
    public void MultipleMode_ExtendSelectsInclusiveRangeFromAnchorAndKeepsAnchorFixed()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);

        model.Apply(2, SelectionIntent.Extend);

        Assert.Equal(new[] { 2 }, model.SelectedIndices);
        Assert.Equal(2, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);

        model.Apply(0, SelectionIntent.Extend);

        Assert.Equal(new[] { 0, 1, 2 }, model.SelectedIndices);
        Assert.Equal(0, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);

        model.Apply(3, SelectionIntent.Extend);

        Assert.Equal(new[] { 2, 3 }, model.SelectedIndices);
        Assert.Equal(3, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);

        model.Apply(1, SelectionIntent.Replace);
        Assert.Equal(new[] { 1 }, model.SelectedIndices);
        Assert.Equal(1, model.AnchorIndex);

        model.Apply(4, SelectionIntent.Extend);
        Assert.Equal(new[] { 1, 2, 3, 4 }, model.SelectedIndices);
        Assert.Equal(4, model.ActiveIndex);
        Assert.Equal(1, model.AnchorIndex);
    }

    [Fact]
    public void SelectAll_MultipleSelectsEveryItemAndKeepsActive()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);

        model.SelectAll();

        Assert.Equal(new[] { 0, 1, 2, 3 }, model.SelectedIndices);
        Assert.Equal(0, model.ActiveIndex);
        Assert.Equal(0, model.AnchorIndex);

        model.Reset();
        model.Apply(2, SelectionIntent.Replace);

        model.SelectAll();

        Assert.Equal(new[] { 0, 1, 2, 3 }, model.SelectedIndices);
        Assert.Equal(2, model.ActiveIndex);
        Assert.Equal(2, model.AnchorIndex);
    }

    [Fact]
    public void SelectAll_SingleSelectsActiveOrFirst_NoneAndEmptyDoNothing()
    {
        var single = new SelectionModel(SelectionMode.Single, 3);
        single.SelectAll();
        Assert.Equal(new[] { 0 }, single.SelectedIndices);
        Assert.Equal(0, single.ActiveIndex);

        single.Apply(2, SelectionIntent.Replace);
        single.ClearSelection();
        single.SelectAll();
        Assert.Equal(new[] { 2 }, single.SelectedIndices);
        Assert.Equal(2, single.ActiveIndex);
        Assert.Equal(2, single.AnchorIndex);

        var none = new SelectionModel(SelectionMode.None, 3);
        none.SelectAll();
        Assert.False(none.HasSelection);
        Assert.Null(none.ActiveIndex);

        var empty = new SelectionModel(SelectionMode.Multiple, 0);
        empty.SelectAll();
        Assert.False(empty.HasSelection);
        Assert.Null(empty.ActiveIndex);
        Assert.Null(empty.AnchorIndex);
    }

    [Fact]
    public void ClearSelection_ClearsSelectionAndAnchorButKeepsActive()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);
        model.Apply(1, SelectionIntent.Replace);
        model.Apply(3, SelectionIntent.Toggle);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.ClearSelection();

        Assert.False(model.HasSelection);
        Assert.Equal(3, model.ActiveIndex);
        Assert.Null(model.AnchorIndex);
        Assert.Equal(1, events);

        model.ClearSelection();
        Assert.Equal(1, events);
    }

    [Fact]
    public void Reset_ClearsSelectionActiveAndAnchor()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);
        model.Apply(2, SelectionIntent.Replace);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.Reset();

        Assert.Equal(SelectionMode.Multiple, model.Mode);
        Assert.Equal(4, model.ItemCount);
        Assert.False(model.HasSelection);
        Assert.Null(model.ActiveIndex);
        Assert.Null(model.AnchorIndex);
        Assert.Equal(1, events);

        model.Reset();
        Assert.Equal(1, events);
    }

    [Fact]
    public void SetItemCount_ShrinkingRemovesIndicesAndClampsActiveAndAnchor()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 6);
        model.Apply(1, SelectionIntent.Replace);
        model.Apply(4, SelectionIntent.Extend);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.SetItemCount(3);

        Assert.Equal(3, model.ItemCount);
        Assert.Equal(new[] { 1, 2 }, model.SelectedIndices);
        Assert.Equal(2, model.ActiveIndex);
        Assert.Equal(1, model.AnchorIndex);
        Assert.Equal(1, events);

        model.SetItemCount(1);

        Assert.Empty(model.SelectedIndices);
        Assert.Equal(0, model.ActiveIndex);
        Assert.Equal(0, model.AnchorIndex);
        Assert.Equal(2, events);

        model.SetItemCount(1);
        Assert.Equal(2, events);

        model.SetItemCount(10);
        Assert.Equal(10, model.ItemCount);
        Assert.Equal(2, events);
    }

    [Fact]
    public void SetItemCount_ZeroClearsEverything()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);
        model.Apply(2, SelectionIntent.Replace);

        model.SetItemCount(0);

        Assert.Equal(0, model.ItemCount);
        Assert.False(model.HasSelection);
        Assert.Null(model.ActiveIndex);
        Assert.Null(model.AnchorIndex);
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Apply(0, SelectionIntent.Replace));
    }

    [Fact]
    public void SetItemCount_Negative_Throws()
    {
        var model = new SelectionModel();

        Assert.Equal("count", Assert.Throws<ArgumentOutOfRangeException>(() => model.SetItemCount(-1)).ParamName);
    }

    [Fact]
    public void Mode_MultipleToSingle_KeepsActiveWhenSelected()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        model.Apply(1, SelectionIntent.Toggle);
        model.Apply(3, SelectionIntent.Toggle);
        model.Apply(3, SelectionIntent.Extend);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.Mode = SelectionMode.Single;

        Assert.Equal(new[] { 3 }, model.SelectedIndices);
        Assert.Equal(3, model.ActiveIndex);
        Assert.Equal(3, model.AnchorIndex);
        Assert.Equal(1, events);
    }

    [Fact]
    public void Mode_MultipleToSingle_UsesLowestSelectedWhenActiveNotSelected()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        model.Apply(1, SelectionIntent.Toggle);
        model.Apply(3, SelectionIntent.Toggle);
        model.Apply(3, SelectionIntent.Toggle);

        Assert.Equal(3, model.ActiveIndex);
        Assert.Equal(new[] { 1 }, model.SelectedIndices);

        model.Mode = SelectionMode.Single;

        Assert.Equal(new[] { 1 }, model.SelectedIndices);
        Assert.Equal(1, model.AnchorIndex);
    }

    [Fact]
    public void Mode_ToNone_ClearsSelectionAndAnchorButKeepsActive()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);
        model.Apply(2, SelectionIntent.Toggle);
        model.Apply(2, SelectionIntent.Extend);

        model.Mode = SelectionMode.None;

        Assert.Equal(SelectionMode.None, model.Mode);
        Assert.False(model.HasSelection);
        Assert.Null(model.AnchorIndex);
        Assert.Equal(2, model.ActiveIndex);
    }

    [Fact]
    public void Mode_InvalidOrUnchanged_DoesNotRaiseEvent()
    {
        var model = new SelectionModel(SelectionMode.Single, 3);
        model.Apply(1, SelectionIntent.Replace);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.Mode = SelectionMode.Single;
        Assert.Equal(0, events);
        Assert.Throws<ArgumentOutOfRangeException>(() => model.Mode = (SelectionMode)99);
        Assert.Equal(SelectionMode.Single, model.Mode);
        Assert.Equal(0, events);
    }

    [Fact]
    public void Apply_SameStateDoesNotRaiseEvent()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 4);
        model.Apply(2, SelectionIntent.Replace);
        model.Apply(2, SelectionIntent.Replace);
        model.Apply(2, SelectionIntent.Extend);
        int events = 0;
        model.SelectionChanged += (_, _) => events++;

        model.Apply(2, SelectionIntent.Replace);
        model.Apply(2, SelectionIntent.Extend);

        Assert.Equal(0, events);
    }

    [Fact]
    public void SelectionChanged_ReportsSnapshotAndReadOnlySelectedIndices()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        model.SelectionChanged += (_, args) =>
        {
            Assert.Equal(SelectionMode.Multiple, args.Mode);
            Assert.Equal(args.SelectedIndices, model.SelectedIndices);
            Assert.Equal(args.ActiveIndex, model.ActiveIndex);
            Assert.Equal(args.AnchorIndex, model.AnchorIndex);
            Assert.Equal(args.SelectedCount, model.SelectedCount);
            Assert.Equal(args.HasSelection, model.HasSelection);
            var collection = Assert.IsAssignableFrom<ICollection<int>>(args.SelectedIndices);
            Assert.True(collection.IsReadOnly);
            Assert.Throws<NotSupportedException>(() => collection.Add(99));
        };

        model.Apply(1, SelectionIntent.Replace);
        model.Apply(3, SelectionIntent.Extend);
        model.Apply(3, SelectionIntent.Toggle);

        Assert.Equal(new[] { 1, 2 }, model.SelectedIndices);
    }

    [Fact]
    public void SelectionChanged_ArgsReflectAddedAndRemovedIndices()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        var snapshots = new List<int[]>();
        model.SelectionChanged += (_, args) => snapshots.Add(args.SelectedIndices.ToArray());

        model.Apply(0, SelectionIntent.Replace);
        model.Apply(2, SelectionIntent.Toggle);
        model.Apply(1, SelectionIntent.Extend);
        model.Apply(2, SelectionIntent.Toggle);
        model.ClearSelection();

        Assert.Equal(5, snapshots.Count);
        Assert.Equal(new[] { 0 }, snapshots[0]);
        Assert.Equal(new[] { 0, 2 }, snapshots[1]);
        Assert.Equal(new[] { 1, 2 }, snapshots[2]);
        Assert.Equal(new[] { 1 }, snapshots[3]);
        Assert.Empty(snapshots[4]);
    }

    [Fact]
    public void SelectedIndices_ReturnsCopyUnaffectedByLaterChanges()
    {
        var model = new SelectionModel(SelectionMode.Multiple, 5);
        model.Apply(1, SelectionIntent.Replace);

        IReadOnlyList<int> snapshot = model.SelectedIndices;
        model.Apply(3, SelectionIntent.Toggle);

        Assert.Equal(new[] { 1 }, snapshot);
        Assert.Equal(new[] { 1, 3 }, model.SelectedIndices);
        Assert.False(model.IsSelected(-1));
        Assert.False(model.IsSelected(5));
    }
}
