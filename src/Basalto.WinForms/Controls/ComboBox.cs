using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A styled combo box for single selection from a list, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A styled combo box for single selection from a list, painted with Basalto styling.")]
public class ComboBox : Control
{
    private const int LabelHeight = 20;
    private const int MessageHeight = 18;

    private readonly ComboBoxItemCollection items = [];
    private string? label;
    private string? helperText;
    private string? errorText;
    private string? placeholder = "Seleccionar...";
    private Core.Controls.ComboBoxSize comboBoxSize = Core.Controls.ComboBoxSize.Medium;
    private bool required;
    private bool readOnly;
    private bool hovered;
    private bool dropDownOpen;
    private int selectedIndex = -1;
    private ToolStripDropDown? popup;

    /// <summary>Gets the collection of items displayed by the combo box.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public ComboBoxItemCollection Items => items;

    /// <summary>Gets or sets the label text.</summary>
    [Description("Gets or sets the label text.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Label
    {
        get => label;
        set
        {
            if (label != value)
            {
                label = value;
                UpdateMinimumHeight();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the helper text shown below the input.</summary>
    [Description("Gets or sets the helper text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? HelperText
    {
        get => helperText;
        set
        {
            if (helperText != value)
            {
                helperText = value;
                UpdateMinimumHeight();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the error text shown below the input.</summary>
    [Description("Gets or sets the error text shown below the input.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? ErrorText
    {
        get => errorText;
        set
        {
            if (errorText != value)
            {
                errorText = value;
                UpdateMinimumHeight();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the placeholder text shown when no item is selected.</summary>
    [Description("Gets or sets the placeholder text shown when no item is selected.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? Placeholder
    {
        get => placeholder;
        set
        {
            if (placeholder != value)
            {
                placeholder = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the size variant.</summary>
    [Description("Gets or sets the size variant.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public Core.Controls.ComboBoxSize ComboBoxSizeMode
    {
        get => comboBoxSize;
        set
        {
            if (comboBoxSize != value)
            {
                comboBoxSize = value;
                UpdateMinimumHeight();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether a selection is required.</summary>
    [Description("Gets or sets whether a selection is required.")]
    [DefaultValue(false)]
    public bool Required
    {
        get => required;
        set
        {
            if (required != value)
            {
                required = value;
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets whether the combo box is read-only.</summary>
    [Description("Gets or sets whether the combo box is read-only.")]
    [DefaultValue(false)]
    public bool IsReadOnly
    {
        get => readOnly;
        set
        {
            if (readOnly != value)
            {
                readOnly = value;
                UpdateCursor();
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the selected item index.</summary>
    [Description("Gets or sets the selected item index.")]
    [DefaultValue(-1)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public int SelectedIndex
    {
        get => selectedIndex;
        set
        {
            int clamped = value < -1 || value >= items.Count ? -1 : value;
            if (selectedIndex != clamped)
            {
                selectedIndex = clamped;
                SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
                Invalidate();
            }
        }
    }

    /// <summary>Gets or sets the selected item.</summary>
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public object? SelectedItem
    {
        get => selectedIndex >= 0 && selectedIndex < items.Count ? items[selectedIndex] : null;
        set => SelectedIndex = value is null ? -1 : items.IndexOf(value);
    }

    /// <summary>Raised when <see cref="SelectedIndex"/> changes.</summary>
    public event EventHandler? SelectedIndexChanged;

    /// <summary>Initializes a new instance of the <see cref="ComboBox"/> class.</summary>
    public ComboBox()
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
        AccessibleRole = AccessibleRole.ComboBox;
        Cursor = Cursors.Hand;
        UpdateMinimumHeight();
        Size = new Size(240, GetFieldHeight());
        EnabledChanged += (_, _) =>
        {
            UpdateCursor();
            Invalidate();
        };
    }

    private int GetFieldHeight() => comboBoxSize switch
    {
        Core.Controls.ComboBoxSize.Small => 32,
        Core.Controls.ComboBoxSize.Large => 48,
        _ => 40,
    };

    private int TopOffset => string.IsNullOrEmpty(label) ? 0 : LabelHeight;

    private int BottomOffset => string.IsNullOrEmpty(helperText) && string.IsNullOrEmpty(errorText) ? 0 : MessageHeight;

    private void UpdateMinimumHeight()
    {
        int height = TopOffset + GetFieldHeight() + BottomOffset;
        MinimumSize = new Size(0, height);
        if (Height < height)
        {
            Height = height;
        }
    }

    private void UpdateCursor()
    {
        Cursor = Enabled && !readOnly ? Cursors.Hand : Cursors.Default;
    }

    private Rectangle GetFieldBounds()
    {
        Rectangle bounds = ClientRectangle;
        bounds.Y += TopOffset;
        bounds.Height = Math.Min(GetFieldHeight(), bounds.Height);
        bounds.Inflate(-1, 0);
        return bounds;
    }

    /// <inheritdoc />
    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        Focus();
        if (!dropDownOpen)
        {
            OpenPopup();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseEnter(EventArgs e)
    {
        base.OnMouseEnter(e);
        hovered = true;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hovered = false;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnGotFocus(EventArgs e)
    {
        base.OnGotFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnLostFocus(EventArgs e)
    {
        base.OnLostFocus(e);
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnEnabledChanged(EventArgs e)
    {
        base.OnEnabledChanged(e);
        if (!Enabled)
        {
            ClosePopup();
        }

        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!Enabled)
        {
            return;
        }

        switch (e.KeyCode)
        {
            case Keys.Down when e.Alt:
            case Keys.F4:
                if (dropDownOpen)
                {
                    ClosePopup();
                }
                else
                {
                    OpenPopup();
                }

                e.Handled = true;
                break;
            case Keys.Down:
                MoveSelection(1);
                e.Handled = true;
                break;
            case Keys.Up:
                MoveSelection(-1);
                e.Handled = true;
                break;
            case Keys.Home:
                if (items.Count > 0)
                {
                    SelectedIndex = 0;
                    e.Handled = true;
                }

                break;
            case Keys.End:
                if (items.Count > 0)
                {
                    SelectedIndex = items.Count - 1;
                    e.Handled = true;
                }

                break;
            case Keys.Escape when dropDownOpen:
                ClosePopup();
                e.Handled = true;
                break;
        }
    }

    private void MoveSelection(int delta)
    {
        if (items.Count == 0)
        {
            return;
        }

        int next = selectedIndex < 0 ? (delta > 0 ? 0 : items.Count - 1) : selectedIndex + delta;
        next = Math.Clamp(next, 0, items.Count - 1);
        SelectedIndex = next;
    }

    private void OpenPopup()
    {
        if (!Enabled || readOnly || items.Count == 0)
        {
            return;
        }

        var list = new ListBox
        {
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = 34,
            BorderStyle = BorderStyle.None,
            BackColor = BasaltoTheme.SurfaceRaised,
            ForeColor = BasaltoTheme.OnSurfacePrimary,
            Font = Font,
            IntegralHeight = false,
            TabStop = false,
        };
        foreach (object item in items)
        {
            list.Items.Add(item);
        }

        list.DrawItem += (_, args) =>
        {
            if (args.Index < 0)
            {
                return;
            }

            bool selected = (args.State & DrawItemState.Selected) != 0;
            using var background = new SolidBrush(selected ? BasaltoTheme.SelectionContainer : BasaltoTheme.SurfaceRaised);
            args.Graphics.FillRectangle(background, args.Bounds);
            string text = list.Items[args.Index]?.ToString() ?? string.Empty;
            TextRenderer.DrawText(
                args.Graphics,
                text,
                args.Font ?? Font,
                new Rectangle(args.Bounds.X + 10, args.Bounds.Y, args.Bounds.Width - 20, args.Bounds.Height),
                selected ? BasaltoTheme.SelectionOnContainer : BasaltoTheme.OnSurfacePrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
        list.MouseUp += (_, args) =>
        {
            int index = list.IndexFromPoint(args.Location);
            if (index >= 0)
            {
                SelectedIndex = index;
            }

            ClosePopup();
        };

        Rectangle field = GetFieldBounds();
        int listHeight = Math.Min(34 * items.Count + 4, 240);
        popup = new ToolStripDropDown
        {
            AutoSize = false,
            Size = new Size(Math.Max(120, field.Width + 2), listHeight + 8),
            Padding = new Padding(2),
            Margin = Padding.Empty,
            BackColor = BasaltoTheme.BorderControl,
        };
        var host = new ToolStripControlHost(list)
        {
            Margin = Padding.Empty,
            Padding = Padding.Empty,
            AutoSize = false,
            Size = new Size(Math.Max(116, field.Width - 2), listHeight),
        };
        popup.Items.Add(host);
        popup.Closed += (_, _) =>
        {
            dropDownOpen = false;
            popup = null;
            Invalidate();
        };
        if (selectedIndex >= 0 && selectedIndex < list.Items.Count)
        {
            list.SelectedIndex = selectedIndex;
        }

        popup.Show(this, new Point(field.Left, field.Bottom + 4));
        dropDownOpen = true;
        Invalidate();
    }

    private void ClosePopup()
    {
        if (popup is not null)
        {
            popup.Close();
            popup = null;
            dropDownOpen = false;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        bool hasError = !string.IsNullOrEmpty(errorText);
        bool focused = Focused;
        Color textColor = enabled ? BasaltoTheme.OnSurfacePrimary : BasaltoTheme.OnSurfaceDisabled;
        Color secondaryColor = enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled;

        if (!string.IsNullOrEmpty(label))
        {
            string labelText = required ? $"{label} *" : label;
            using var labelFont = new Font(Font, FontStyle.Bold);
            TextRenderer.DrawText(
                graphics,
                labelText,
                labelFont,
                new Rectangle(0, 0, Width, LabelHeight),
                textColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }

        Rectangle field = GetFieldBounds();
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color border = !enabled
            ? BasaltoTheme.BorderHairline
            : hasError
                ? BasaltoTheme.DangerDefault
                : focused
                    ? BasaltoTheme.FocusRing
                    : hovered ? BasaltoTheme.BorderStrong : BasaltoTheme.BorderControl;

        using (var path = CreateRoundedRectanglePath(field, 10))
        using (var brush = new SolidBrush(surface))
        using (var pen = new Pen(border, hasError || focused ? 2f : 1f))
        {
            graphics.FillPath(brush, path);
            graphics.DrawPath(pen, path);
        }

        string display = SelectedItem?.ToString() ?? placeholder ?? string.Empty;
        bool hasSelection = selectedIndex >= 0 && selectedIndex < items.Count;
        Rectangle textRect = new(field.X + 10, field.Y, field.Width - 44, field.Height);
        TextRenderer.DrawText(
            graphics,
            display,
            Font,
            textRect,
            hasSelection && enabled ? textColor : secondaryColor,
            TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

        int chevronX = field.Right - 22;
        int chevronY = field.Y + (field.Height / 2);
        using var chevronPen = new Pen(enabled ? BasaltoTheme.OnSurfaceSecondary : BasaltoTheme.OnSurfaceDisabled, 2f)
        {
            StartCap = LineCap.Round,
            EndCap = LineCap.Round,
            LineJoin = LineJoin.Round,
        };
        if (dropDownOpen)
        {
            graphics.DrawLines(chevronPen,
            [
                new Point(chevronX, chevronY + 2),
                new Point(chevronX + 4, chevronY - 2),
                new Point(chevronX + 8, chevronY + 2),
            ]);
        }
        else
        {
            graphics.DrawLines(chevronPen,
            [
                new Point(chevronX, chevronY - 2),
                new Point(chevronX + 4, chevronY + 2),
                new Point(chevronX + 8, chevronY - 2),
            ]);
        }

        string? message = hasError ? errorText : helperText;
        if (!string.IsNullOrEmpty(message))
        {
            using var helperFont = new Font(Font.FontFamily, 9f);
            TextRenderer.DrawText(
                graphics,
                message,
                helperFont,
                new Rectangle(0, Height - MessageHeight, Width, MessageHeight),
                hasError
                    ? (enabled ? BasaltoTheme.DangerDefault : BasaltoTheme.OnSurfaceDisabled)
                    : secondaryColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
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
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ClosePopup();
        }

        base.Dispose(disposing);
    }
}

/// <summary>
/// Mutable ordered collection of items displayed by <see cref="ComboBox"/>.
/// </summary>
public sealed class ComboBoxItemCollection : IList<object>
{
    private readonly List<object> inner = [];

    /// <summary>Gets the number of items in the collection.</summary>
    public int Count => inner.Count;

    /// <summary>Gets a value indicating whether the collection is read-only.</summary>
    public bool IsReadOnly => false;

    /// <summary>Gets or sets the item at the specified index.</summary>
    /// <param name="index">Zero-based item index.</param>
    public object this[int index]
    {
        get => inner[index];
        set => inner[index] = value;
    }

    /// <summary>Adds a range of items to the collection.</summary>
    /// <param name="values">Items to append.</param>
    public void AddRange(IEnumerable<object> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        inner.AddRange(values);
    }

    /// <summary>Adds a range of items to the collection.</summary>
    /// <param name="values">Items to append.</param>
    public void AddRange(params object[] values) => AddRange((IEnumerable<object>)values);

    /// <inheritdoc />
    public void Add(object item) => inner.Add(item);

    /// <inheritdoc />
    public void Clear() => inner.Clear();

    /// <inheritdoc />
    public bool Contains(object item) => inner.Contains(item);

    /// <inheritdoc />
    public void CopyTo(object[] array, int arrayIndex) => inner.CopyTo(array, arrayIndex);

    /// <inheritdoc />
    public IEnumerator<object> GetEnumerator() => inner.GetEnumerator();

    /// <inheritdoc />
    public int IndexOf(object item) => inner.IndexOf(item);

    /// <inheritdoc />
    public void Insert(int index, object item) => inner.Insert(index, item);

    /// <inheritdoc />
    public bool Remove(object item) => inner.Remove(item);

    /// <inheritdoc />
    public void RemoveAt(int index) => inner.RemoveAt(index);

    IEnumerator IEnumerable.GetEnumerator() => inner.GetEnumerator();
}
