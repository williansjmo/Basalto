using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled combo box for single selection from a list.
/// </summary>
[ToolboxItem(true)]
[Description("A styled combo box for single selection from a list.")]
public class ComboBox : System.Windows.Forms.ComboBox
{
    private string? label;
    private string? helperText;
    private string? errorText;
    private Core.Controls.ComboBoxSize comboBoxSize = Core.Controls.ComboBoxSize.Medium;
    private bool required;

    /// <summary>Gets or sets the label text.</summary>
    [Description("Gets or sets the label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => label;
        set
        {
            if (label != value)
            {
                label = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    [Description("Gets or sets the helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => helperText;
        set
        {
            if (helperText != value)
            {
                helperText = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the error text shown below the input.</summary>
    [Description("Gets or sets the error text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => errorText;
        set
        {
            if (errorText != value)
            {
                errorText = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ComboBoxSize ComboBoxSizeMode
    {
        get => comboBoxSize;
        set
        {
            if (comboBoxSize != value)
            {
                comboBoxSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a selection is required.</summary>
    [Description("Gets or sets whether a selection is required.")]
    [DefaultValue(false)]
    public bool Required
    {
        get => required;
        set
        {
            if (required != value)
            {
                required = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="ComboBox"/> class.</summary>
    public ComboBox()
    {
        DrawMode = DrawMode.OwnerDrawFixed;
        DropDownStyle = ComboBoxStyle.DropDownList;
        FlatStyle = FlatStyle.Flat;
        BackColor = BasaltoTheme.SurfaceRaised;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
        DrawItem += ComboBox_DrawItem;
    }

    private void UpdateSize()
    {
        int height = comboBoxSize switch
        {
            Core.Controls.ComboBoxSize.Small => 32,
            Core.Controls.ComboBoxSize.Large => 48,
            _ => 40,
        };
        Size = new Size(200, height);
    }

    private void ComboBox_DrawItem(object? sender, DrawItemEventArgs e)
    {
        if (e.Index < 0)
        {
            return;
        }

        e.DrawBackground();

        Color backColor = (e.State & DrawItemState.Selected) != 0
            ? BasaltoTheme.SelectionContainer
            : BasaltoTheme.SurfaceRaised;
        Color foreColor = (e.State & DrawItemState.Selected) != 0
            ? BasaltoTheme.SelectionOnContainer
            : BasaltoTheme.OnSurfacePrimary;

        using (var brush = new SolidBrush(backColor))
        {
            e.Graphics.FillRectangle(brush, e.Bounds);
        }

        object? item = Items[e.Index];
        if (item is not null)
        {
            Graphics graphics = e.Graphics;
            TextRenderer.DrawText(
                graphics,
                item.ToString() ?? string.Empty,
                e.Font ?? Font,
                e.Bounds,
                foreColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
        }

        e.DrawFocusRectangle();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        bool enabled = Enabled;
        Color borderColor = !enabled ? BasaltoTheme.BorderHairline
            : !string.IsNullOrEmpty(errorText)
                ? BasaltoTheme.DangerDefault
                : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(bounds, 10))
        using (var pen = new Pen(borderColor, 1))
        {
            graphics.DrawPath(pen, path);
        }

        // Draw chevron
        int chevronX = Width - 20;
        int chevronY = Height / 2;
        using var chevronPen = new Pen(enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled, 2)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };
        graphics.DrawLines(chevronPen,
        [
            new Point(chevronX, chevronY - 2),
            new Point(chevronX + 4, chevronY + 2),
            new Point(chevronX + 8, chevronY - 2),
        ]);
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = radius * 2;
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
