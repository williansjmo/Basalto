using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled radio button for exclusive selection within a group.
/// </summary>
[ToolboxItem(true)]
[Description("A styled radio button for exclusive selection within a group.")]
public class RadioButton : System.Windows.Forms.RadioButton
{
    private Core.Controls.RadioButtonSize radioButtonSize = Core.Controls.RadioButtonSize.Medium;

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.RadioButtonSize RadioButtonSizeMode
    {
        get => radioButtonSize;
        set
        {
            if (radioButtonSize != value)
            {
                radioButtonSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="RadioButton"/> class.</summary>
    public RadioButton()
    {
        BackColor = Color.Transparent;
        ForeColor = BasaltoTheme.OnSurfacePrimary;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateSize();
    }

    private void UpdateSize()
    {
        int boxSize = radioButtonSize switch
        {
            Core.Controls.RadioButtonSize.Small => 16,
            Core.Controls.RadioButtonSize.Large => 24,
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

        int boxSize = radioButtonSize switch
        {
            Core.Controls.RadioButtonSize.Small => 16,
            Core.Controls.RadioButtonSize.Large => 24,
            _ => 20,
        };

        Rectangle boxRect = new(0, (Height - boxSize) / 2, boxSize, boxSize);

        bool enabled = Enabled;
        Color backColor = Checked ? BasaltoTheme.AccentDefault : BasaltoTheme.SurfaceRaised;
        Color borderColor = Checked ? BasaltoTheme.AccentDefault : BasaltoTheme.BorderControl;

        if (!enabled)
        {
            backColor = BasaltoTheme.SurfaceSunken;
            borderColor = BasaltoTheme.BorderHairline;
        }

        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 2))
        {
            graphics.FillEllipse(brush, boxRect);
            graphics.DrawEllipse(pen, boxRect);
        }

        if (Checked)
        {
            // Draw inner dot
            int dotSize = boxSize / 2;
            Rectangle dotRect = new(
                boxRect.X + (boxSize - dotSize) / 2,
                boxRect.Y + (boxSize - dotSize) / 2,
                dotSize,
                dotSize);
            using var brush = new SolidBrush(enabled ? BasaltoTheme.OnAccent : BasaltoTheme.OnSurfaceDisabled);
            graphics.FillEllipse(brush, dotRect);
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
}
