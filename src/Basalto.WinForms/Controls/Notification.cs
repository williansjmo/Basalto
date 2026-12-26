using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A notification toast with title, message, optional actions and Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A notification toast with title, message, optional actions and Basalto styling.")]
public class Notification : Control
{
    private string? _title;
    private string? _message;
    private string? _confirmText = "Aceptar";
    private string? _cancelText = "Cancelar";
    private bool _isOpen;
    private bool _closable = true;
    private int _timeout = 5000;
    private readonly Label _titleLabel = new();
    private readonly Label _messageLabel = new();
    private readonly Button _confirmButton = new();
    private readonly Button _cancelButton = new();
    private readonly Button _closeButton = new();
    private readonly System.Windows.Forms.Timer _autoDismissTimer = new();

    /// <summary>Gets or sets the notification title.</summary>
    [Description("Gets or sets the notification title.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title
    {
        get => _title;
        set
        {
            _title = value;
            _titleLabel.Text = value ?? string.Empty;
            _titleLabel.Visible = !string.IsNullOrEmpty(value);
            Invalidate();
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
            _message = value;
            _messageLabel.Text = value ?? string.Empty;
            Invalidate();
        }
    }

    /// <summary>Gets or sets the confirm button label.</summary>
    [Description("Gets or sets the confirm button label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ConfirmText
    {
        get => _confirmText;
        set
        {
            _confirmText = value;
            _confirmButton.Text = value ?? string.Empty;
            _confirmButton.Visible = !string.IsNullOrEmpty(value);
            Invalidate();
        }
    }

    /// <summary>Gets or sets the callback invoked when the confirm button is clicked.</summary>
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public EventHandler<bool>? OnConfirm { get; set; }

    /// <summary>Gets or sets the cancel button label.</summary>
    [Description("Gets or sets the cancel button label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? CancelText
    {
        get => _cancelText;
        set
        {
            _cancelText = value;
            _cancelButton.Text = value ?? string.Empty;
            _cancelButton.Visible = !string.IsNullOrEmpty(value);
            Invalidate();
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
            _closable = value;
            _closeButton.Visible = value;
            Invalidate();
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
                    StartTimeout();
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
                if (_isOpen)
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
        TabStop = true;
        MinimumSize = new Size(320, 120);
        Size = new Size(380, 140);
        Visible = false;

        _titleLabel.Font = new Font(Font, FontStyle.Bold);
        _titleLabel.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _titleLabel.AutoSize = false;
        _titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        _titleLabel.Dock = DockStyle.Fill;
        _titleLabel.Padding = new Padding(0, 4, 8, 0);
        _titleLabel.Visible = false;

        _messageLabel.AutoSize = false;
        _messageLabel.TextAlign = ContentAlignment.TopLeft;
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Padding = new Padding(0, 4, 8, 0);
        _messageLabel.ForeColor = BasaltoTheme.OnSurfaceSecondary;

        _confirmButton.Text = ConfirmText ?? "Aceptar";
        _confirmButton.Variant = ButtonVariant.Primary;
        _confirmButton.Width = 88;
        _confirmButton.Height = 36;
        _confirmButton.Size = new Size(88, 36);
        _confirmButton.Click += (_, _) =>
        {
            OnConfirm?.Invoke(this, true);
            IsOpen = false;
        };

        _cancelButton.Text = CancelText ?? "Cancelar";
        _cancelButton.Variant = ButtonVariant.Outline;
        _cancelButton.Size = new Size(88, 36);
        _cancelButton.Margin = new Padding(0, 0, 8, 0);
        _cancelButton.Click += (_, _) =>
        {
            OnCancel?.Invoke(this, false);
            IsOpen = false;
        };

        _closeButton.Text = "✕";
        _closeButton.Variant = ButtonVariant.Ghost;
        _closeButton.Size = new Size(32, 32);
        _closeButton.Visible = Closable;
        _closeButton.Click += (_, _) => IsOpen = false;

        _autoDismissTimer.Tick += (_, _) =>
        {
            _autoDismissTimer.Stop();
            IsOpen = false;
        };

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(16, 8, 8, 0),
            BackColor = Color.Transparent,
        };
        headerPanel.Controls.Add(_titleLabel);
        headerPanel.Controls.Add(_closeButton);
        _closeButton.Dock = DockStyle.Right;

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16, 4, 16, 4),
            BackColor = Color.Transparent,
        };
        contentPanel.Controls.Add(_messageLabel);

        var buttonsPanel = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            AutoSize = true,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(16, 4, 16, 12),
            BackColor = Color.Transparent,
        };
        buttonsPanel.Controls.Add(_confirmButton);
        buttonsPanel.Controls.Add(_cancelButton);

        var inputContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
        };
        inputContainer.Controls.Add(contentPanel);
        inputContainer.Controls.Add(headerPanel);
        inputContainer.Controls.Add(buttonsPanel);

        Controls.Add(inputContainer);
        EnabledChanged += (_, _) => Invalidate();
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

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        bool enabled = Enabled;
        Color backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color borderColor = !enabled ? BasaltoTheme.BorderHairline : BasaltoTheme.BorderControl;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, 1);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);

        // Accent bar on the left
        Rectangle accent = new(bounds.X + 1, bounds.Y + 10, 3, Math.Max(0, bounds.Height - 20));
        using var accentBrush = new SolidBrush(enabled ? BasaltoTheme.AccentDefault : BasaltoTheme.BorderHairline);
        graphics.FillRectangle(accentBrush, accent);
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

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        _confirmButton.Enabled = Enabled;
        _cancelButton.Enabled = Enabled;
        _closeButton.Enabled = Enabled;
        _titleLabel.Enabled = Enabled;
        _messageLabel.Enabled = Enabled;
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
