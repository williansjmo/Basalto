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
    private readonly Label _titleLabel = new();
    private readonly Label _messageLabel = new();
    private readonly Button _confirmButton = new();
    private readonly Button _cancelButton = new();
    private readonly Button _closeButton = new();
    private readonly System.Windows.Forms.Timer _autoDismissTimer = new();

    /// <summary>Gets or sets the dialog title.</summary>
    [Description("Gets or sets the dialog title.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Title
    {
        get => _title;
        set
        {
            _title = value;
            _titleLabel.Text = value;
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
            _messageLabel.Text = value;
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
            _confirmButton.Text = value;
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
            _cancelButton.Text = value;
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
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the auto-dismiss timeout in milliseconds.</summary>
    [Description("Gets or sets the auto-dismiss timeout in milliseconds.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int Timeout { get; set; } = 5000;

    /// <summary>Initializes a new instance of the <see cref="Notification"/> class.</summary>
    public Notification()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        TabStop = true;
        MinimumSize = new Size(340, 80);
        Size = new Size(340, 80);
        Visible = false;

        _titleLabel.Font = new Font(Font, FontStyle.Bold);
        _titleLabel.ForeColor = BasaltoTheme.OnSurfacePrimary;
        _titleLabel.AutoSize = false;
        _titleLabel.TextAlign = ContentAlignment.MiddleLeft;
        _titleLabel.Dock = DockStyle.Top;
        _titleLabel.Height = 30;
        _titleLabel.Padding = new Padding(12, 8, 8, 0);

        _messageLabel.AutoSize = false;
        _messageLabel.TextAlign = ContentAlignment.MiddleLeft;
        _messageLabel.Dock = DockStyle.Fill;
        _messageLabel.Padding = new Padding(12, 0, 12, 8);
        _messageLabel.ForeColor = BasaltoTheme.OnSurfacePrimary;

        _confirmButton.Text = ConfirmText ?? "Aceptar";
        _confirmButton.FlatStyle = FlatStyle.Flat;
        _confirmButton.FlatAppearance.BorderSize = 0;
        _confirmButton.Width = 80;
        _confirmButton.Height = 32;
        _confirmButton.Cursor = Cursors.Hand;
        _confirmButton.Click += (_, _) =>
        {
            OnConfirm?.Invoke(this, true);
            IsOpen = false;
        };

        _cancelButton.Text = CancelText ?? "Cancelar";
        _cancelButton.FlatStyle = FlatStyle.Flat;
        _cancelButton.FlatAppearance.BorderSize = 0;
        _cancelButton.Width = 80;
        _cancelButton.Height = 32;
        _cancelButton.Cursor = Cursors.Hand;
        _cancelButton.Click += (_, _) =>
        {
            OnCancel?.Invoke(this, false);
            IsOpen = false;
        };

        _closeButton.Text = "✕";
        _closeButton.FlatStyle = FlatStyle.Flat;
        _closeButton.FlatAppearance.BorderSize = 0;
        _closeButton.Width = 32;
        _closeButton.Height = 32;
        _closeButton.Cursor = Cursors.Hand;
        _closeButton.Visible = Closable;
        _closeButton.Click += (_, _) => IsOpen = false;

        _autoDismissTimer.Interval = Timeout;
        _autoDismissTimer.Tick += (_, _) => IsOpen = false;

        var headerPanel = new Panel
        {
            Dock = DockStyle.Top,
            Height = 40,
            Padding = new Padding(12, 8, 8, 0),
            BackColor = Color.Transparent,
        };
        headerPanel.Controls.Add(_titleLabel);
        headerPanel.Controls.Add(_closeButton);

        var contentPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 8, 12, 8),
            BackColor = Color.Transparent,
        };
        contentPanel.Controls.Add(_messageLabel);

        var buttonsPanel = new Panel
        {
            Dock = DockStyle.Bottom,
            Height = 40,
            Padding = new Padding(12, 8, 8, 8),
            BackColor = Color.Transparent,
        };
        buttonsPanel.Controls.Add(_cancelButton);
        buttonsPanel.Controls.Add(_confirmButton);

        var displayPanel = new Panel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(12, 0, 12, 8),
            BackColor = Color.Transparent,
        };
        displayPanel.Controls.Add(headerPanel);
        displayPanel.Controls.Add(contentPanel);

        var inputContainer = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.Transparent,
        };
        inputContainer.Controls.Add(displayPanel);

        Controls.Add(inputContainer);

        UpdateLayout();
        EnabledChanged += (_, _) => Invalidate();
    }

    private void UpdateLayout()
    {
        _confirmButton.Height = 40;
        _cancelButton.Height = 40;
        _closeButton.Height = 40;
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        var bounds = ClientRectangle;
        bounds.Inflate(-1, -1);

        var enabled = Enabled;
        var backColor = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        var borderColor = !enabled ? BasaltoTheme.BorderHairline : BasaltoTheme.BorderControl;

        using var path = CreateRoundedRectanglePath(bounds, 10);
        using var brush = new SolidBrush(backColor);
        using var pen = new Pen(borderColor, 1);
        graphics.FillPath(brush, path);
        graphics.DrawPath(pen, path);
    }

    private static GraphicsPath CreateRoundedRectanglePath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        var diameter = radius * 2;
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
}
