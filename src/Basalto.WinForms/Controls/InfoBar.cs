using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled info bar for inline messaging with severity levels.
/// </summary>
[ToolboxItem(true)]
[Description("A styled info bar for inline messaging with severity levels.")]
public class InfoBar : Control
{
    private InfoBarSeverity severity = InfoBarSeverity.Informational;
    private string? title;
    private string? message;
    private bool isDismissible;
    private bool isOpen = true;

    /// <summary>Gets or sets the info bar severity.</summary>
    [Description("Gets or sets the info bar severity.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public InfoBarSeverity Severity
    {
        get => severity;
        set
        {
            if (severity != value)
            {
                severity = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the title text.</summary>
    [Description("Gets or sets the title text.")]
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

    /// <summary>Gets or sets the message text.</summary>
    [Description("Gets or sets the message text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Message
    {
        get => message;
        set
        {
            if (message != value)
            {
                message = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the info bar can be dismissed.</summary>
    [Description("Gets or sets whether the info bar can be dismissed.")]
    [DefaultValue(false)]
    public bool IsDismissible
    {
        get => isDismissible;
        set
        {
            if (isDismissible != value)
            {
                isDismissible = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the info bar is open (visible).</summary>
    [Description("Gets or sets whether the info bar is open (visible).")]
    [DefaultValue(true)]
    public bool IsOpen
    {
        get => isOpen;
        set
        {
            if (isOpen != value)
            {
                isOpen = value;
                Visible = value;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when the info bar is dismissed.</summary>
    [Description("Raised when the info bar is dismissed.")]
    public event EventHandler? Dismissed;

    /// <summary>Initializes a new instance of the <see cref="InfoBar"/> class.</summary>
    public InfoBar()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(400, 80);
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        (Color back, Color fore) = severity switch
        {
            InfoBarSeverity.Informational => (BasaltoTheme.InfoContainer, BasaltoTheme.InfoOnContainer),
            InfoBarSeverity.Success => (BasaltoTheme.SuccessContainer, BasaltoTheme.SuccessOnContainer),
            InfoBarSeverity.Warning => (BasaltoTheme.WarningContainer, BasaltoTheme.WarningOnContainer),
            InfoBarSeverity.Error => (BasaltoTheme.DangerContainer, BasaltoTheme.DangerOnContainer),
            _ => (BasaltoTheme.InfoContainer, BasaltoTheme.InfoOnContainer),
        };

        using (var path = CreateRoundedRectanglePath(bounds, 10))
        using (var brush = new SolidBrush(back))
        {
            graphics.FillPath(brush, path);
        }

        int y = Padding.Top;
        if (!string.IsNullOrEmpty(Title))
        {
            Rectangle titleRect = new(Padding.Left, y, Width - Padding.Horizontal - (isDismissible ? 30 : 0), 20);
            TextRenderer.DrawText(graphics, Title, new Font(Font, FontStyle.Bold), titleRect, fore, TextFormatFlags.Left | TextFormatFlags.Top);
            y += 24;
        }

        if (!string.IsNullOrEmpty(Message))
        {
            Rectangle messageRect = new(Padding.Left, y, Width - Padding.Horizontal - (isDismissible ? 30 : 0), Height - y - Padding.Bottom);
            TextRenderer.DrawText(graphics, Message, Font, messageRect, fore, TextFormatFlags.Left | TextFormatFlags.Top);
        }

        // Draw dismiss button
        if (isDismissible)
        {
            Rectangle dismissRect = new(Width - 24, 8, 16, 16);
            using var pen = new Pen(fore, 2) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            graphics.DrawLine(pen, dismissRect.Left, dismissRect.Top, dismissRect.Right, dismissRect.Bottom);
            graphics.DrawLine(pen, dismissRect.Right, dismissRect.Top, dismissRect.Left, dismissRect.Bottom);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (isDismissible && e.X >= Width - 24 && e.Y >= 8 && e.Y <= 24)
        {
            IsOpen = false;
            Dismissed?.Invoke(this, EventArgs.Empty);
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
