using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A tree view with expandable/collapsible nodes and single selection, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A tree view with expandable/collapsible nodes and single selection, painted with Basalto styling.")]
public class TreeView : System.Windows.Forms.TreeView
{
    private const int RowHeight = 32;
    private const int LevelIndent = 18;
    private const int ExpanderSize = 16;
    private const int HorizontalPadding = 10;

    private TreeNode? _hoveredNode;

    /// <summary>Initializes a new instance of the <see cref="TreeView"/> class.</summary>
    public TreeView()
    {
        BackColor = BasaltoTheme.SurfaceRaised;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        BorderStyle = BorderStyle.None;
        DrawMode = TreeViewDrawMode.OwnerDrawAll;
        ShowLines = false;
        ShowPlusMinus = false;
        ShowRootLines = false;
        FullRowSelect = true;
        HideSelection = false;
        HotTracking = false;
        ItemHeight = RowHeight;
        Indent = LevelIndent;
        SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        DoubleBuffered = true;
        EnabledChanged += (_, _) => Invalidate();
    }

    private Rectangle GetExpanderBounds(TreeNode node)
    {
        int top = node.Bounds.Top + ((Math.Max(node.Bounds.Height, RowHeight) - ExpanderSize) / 2);
        int left = HorizontalPadding + (node.Level * LevelIndent);
        return new Rectangle(left, top, ExpanderSize, ExpanderSize);
    }

    private Rectangle GetRowBounds(TreeNode node)
    {
        int top = node.Bounds.Top;
        int height = Math.Max(node.Bounds.Height, RowHeight);
        int width = ClientSize.Width - SystemInformation.VerticalScrollBarWidth;
        return new Rectangle(0, top, Math.Max(0, width), height);
    }

    /// <inheritdoc />
    protected override void OnDrawNode(DrawTreeNodeEventArgs e)
    {
        base.OnDrawNode(e);
        if (e.Node is null)
        {
            return;
        }

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool selected = e.Node.IsSelected;
        bool hovered = ReferenceEquals(e.Node, _hoveredNode);
        bool enabled = Enabled;
        Color rowBack = selected
            ? BasaltoTheme.SelectionContainer
            : hovered && enabled ? BasaltoTheme.SurfaceSunken : BasaltoTheme.SurfaceRaised;

        Rectangle row = GetRowBounds(e.Node);
        using (var background = new SolidBrush(rowBack))
        {
            graphics.FillRectangle(background, row);
        }

        if (e.Node.Nodes.Count > 0)
        {
            Rectangle expander = GetExpanderBounds(e.Node);
            Color chevronColor = selected
                ? BasaltoTheme.SelectionOnContainer
                : enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;
            using var chevronPen = new Pen(chevronColor, 2f)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round,
            };
            int cx = expander.Left + 5;
            int cy = expander.Top + (expander.Height / 2);
            if (e.Node.IsExpanded)
            {
                graphics.DrawLines(chevronPen,
                [
                    new Point(cx - 3, cy - 2),
                    new Point(cx + 1, cy + 2),
                    new Point(cx + 5, cy - 2),
                ]);
            }
            else
            {
                graphics.DrawLines(chevronPen,
                [
                    new Point(cx - 1, cy - 3),
                    new Point(cx + 3, cy + 1),
                    new Point(cx - 1, cy + 5),
                ]);
            }
        }

        int textLeft = HorizontalPadding + (e.Node.Level * LevelIndent) + ExpanderSize + 8;
        Rectangle textRect = new(
            textLeft,
            row.Top,
            Math.Max(0, row.Right - textLeft - 6),
            row.Height);
        Color textColor = selected
            ? BasaltoTheme.SelectionOnContainer
            : enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        TextRenderer.DrawText(
            graphics,
            e.Node.Text,
            e.Node.NodeFont ?? Font,
            textRect,
            textColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        TreeNode? hit = HitTest(e.Location)?.Node;
        if (!ReferenceEquals(hit, _hoveredNode))
        {
            _hoveredNode = hit;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoveredNode is not null)
        {
            _hoveredNode = null;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            TreeNode? hit = HitTest(e.Location)?.Node;
            if (hit is not null && hit.Nodes.Count > 0 && GetExpanderBounds(hit).Contains(e.Location))
            {
                hit.Toggle();
                Invalidate();
                return;
            }
        }

        base.OnMouseDown(e);
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Left && SelectedNode is { IsExpanded: true } leftNode)
        {
            leftNode.Collapse();
            Invalidate();
        }
        else if (e.KeyCode == Keys.Right && SelectedNode is { IsExpanded: false } rightNode && rightNode.Nodes.Count > 0)
        {
            rightNode.Expand();
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnAfterSelect(TreeViewEventArgs e)
    {
        base.OnAfterSelect(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnAfterExpand(TreeViewEventArgs e)
    {
        base.OnAfterExpand(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnAfterCollapse(TreeViewEventArgs e)
    {
        base.OnAfterCollapse(e);
        Invalidate();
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

    /// <summary>Adds a root node with the given label.</summary>
    /// <param name="label">Text displayed by the new root node.</param>
    public TreeNode AddRoot(string label)
    {
        var node = new TreeNode(label);
        Nodes.Add(node);
        ApplyColorsToNode(node);
        return node;
    }
}
