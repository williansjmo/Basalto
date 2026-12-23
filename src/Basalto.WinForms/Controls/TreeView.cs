using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A tree view with expandable/collapsible nodes and single selection, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A tree view with expandable/collapsible nodes and single selection, painted with Basalto styling.")]
public class TreeView : System.Windows.Forms.TreeView
{
    /// <summary>Initializes a new instance of the <see cref="TreeView"/> class.</summary>
    public TreeView()
    {
        BackColor = BasaltoTheme.SurfaceRaised;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        BorderStyle = BorderStyle.FixedSingle;
        DrawMode = TreeViewDrawMode.Normal;
        ShowLines = true;
        ShowPlusMinus = true;
        ShowRootLines = true;
        HotTracking = true;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        // El TreeView de Windows Forms pinta sus nodos internamente; aplicamos los colores
        // de Basalto a través de las propiedades BackColor/ForeColor del control y de cada nodo.
        base.OnPaint(e);
    }

    /// <inheritdoc />
    protected override void OnBackColorChanged(EventArgs e)
    {
        base.OnBackColorChanged(e);
        ApplyColorsToNodes();
    }

    /// <inheritdoc />
    protected override void OnForeColorChanged(EventArgs e)
    {
        base.OnForeColorChanged(e);
        ApplyColorsToNodes();
    }

    private void ApplyColorsToNodes()
    {
        foreach (TreeNode node in Nodes)
        {
            ApplyColorsToNode(node);
        }
    }

    private static void ApplyColorsToNode(TreeNode node)
    {
        node.BackColor = BasaltoTheme.SurfaceRaised;
        node.ForeColor = BasaltoTheme.OnSurfacePrimary;
        foreach (TreeNode child in node.Nodes)
        {
            ApplyColorsToNode(child);
        }
    }

    /// <inheritdoc />
    protected override void OnAfterSelect(TreeViewEventArgs e)
    {
        base.OnAfterSelect(e);
        ApplySelectionColors();
    }

    private void ApplySelectionColors()
    {
        foreach (TreeNode node in Nodes)
        {
            ApplySelectionColor(node);
        }
    }

    private static void ApplySelectionColor(TreeNode node)
    {
        bool isSelected = node.IsSelected;
        node.BackColor = isSelected ? BasaltoTheme.SelectionContainer : BasaltoTheme.SurfaceRaised;
        node.ForeColor = isSelected ? BasaltoTheme.SelectionOnContainer : BasaltoTheme.OnSurfacePrimary;
        foreach (TreeNode child in node.Nodes)
        {
            ApplySelectionColor(child);
        }
    }

    /// <summary>Adds a root node with the given label.</summary>
    public TreeNode AddRoot(string label)
    {
        var node = new TreeNode(label);
        Nodes.Add(node);
        ApplyColorsToNode(node);
        return node;
    }
}
