using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A compact icon-only button with mandatory accessible label.
/// </summary>
[ToolboxItem(true)]
[Description("A compact icon-only button with mandatory accessible label.")]
public class IconButton : Button
{
    private string? label;

    /// <summary>Gets or sets the accessible label (required for screen readers).</summary>
    [Description("Gets or sets the accessible label (required for screen readers).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => label;
        set
        {
            if (label != value)
            {
                label = value;
                AccessibleName = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="IconButton"/> class.</summary>
    public IconButton()
    {
        AccessibleRole = AccessibleRole.PushButton;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (!string.IsNullOrEmpty(AccessibleName))
        {
            AccessibleDescription = AccessibleName;
        }

        if (!string.IsNullOrEmpty(Text))
        {
            return;
        }

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled && !IsLoading;
        bool onAccent = Variant is ButtonVariant.Primary or ButtonVariant.Danger;
        Color color = !enabled
            ? BasaltoTheme.OnSurfaceDisabled
            : onAccent ? BasaltoTheme.OnAccent : BasaltoTheme.OnSurfacePrimary;

        Rectangle bounds = ClientRectangle;
        int cx = bounds.Left + (bounds.Width / 2);
        int cy = bounds.Top + (bounds.Height / 2);
        string name = (Label ?? string.Empty).ToLowerInvariant();

        using var pen = new Pen(color, 2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };

        if (name.Contains("cerrar") || name.Contains("close"))
        {
            graphics.DrawLine(pen, cx - 5, cy - 5, cx + 5, cy + 5);
            graphics.DrawLine(pen, cx + 5, cy - 5, cx - 5, cy + 5);
        }
        else if (name.Contains("menú") || name.Contains("menu"))
        {
            graphics.DrawLine(pen, cx - 6, cy - 5, cx + 6, cy - 5);
            graphics.DrawLine(pen, cx - 6, cy, cx + 6, cy);
            graphics.DrawLine(pen, cx - 6, cy + 5, cx + 6, cy + 5);
        }
        else if (name.Contains("buscar") || name.Contains("search"))
        {
            graphics.DrawEllipse(pen, cx - 6, cy - 6, 9, 9);
            graphics.DrawLine(pen, cx + 2, cy + 2, cx + 6, cy + 6);
        }
        else
        {
            graphics.DrawLine(pen, cx - 5, cy, cx + 5, cy);
            graphics.DrawLine(pen, cx, cy - 5, cx, cy + 5);
        }
    }
}
