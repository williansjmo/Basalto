using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A file input with a drop zone, browse action and file name display, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A file input with a drop zone, browse action and file name display, painted with Basalto styling.")]
public class FileInput : Control
{
    private const int LabelHeight = 20;
    private const int HelperHeight = 18;

    private string? _value;
    private string? _label;
    private string? _helperText;
    private string? _errorText;
    private string _placeholder = "Seleccionar archivo";
    private bool _required;
    private bool _readOnly;
    private bool _hovered;
    private bool _focused;

    /// <summary>Gets or sets the selected file name.</summary>
    [Description("Gets or sets the selected file name.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Value
    {
        get => _value;
        set
        {
            if (_value != value)
            {
                _value = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the associated label text.</summary>
    [Description("Gets or sets the associated label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => _label;
        set
        {
            if (_label != value)
            {
                _label = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional helper text shown below the input.</summary>
    [Description("Gets or sets optional helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => _helperText;
        set
        {
            if (_helperText != value)
            {
                _helperText = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets optional error text. When set, the input enters the error state.</summary>
    [Description("Gets or sets optional error text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => _errorText;
        set
        {
            if (_errorText != value)
            {
                _errorText = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    [Description("Gets or sets the placeholder text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string Placeholder
    {
        get => _placeholder;
        set
        {
            if (_placeholder != value)
            {
                _placeholder = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a file is required.</summary>
    [Description("Gets or sets whether a file is required.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsRequired
    {
        get => _required;
        set
        {
            if (_required != value)
            {
                _required = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the input is read-only.</summary>
    [Description("Gets or sets whether the input is read-only.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsReadOnly
    {
        get => _readOnly;
        set
        {
            if (_readOnly != value)
            {
                _readOnly = value;
                Cursor = Enabled && !_readOnly ? Cursors.Hand : Cursors.Default;
                Invalidate();
            }
        }
    }

    /// <summary>Raised when <see cref="Value"/> changes.</summary>
    public event EventHandler? ValueChanged;

    /// <summary>Initializes a new instance of the <see cref="FileInput"/> class.</summary>
    public FileInput()
    {
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.Selectable
            | ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
        TabStop = true;
        AccessibleRole = AccessibleRole.PushButton;
        MinimumSize = new Size(260, 96);
        Size = new Size(420, 96);
        Cursor = Cursors.Hand;
        EnabledChanged += (_, _) =>
        {
            Cursor = Enabled && !_readOnly ? Cursors.Hand : Cursors.Default;
            Invalidate();
        };
    }

    private Rectangle GetZoneRectangle()
    {
        int top = string.IsNullOrEmpty(_label) ? 0 : LabelHeight;
        int bottom = string.IsNullOrEmpty(_errorText) && string.IsNullOrEmpty(_helperText) ? 0 : HelperHeight;
        return new Rectangle(0, top + 2, Width - 1, Math.Max(40, Height - top - bottom - 3));
    }

    private void Browse()
    {
        if (!Enabled || _readOnly)
        {
            return;
        }

        using var dialog = new OpenFileDialog { Multiselect = false, CheckFileExists = true };
        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
        {
            Value = dialog.FileName;
            ValueChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <inheritdoc />
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Focus();
        Browse();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
        {
            Browse();
            e.Handled = true;
        }
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        _hovered = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hovered = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        _focused = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        _focused = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool hasError = !string.IsNullOrEmpty(_errorText);
        Color textColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        Color secondaryColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;

        if (!string.IsNullOrEmpty(_label))
        {
            string labelText = _required ? $"{_label} *" : _label;
            using var labelFont = new Font(Font, FontStyle.Bold);
            TextRenderer.DrawText(
                graphics,
                labelText,
                labelFont,
                new Rectangle(0, 0, Width, LabelHeight),
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        Rectangle zone = GetZoneRectangle();
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color border = !enabled
            ? BasaltoTheme.BorderHairline
            : hasError
                ? BasaltoTheme.DangerDefault
                : _focused
                    ? BasaltoTheme.FocusRing
                    : _hovered ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(zone, 10))
        using (var brush = new SolidBrush(surface))
        using (var pen = new Pen(border, hasError || _focused ? 2f : 1f) { DashStyle = DashStyle.Dash })
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        // Upload icon
        Rectangle iconRect = new(zone.X + 16, zone.Y + ((zone.Height - 24) / 2), 24, 24);
        Color iconColor = enabled && !_readOnly ? BasaltoTheme.AccentDefault : secondaryColor;
        using (var iconPen = new Pen(iconColor, 2f) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round })
        {
            Point[] arrow =
            [
                new Point(iconRect.X + 12, iconRect.Y + 15),
                new Point(iconRect.X + 12, iconRect.Y + 3),
            ];
            graphics.DrawLines(iconPen, arrow);
            graphics.DrawLines(iconPen,
            [
                new Point(iconRect.X + 7, iconRect.Y + 8),
                new Point(iconRect.X + 12, iconRect.Y + 3),
                new Point(iconRect.X + 17, iconRect.Y + 8),
            ]);
            graphics.DrawLines(iconPen,
            [
                new Point(iconRect.X + 3, iconRect.Y + 16),
                new Point(iconRect.X + 3, iconRect.Y + 21),
                new Point(iconRect.X + 21, iconRect.Y + 21),
                new Point(iconRect.X + 21, iconRect.Y + 16),
            ]);
        }

        bool hasValue = !string.IsNullOrWhiteSpace(_value);
        string display = hasValue ? Path.GetFileName(_value!) : _placeholder;
        int buttonWidth = enabled && !_readOnly ? 100 : 0;
        Rectangle textRect = new(
            iconRect.Right + 10,
            zone.Y,
            Math.Max(0, zone.Width - (iconRect.Right - zone.X) - 26 - buttonWidth - 12),
            zone.Height);
        TextRenderer.DrawText(
            graphics,
            display,
            Font,
            textRect,
            hasValue ? textColor : secondaryColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        if (enabled && !_readOnly)
        {
            Rectangle buttonRect = new(zone.Right - buttonWidth - 12, zone.Y + ((zone.Height - 32) / 2), buttonWidth, 32);
            using var buttonPath = CreateRoundedRectanglePath(buttonRect, 8);
            using var buttonBrush = new SolidBrush(BasaltoTheme.SurfaceSunken);
            using var buttonPen = new Pen(BasaltoTheme.BorderControl, 1f);
            graphics.FillPath(buttonBrush, buttonPath);
            graphics.DrawPath(buttonPen, buttonPath);
            TextRenderer.DrawText(
                graphics,
                "Examinar...",
                Font,
                buttonRect,
                BasaltoTheme.OnSurfacePrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        string? message = hasError ? _errorText : _helperText;
        if (!string.IsNullOrEmpty(message))
        {
            using var helperFont = new Font(Font.FontFamily, 9f);
            TextRenderer.DrawText(
                graphics,
                message,
                helperFont,
                new Rectangle(0, Height - HelperHeight, Width, HelperHeight),
                hasError ? BasaltoTheme.DangerDefault : secondaryColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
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
