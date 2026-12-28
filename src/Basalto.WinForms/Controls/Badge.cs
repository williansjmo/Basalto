using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled badge for status indicators, notifications and counts.
/// </summary>
[ToolboxItem(true)]
[Description("A styled badge for status indicators, notifications and counts.")]
public class Badge : Label
{
    private BadgeTone tone = BadgeTone.Neutral;
    private BadgeSize badgeSize = BadgeSize.Medium;

    /// <summary>Gets or sets the badge tone (semantic color).</summary>
    [Description("Gets or sets the badge tone (semantic color).")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BadgeTone Tone
    {
        get => tone;
        set
        {
            if (tone != value)
            {
                tone = value;
                UpdateColors();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the badge size.</summary>
    [Description("Gets or sets the badge size.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public BadgeSize BadgeSizeMode
    {
        get => badgeSize;
        set
        {
            if (badgeSize != value)
            {
                badgeSize = value;
                UpdateSize();
                Invalidate();
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Badge"/> class.</summary>
    public Badge()
    {
        AutoSize = false;
        TextAlign = ContentAlignment.MiddleCenter;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        UpdateColors();
        UpdateSize();
    }

    private void UpdateColors()
    {
        (Color back, Color fore) = tone switch
        {
            BadgeTone.Neutral => (BasaltoTheme.SurfaceSunken, BasaltoTheme.OnSurfaceSecondary),
            BadgeTone.Accent => (BasaltoTheme.AccentContainer, BasaltoTheme.AccentOnContainer),
            BadgeTone.Success => (BasaltoTheme.SuccessContainer, BasaltoTheme.SuccessOnContainer),
            BadgeTone.Warning => (BasaltoTheme.WarningContainer, BasaltoTheme.WarningOnContainer),
            BadgeTone.Danger => (BasaltoTheme.DangerContainer, BasaltoTheme.DangerOnContainer),
            BadgeTone.Info => (BasaltoTheme.InfoContainer, BasaltoTheme.InfoOnContainer),
            _ => (BasaltoTheme.SurfaceSunken, BasaltoTheme.OnSurfaceSecondary),
        };
        BackColor = back;
        ForeColor = fore;
    }

    private void UpdateSize()
    {
        (int hPad, int vPad, float fontSize) = badgeSize switch
        {
            BadgeSize.Small => (6, 1, 11f),
            BadgeSize.Large => (10, 3, 13f),
            _ => (8, 2, 12f),
        };

        // El ancho se mide con el texto real, no con Text.Length * 8: esa estimacion
        // daba 16 px para "Neutral" y el texto se cortaba contra el borde.
        Font = new Font(Font.FontFamily, fontSize, FontStyle.Bold);
        Size labelSize = string.IsNullOrEmpty(Text)
            ? Size.Empty
            : TextRenderer.MeasureText(Text, Font, new Size(int.MaxValue, int.MaxValue), TextFormatFlags.SingleLine);

        Size = new Size(labelSize.Width + hPad * 2, Math.Max(labelSize.Height, (int)(fontSize * 1.5)) + vPad * 2);
    }

    /// <inheritdoc />
    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);
        UpdateSize();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateSize();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        // base.OnPaint(e) NO se llama: System.Windows.Forms.Label pinta su propio
        // texto con la alineacion del control base, encima del que dibuja este.
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        bool enabled = Enabled;
        Color backColor = enabled ? BackColor : Color.FromArgb(128, BasaltoTheme.SurfaceSunken);
        Color foreColor = enabled ? ForeColor : Color.FromArgb(128, BasaltoTheme.OnSurfaceDisabled);

        using (var path = CreateRoundedRectanglePath(bounds, bounds.Height / 2))
        using (var brush = new SolidBrush(backColor))
        {
            graphics.FillPath(brush, path);
        }

        TextRenderer.DrawText(
            graphics,
            Text,
            Font,
            bounds,
            foreColor,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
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
