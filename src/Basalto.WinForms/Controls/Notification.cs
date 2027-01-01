using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A notification toast with title, message, severity, optional actions and Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A notification toast with title, message, severity, optional actions and Basalto styling.")]
public class Notification : Control
{
    private const int ToastRadius = 10;
    private const int AccentWidth = 4;
    private const int SidePadding = 16;
    private const int TopPadding = 14;
    private const int BottomPadding = 14;
    private const int IconSize = 28;
    private const int IconGap = 10;
    private const int ActionHeight = 34;
    private const int ActionGap = 8;
    private const int ActionMinWidth = 84;
    private const int CloseButtonSize = 32;
    private const int MinimumToastHeight = 56;

    private string? _title;
    private string? _message;
    private string? _confirmText = "Aceptar";
    private string? _cancelText = "Cancelar";
    private bool _isOpen;
    private bool _closable = true;
    private int _timeout = 5000;
    private InfoBarSeverity _severity = InfoBarSeverity.Informational;
    private bool _layingOut;
    private bool _hovered;
    private readonly Button _confirmButton = new();
    private readonly Button _cancelButton = new();
    private readonly Button _closeButton = new();
    private readonly System.Windows.Forms.Timer _autoDismissTimer = new();

    private readonly record struct NotificationLayout(
        Rectangle IconRect,
        Rectangle TitleRect,
        Rectangle MessageRect,
        Rectangle ConfirmRect,
        Rectangle CancelRect,
        Rectangle CloseRect,
        bool HasTitle,
        bool HasMessage,
        bool HasActions,
        int TotalHeight);

