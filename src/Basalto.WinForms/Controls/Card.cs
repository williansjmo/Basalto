using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled card container with title, content and footer areas.
/// </summary>
[ToolboxItem(true)]
[Description("A styled card container with title, content and footer areas.")]
public class Card : Panel
{
    private string? title;
    private bool isElevated;

    /// <summary>Gets or sets the card title.</summary>
    [Description("Gets or sets the card title.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title
    {
        get => title;
        set
        {
            if (title != value)
            {
                title = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the card has elevation (shadow).</summary>
    [Description("Gets or sets whether the card has elevation (shadow).")]
    [DefaultValue(false)]
    public bool IsElevated
    {
        get => isElevated;
        set
        {
            if (isElevated != value)
            {
                isElevated = value;
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Card"/> class.</summary>
    public Card()
    {
        BackColor = BasaltoTheme.SurfaceRaised;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Padding = new Padding(16);
        EnabledChanged += (_, _) => Invalidate();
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

        // Draw shadow if elevated and enabled
        if (isElevated && enabled)
        {
            Rectangle shadowRect = bounds;
            shadowRect.Offset(2, 2);
            using var shadowBrush = new SolidBrush(Color.FromArgb(38, BasaltoTheme.OnSurfaceDisabled));
            graphics.FillRectangle(shadowBrush, shadowRect);
        }

        // Draw card background
        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = BasaltoTheme.BorderHairline;
        using (var path = CreateRoundedRectanglePath(bounds, 14))
        using (var brush = new SolidBrush(backColor))
        using (var pen = new Pen(borderColor, 1))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        // Draw title
        if (!string.IsNullOrEmpty(Title))
        {
            Rectangle titleRect = new(Padding.Left, Padding.Top, Width - Padding.Horizontal, 24);
            TextRenderer.DrawText(
                graphics,
                Title,
                new Font(Font, FontStyle.Bold),
                titleRect,
                enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled,
                TextFormatFlags.Left | TextFormatFlags.Top);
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
