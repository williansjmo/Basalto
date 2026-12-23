using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled checkbox with checked, unchecked and indeterminate states.
/// </summary>
[ToolboxItem(true)]
[Description("A styled checkbox with checked, unchecked and indeterminate states.")]
public class CheckBox : System.Windows.Forms.CheckBox
{
    private Core.Controls.CheckBoxSize checkBoxSize = Core.Controls.CheckBoxSize.Medium;
    private bool isIndeterminate;

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.CheckBoxSize CheckBoxSizeMode
    {
        get => checkBoxSize;
        set
        {
            if (checkBoxSize != value)
            {
                checkBoxSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state.</summary>
    [Description("Gets or sets whether the checkbox is in the indeterminate state.")]
    [DefaultValue(false)]
    public bool IsIndeterminate
    {
        get => isIndeterminate;
        set
        {
            if (isIndeterminate != value)
            {
                isIndeterminate = value;
                if (value)
                {
                    Checked = false;
                }
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="CheckBox"/> class.</summary>
    public CheckBox()
    {
        BackColor = Color.Transparent;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        int boxSize = checkBoxSize switch
        {
            Core.Controls.CheckBoxSize.Small => 16,
            Core.Controls.CheckBoxSize.Large => 24,
            _ => 20,
        };
        Size = new Size(200, boxSize + 8);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        int boxSize = checkBoxSize switch
        {
            Core.Controls.CheckBoxSize.Small => 16,
            Core.Controls.CheckBoxSize.Large => 24,
            _ => 20,
        };

        Rectangle boxRect = new(0, (Height - boxSize) / 2, boxSize, boxSize);

        bool enabled = Enabled;
        Color backColor = Checked || isIndeterminate ? BasaltoTheme.AccentDefault : BasaltoTheme.SurfaceRaised;
        Color borderColor = Checked || isIndeterminate ? BasaltoTheme.AccentDefault : BasaltoTheme.BorderControl;

        if (!enabled)
        {
            backColor = BasaltoTheme.SurfaceSunken;
            borderColor = BasaltoTheme.BorderHairline;
        }

        using (var path = CreateRoundedRectanglePath(boxRect, 6))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 2))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        if (Checked)
        {
            // Draw checkmark
            using var pen = new Pen(enabled ? BasaltoTheme.OnAccent : BasaltoTheme.OnSurfaceDisabled, 2);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            int checkX = boxRect.X + boxSize / 4;
            int checkY = boxRect.Y + boxSize / 2;
            graphics.DrawLine(pen, checkX, checkY, checkX + boxSize / 4, checkY + boxSize / 4);
            graphics.DrawLine(pen, checkX + boxSize / 4, checkY + boxSize / 4, checkX + boxSize * 3 / 4, checkY - boxSize / 4);
        }
        else if (isIndeterminate)
        {
            // Draw indeterminate dash
            using var pen = new Pen(enabled ? BasaltoTheme.OnAccent : BasaltoTheme.OnSurfaceDisabled, 2);
            pen.StartCap = LineCap.Round;
            pen.EndCap = LineCap.Round;
            int dashY = boxRect.Y + boxSize / 2;
            graphics.DrawLine(pen, boxRect.X + boxSize / 4, dashY, boxRect.X + boxSize * 3 / 4, dashY);
        }

        // Draw label
        if (!string.IsNullOrEmpty(Text))
        {
            TextRenderer.DrawText(
                graphics,
                Text,
                Font,
                new Rectangle(boxSize + 8, 0, Width - boxSize - 8, Height),
                enabled ? ForeColor : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
        }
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