    /// <summary>Gets or sets the notification title.</summary>
    [Description("Gets or sets the notification title.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title
    {
        get => _title;
        set
        {
            if (_title != value)
            {
                _title = value;
                UpdateLayout();
            }
        }
    }

    /// <summary>Gets or sets the notification message.</summary>
    [Description("Gets or sets the notification message.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Message
    {
        get => _message;
        set
        {
            if (_message != value)
            {
                _message = value;
                UpdateLayout();
            }
        }
    }

    /// <summary>Gets or sets the notification severity.</summary>
    [Description("Gets or sets the notification severity.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(InfoBarSeverity.Informational)]
    public InfoBarSeverity Severity
    {
        get => _severity;
        set
        {
            if (_severity != value)
            {
                _severity = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the confirm button label. Set to <see langword="null"/> or empty to hide the button.</summary>
    [Description("Gets or sets the confirm button label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ConfirmText
    {
        get => _confirmText;
        set
        {
            if (_confirmText != value)
            {
                _confirmText = value;
                UpdateLayout();
            }
        }
    }

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventHandler<bool>? OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label. Set to <see langword="null"/> or empty to hide the button.</summary>
    [Description("Gets or sets the cancel button label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? CancelText
    {
        get => _cancelText;
        set
        {
            if (_cancelText != value)
            {
                _cancelText = value;
                UpdateLayout();
            }
        }
    }

    /// <summary>Gets or sets the callback invoked when the cancel button is clicked.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventHandler<bool>? OnCancel { get; set; }

    /// <summary>Gets or sets whether the notification can be dismissed.</summary>
    [Description("Gets or sets whether the notification can be dismissed.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool Closable
    {
        get => _closable;
        set
        {
            if (_closable != value)
            {
                _closable = value;
                UpdateLayout();
            }
        }
    }

    /// <summary>Gets or sets whether the notification is open.</summary>
    [Description("Gets or sets whether the notification is open.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public bool IsOpen
    {
        get => _isOpen;
        set
        {
            if (_isOpen != value)
            {
                _isOpen = value;
                Visible = value;
                if (value)
                {
                    BringToFront();
                    if (!_hovered)
                    {
                        StartTimeout();
                    }
                }
                else
                {
                    _autoDismissTimer.Stop();
                }

                IsOpenChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>Gets a value indicating whether at least one action button is visible.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool HasActions => !string.IsNullOrEmpty(_confirmText) || !string.IsNullOrEmpty(_cancelText);

    /// <summary>Raised when <see cref="IsOpen"/> changes.</summary>
    public event EventHandler? IsOpenChanged;

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds. A value of 0 or less disables auto-dismiss.</summary>
    [Description("Gets or sets the auto-dismiss timeout in milliseconds.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(5000)]
    public int Timeout
    {
        get => _timeout;
        set
        {
            if (_timeout != value)
            {
                _timeout = value;
                if (_isOpen && !_hovered)
                {
                    StartTimeout();
                }
            }
        }
    }

    /// <summary>Initializes a new instance of the <see cref="Notification"/> class.</summary>
    public Notification()
    {
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw
            | ControlStyles.SupportsTransparentBackColor,
            true);
        BackColor = Color.Transparent;
        TabStop = false;
        MinimumSize = new Size(280, 0);
        Size = new Size(380, MinimumToastHeight);
        Visible = false;

        _confirmButton.Text = _confirmText ?? "Aceptar";
        _confirmButton.Variant = ButtonVariant.Primary;
        _confirmButton.Size = new Size(ActionMinWidth, ActionHeight);
        _confirmButton.Click += (_, _) =>
        {
            if (!_isOpen)
            {
                return;
            }

            OnConfirm?.Invoke(this, true);
            IsOpen = false;
        };

        _cancelButton.Text = _cancelText ?? "Cancelar";
        _cancelButton.Variant = ButtonVariant.Outline;
        _cancelButton.Size = new Size(ActionMinWidth, ActionHeight);
        _cancelButton.Click += (_, _) =>
        {
            if (!_isOpen)
            {
                return;
            }

            OnCancel?.Invoke(this, false);
            IsOpen = false;
        };

        _closeButton.Text = "✕";
        _closeButton.Variant = ButtonVariant.Ghost;
        _closeButton.Size = new Size(CloseButtonSize, CloseButtonSize);
        _closeButton.Click += (_, _) =>
        {
            if (!_isOpen || !_closable)
            {
                return;
            }

            IsOpen = false;
        };

        foreach (Control child in new Control[] { _confirmButton, _cancelButton, _closeButton })
        {
            child.MouseEnter += (_, _) => SetHovered(true);
            child.MouseLeave += (_, _) => SetHovered(false);
        }

        Controls.Add(_confirmButton);
        Controls.Add(_cancelButton);
        Controls.Add(_closeButton);

        _autoDismissTimer.Tick += (_, _) =>
        {
            _autoDismissTimer.Stop();
            IsOpen = false;
        };

        EnabledChanged += (_, _) => Invalidate();
        UpdateLayout();
    }

    private void StartTimeout()
    {
        _autoDismissTimer.Stop();
        if (_timeout > 0)
        {
            _autoDismissTimer.Interval = _timeout;
            _autoDismissTimer.Start();
        }
    }

    private void SetHovered(bool hovered)
    {
        if (hovered)
        {
            _hovered = true;
            _autoDismissTimer.Stop();
            return;
        }

        if (ClientRectangle.Contains(PointToClient(Cursor.Position)))
        {
            return;
        }

        _hovered = false;
        if (_isOpen)
        {
            StartTimeout();
        }
    }

    private NotificationLayout CalculateLayout(int width, int height)
    {
        using var titleFont = new Font(Font, FontStyle.Bold);
        bool hasTitle = !string.IsNullOrEmpty(_title);
        bool hasMessage = !string.IsNullOrEmpty(_message);
        bool hasClose = _closable;
        bool showConfirm = !string.IsNullOrEmpty(_confirmText);
        bool showCancel = !string.IsNullOrEmpty(_cancelText);
        bool hasActions = showConfirm || showCancel;

        Rectangle iconRect = (hasTitle || hasMessage)
            ? new Rectangle(SidePadding, TopPadding, IconSize, IconSize)
            : Rectangle.Empty;

        int textLeft = SidePadding + IconSize + IconGap;
        int textRight = Math.Max(textLeft + 20, width - SidePadding);
        int titleWidth = Math.Max(20, textRight - textLeft - (hasClose ? CloseButtonSize + 8 : 0));

        int top = TopPadding;
        Rectangle titleRect = Rectangle.Empty;
        if (hasTitle)
        {
            Size measured = TextRenderer.MeasureText(
                _title,
                titleFont,
                new Size(titleWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            int titleHeight = Math.Max(titleFont.Height, measured.Height);
            titleRect = new Rectangle(textLeft, top, titleWidth, titleHeight);
            top += titleHeight + (hasMessage ? 4 : 0);
        }

        Rectangle messageRect = Rectangle.Empty;
        int messageWidth = Math.Max(20, textRight - textLeft);
        int textBottom = top;
        if (hasMessage)
        {
            Size measured = TextRenderer.MeasureText(
                _message,
                Font,
                new Size(messageWidth, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            int messageHeight = Math.Max(Font.Height, measured.Height);
            messageRect = new Rectangle(textLeft, top, messageWidth, messageHeight);
            textBottom = top + messageHeight;
        }

        int contentBottom;
        if (hasTitle || hasMessage)
        {
            contentBottom = Math.Max(textBottom, iconRect.Bottom);
        }
        else
        {
            contentBottom = TopPadding;
        }

        Rectangle confirmRect = Rectangle.Empty;
        Rectangle cancelRect = Rectangle.Empty;
        int bottom = contentBottom + BottomPadding;
        if (hasActions)
        {
            int actionsTop = contentBottom + 12;
            if (showConfirm)
            {
                int confirmWidth = Math.Max(
                    ActionMinWidth,
                    TextRenderer.MeasureText(_confirmText, Font).Width + 28);
                confirmRect = new Rectangle(width - SidePadding - confirmWidth, actionsTop, confirmWidth, ActionHeight);
            }

            if (showCancel)
            {
                int cancelWidth = Math.Max(
                    ActionMinWidth,
                    TextRenderer.MeasureText(_cancelText, Font).Width + 28);
                int cancelRight = showConfirm ? confirmRect.Left - ActionGap : width - SidePadding;
                cancelRect = new Rectangle(cancelRight - cancelWidth, actionsTop, cancelWidth, ActionHeight);
            }

            bottom = actionsTop + ActionHeight + BottomPadding;
        }

        Rectangle closeRect = hasClose
            ? new Rectangle(width - SidePadding - CloseButtonSize + 6, TopPadding - 4, CloseButtonSize, CloseButtonSize)
            : Rectangle.Empty;

        int totalHeight = Math.Max(MinimumToastHeight, Math.Max(bottom, height));
        return new NotificationLayout(
            iconRect,
            titleRect,
            messageRect,
            confirmRect,
            cancelRect,
            closeRect,
            hasTitle,
            hasMessage,
            hasActions,
            totalHeight);
    }

    private void UpdateLayout()
    {
        if (_layingOut)
        {
            return;
        }

        _layingOut = true;
        try
        {
            int width = Math.Max(1, Width);
            NotificationLayout layout = CalculateLayout(width, 0);
            if (Height != layout.TotalHeight)
            {
                Height = layout.TotalHeight;
            }

            _closeButton.Visible = _closable;
            if (_closable)
            {
                _closeButton.Bounds = layout.CloseRect;
            }

            bool showConfirm = !string.IsNullOrEmpty(_confirmText);
            bool showCancel = !string.IsNullOrEmpty(_cancelText);

            _confirmButton.Visible = showConfirm;
            if (showConfirm)
            {
                _confirmButton.Text = _confirmText ?? string.Empty;
                _confirmButton.Bounds = layout.ConfirmRect;
            }

            _cancelButton.Visible = showCancel;
            if (showCancel)
            {
                _cancelButton.Text = _cancelText ?? string.Empty;
                _cancelButton.Bounds = layout.CancelRect;
            }
        }
        finally
        {
            _layingOut = false;
        }

        Invalidate();
    }

    private (Color Accent, Color Container, Color OnContainer) GetSeverityColors(bool enabled)
    {
        if (!enabled)
        {
            return (BasaltoTheme.BorderHairline, BasaltoTheme.SurfaceSunken, BasaltoTheme.OnSurfaceDisabled);
        }

        return _severity switch
        {
            InfoBarSeverity.Success => (BasaltoTheme.SuccessDefault, BasaltoTheme.SuccessContainer, BasaltoTheme.SuccessOnContainer),
            InfoBarSeverity.Warning => (BasaltoTheme.WarningDefault, BasaltoTheme.WarningContainer, BasaltoTheme.WarningOnContainer),
            InfoBarSeverity.Error => (BasaltoTheme.DangerDefault, BasaltoTheme.DangerContainer, BasaltoTheme.DangerOnContainer),
            _ => (BasaltoTheme.InfoDefault, BasaltoTheme.InfoContainer, BasaltoTheme.InfoOnContainer),
        };
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        SetHovered(true);
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        SetHovered(false);
    }

    /// <inheritdoc />
    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateLayout();
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        bool enabled = Enabled;
        NotificationLayout layout = CalculateLayout(Math.Max(1, Width), 0);
        var colors = GetSeverityColors(enabled);
        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = enabled ? BasaltoTheme.BorderControl : BasaltoTheme.BorderHairline;
        Color titleColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        Color messageColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;

        using GraphicsPath cardPath = CreateRoundedRectanglePath(bounds, ToastRadius);
        using (var brush = new SolidBrush(backColor))
        {
            graphics.FillPath(brush, cardPath);
        }

        GraphicsState state = graphics.Save();
        graphics.SetClip(cardPath);
        using (var accentBrush = new SolidBrush(colors.Accent))
        {
            graphics.FillRectangle(accentBrush, bounds.X, bounds.Y, AccentWidth, bounds.Height);
        }

        graphics.Restore(state);

        using (var borderPen = new Pen(borderColor, 1f))
        {
            graphics.DrawPath(borderPen, cardPath);
        }

        if (layout.HasTitle || layout.HasMessage)
        {
            DrawSeverityIcon(graphics, layout.IconRect, _severity, colors.Container, colors.OnContainer);
        }

        using var titleFont = new Font(Font, FontStyle.Bold);
        if (layout.HasTitle)
        {
            TextRenderer.DrawText(
                graphics,
                _title,
                titleFont,
                layout.TitleRect,
                titleColor,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
        }

        if (layout.HasMessage)
        {
            TextRenderer.DrawText(
                graphics,
                _message,
                Font,
                layout.MessageRect,
                messageColor,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
        }
    }

    private static void DrawSeverityIcon(
        Graphics graphics,
        Rectangle bounds,
        InfoBarSeverity severity,
        Color containerColor,
        Color glyphColor)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
        {
            return;
        }

        using (var circleBrush = new SolidBrush(containerColor))
        {
            graphics.FillEllipse(circleBrush, bounds);
        }

        using var pen = new Pen(glyphColor, 2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };

        float left = bounds.X;
        float top = bounds.Y;
        float width = bounds.Width;
        float height = bounds.Height;
        float centerX = left + (width / 2f);

        switch (severity)
        {
            case InfoBarSeverity.Success:
                graphics.DrawLines(
                    pen,
                    [
                        new PointF(left + (width * 0.28f), top + (height * 0.52f)),
                        new PointF(left + (width * 0.43f), top + (height * 0.67f)),
                        new PointF(left + (width * 0.72f), top + (height * 0.36f)),
                    ]);
                break;

            case InfoBarSeverity.Error:
                graphics.DrawLine(
                    pen,
                    left + (width * 0.34f),
                    top + (height * 0.34f),
                    left + (width * 0.66f),
                    top + (height * 0.66f));
                graphics.DrawLine(
                    pen,
                    left + (width * 0.66f),
                    top + (height * 0.34f),
                    left + (width * 0.34f),
                    top + (height * 0.66f));
                break;

            case InfoBarSeverity.Warning:
                graphics.DrawPolygon(
                    pen,
                    [
                        new PointF(centerX, top + (height * 0.24f)),
                        new PointF(left + (width * 0.78f), top + (height * 0.74f)),
                        new PointF(left + (width * 0.22f), top + (height * 0.74f)),
                    ]);
                graphics.DrawLine(
                    pen,
                    centerX,
                    top + (height * 0.42f),
                    centerX,
                    top + (height * 0.57f));
                using (var dotBrush = new SolidBrush(glyphColor))
                {
                    graphics.FillEllipse(dotBrush, centerX - 1.2f, top + (height * 0.64f), 2.4f, 2.4f);
                }

                break;

            default:
                using (var dotBrush = new SolidBrush(glyphColor))
                {
                    graphics.FillEllipse(dotBrush, centerX - 1.3f, top + (height * 0.28f), 2.6f, 2.6f);
                }

                graphics.DrawLine(
                    pen,
                    centerX,
                    top + (height * 0.44f),
                    centerX,
                    top + (height * 0.72f));
                break;
        }
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Max(2, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _confirmButton.Enabled = Enabled;
        _cancelButton.Enabled = Enabled;
        _closeButton.Enabled = Enabled;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _autoDismissTimer.Dispose();
        }

        base.Dispose(disposing);
    }
}
