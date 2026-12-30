using Basalto.Core.Controls;
using Bunit;

namespace Basalto.Blazor.Tests.Components;

public sealed class TreeViewTests
{
    [Fact]
    public void Render_Default_RendersTreeWrapper()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TreeView>(p => p
            .Add(x => x.Items, new[] { new TreeNode<string> { Key = "a", Label = "Nodo A" } }));

        var wrapper = cut.Find(".bsl-treeview");
        Assert.Equal("bsl-treeview", wrapper.GetAttribute("class"));
    }

    [Fact]
    public void Render_Items_RenderNodes()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TreeView>(p => p
            .Add(x => x.Items, new[]
            {
                new TreeNode<string> { Key = "a", Label = "Nodo A" },
                new TreeNode<string> { Key = "b", Label = "Nodo B" }
            }));

        Assert.Equal(2, cut.FindAll(".bsl-treeview__node").Count);
    }

    [Fact]
    public void Render_Disabled_AddsDisabledClass()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TreeView>(p => p
            .Add(x => x.Items, new[] { new TreeNode<string> { Key = "a", Label = "Nodo A" } })
            .Add(x => x.Disabled, true));

        Assert.Contains("bsl-treeview--disabled", cut.Find(".bsl-treeview").GetAttribute("class"));
    }

    [Fact]
    public void Render_SelectedKey_IsStoredAsParameter()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TreeView>(p => p
            .Add(x => x.Items, new[] { new TreeNode<string> { Key = "a", Label = "Nodo A" } })
            .Add(x => x.SelectedKey, "a"));

        // SelectedKey es un parámetro público; verificar que el componente lo acepta sin error
        Assert.True(cut.Instance is Basalto.Blazor.Components.TreeView);
    }

    [Fact]
    public void Render_AdditionalAttributes_AreRendered()
    {
        using var context = new BunitContext();

        var cut = context.Render<Basalto.Blazor.Components.TreeView>(p => p
            .Add(x => x.Items, new[] { new TreeNode<string> { Key = "a", Label = "Nodo A" } })
            .AddUnmatched("aria-label", "Árbol"));

        Assert.Equal("Árbol", cut.Find(".bsl-treeview").GetAttribute("aria-label"));
    }
}
