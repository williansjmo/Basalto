using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using Basalto.Core.Controls;

namespace Basalto.WinForms.Controls;

/// <summary>
/// A tab bar with an active tab indicator, painted with Basalto styling.
/// </summary>
[ToolboxItem(true)]
[Description("A tab bar with an active tab indicator, painted with Basalto styling.")]
public class Tabs : Control
{
    private const int TabHeight = 40;
    private const int VerticalTabHeight = 36;
    private const int TabPaddingInline = 16;
    private const int TabGap = 4;
    private const int IndicatorHeight = 3;
    private const int TabCornerRadius = 6;

    private readonly ObservableCollection<string> _items = [];
    private readonly List<Rectangle> _tabBounds = [];
    private string? _selectedValue;
    private bool _isVertical;
    private bool _boundsDirty = true;
    private int _hoverIndex = -1;

    /// <summary>Gets the tab labels.</summary>
    [Description("Gets the tab labels.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
    public IList<string> Items => _items;

    /// <summary>Gets or sets the active tab label.</summary>
    [Description("Gets or sets the active tab label.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    public string? SelectedValue
    {
        get => _selectedValue;
        set
        {
            if (_selectedValue != value)
            {
                _selectedValue = value;
                Invalidate();
                SelectionChanged?.Invoke(this, EventArgs.Empty);
            }
        }
    }

    /// <summary>Gets the zero-based index of the active tab.</summary>
    [Description("Gets the zero-based index of the active tab.")]
    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get
        {
            if (_items.Count == 0 || string.IsNullOrEmpty(_selectedValue))
            {
                return -1;
            }

            for (var i = 0; i < _items.Count; i++)
            {
                if (string.Equals(_items[i], _selectedValue, StringComparison.Ordinal))
                {
                    return i;
                }
            }

            return -1;
        }
    }

    /// <summary>Gets or sets whether the tabs are stacked vertically.</summary>
    [Description("Gets or sets whether the tabs are stacked vertically.")]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [DefaultValue(false)]
    public bool IsVertical
    {
        get => _isVertical;
        set
        {
            if (_isVertical != value)
            {
                _isVertical = value;
                _hoverIndex = -1;
                UpdateTabBounds();
                Invalidate();
            }
        }
    }

    /// <summary>Raised when the active tab changes.</summary>
    [Description("Raised when the active tab changes.")]
    public event EventHandler? SelectionChanged;

    /// <summary>Initializes a new instance of the <see cref="Tabs"/> class.</summary>
    public Tabs()
    {
        SetStyle(
            ControlStyles.UserPaint
            | ControlStyles.AllPaintingInWmPaint
            | ControlStyles.OptimizedDoubleBuffer
            | ControlStyles.ResizeRedraw,
            true);
        TabStop = true;
        Size = new Size(260, TabHeight + 4);

        _items.CollectionChanged += (_, _) =>
        {
            if (string.IsNullOrEmpty(_selectedValue) && _items.Count > 0)
            {
                SelectedValue = _items[0];
            }
            else if (!Contains(_selectedValue))
            {
                SelectedValue = null;
            }

            UpdateTabBounds();
            Invalidate();
        };
    }

    private bool Contains(string? value) => value is not null && _items.Contains(value);

    private void UpdateTabBounds()
    {
        _tabBounds.Clear();
        _boundsDirty = false;
        int count = _items.Count;
        if (count == 0 || Width <= 0 || Height <= 0)
        {
            return;
        }

        using var regularFont = new Font(Font.FontFamily, Font.Size, FontStyle.Regular);
        using var boldFont = new Font(Font.FontFamily, Font.Size, FontStyle.Bold);

        if (_isVertical)
        {
            int rowHeight = Math.Min(VerticalTabHeight, Math.Max(1, Height));
            int x = 0;
            int width = Math.Max(1, Width - 1);
            int y = 0;
            for (int i = 0; i < count; i++)
            {
                if (y >= Height)
                {
                    break;
                }

                int height = Math.Min(rowHeight, Height - y);
                _tabBounds.Add(new Rectangle(x, y, width, height));
                y += rowHeight + TabGap;
            }

            return;
        }

        int tabRowHeight = Math.Min(TabHeight, Math.Max(1, Height - 1));
        int gapTotal = TabGap * (count - 1);
        int available = Math.Max(1, Width - gapTotal);
        int[] naturalWidths = new int[count];
        int naturalTotal = 0;
        for (int i = 0; i < count; i++)
        {
            string label = _items[i] ?? string.Empty;
            Size regularSize = TextRenderer.MeasureText(label, regularFont, Size.Empty, TextFormatFlags.NoPadding);
            Size boldSize = TextRenderer.MeasureText(label, boldFont, Size.Empty, TextFormatFlags.NoPadding);
            int textWidth = Math.Max(regularSize.Width, boldSize.Width);
            naturalWidths[i] = Math.Max(24, textWidth + (TabPaddingInline * 2));
            naturalTotal += naturalWidths[i];
        }

        int cursorX = 0;
        for (int i = 0; i < count; i++)
        {
            int width = naturalWidths[i];
            if (naturalTotal > available)
            {
                width = Math.Max(24, (int)Math.Floor(width * ((double)available / naturalTotal)));
            }

            if (cursorX >= Width)
            {
                break;
            }

            width = Math.Min(width, Width - cursorX);
            _tabBounds.Add(new Rectangle(cursorX, 0, width, tabRowHeight));
            cursorX += width + TabGap;
        }
    }

    private int HitTest(Point location)
    {
        if (_boundsDirty)
        {
            UpdateTabBounds();
        }

        for (int i = 0; i < _tabBounds.Count; i++)
        {
            if (_tabBounds[i].Contains(location))
            {
                return i;
            }
        }

        return -1;
    }

    private void SelectIndex(int index)
    {
        if (index < 0 || index >= _items.Count)
        {
            return;
        }

        SelectedValue = _items[index];
    }

    /// <inheritdoc />
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (_boundsDirty)
        {
            UpdateTabBounds();
        }

        Graphics graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;

        bool enabled = Enabled;
        Color surface = enabled ? BasaltoTheme.SurfaceRaised : BasaltoTheme.SurfaceSunken;
        Color border = BasaltoTheme.BorderHairline;
        using (var backgroundBrush = new SolidBrush(surface))
        {
            graphics.FillRectangle(backgroundBrush, ClientRectangle);
        }

        int selectedIndex = SelectedIndex;
        using var activeFont = new Font(Font.FontFamily, Font.Size, FontStyle.Bold);
        using var regularFont = new Font(Font.FontFamily, Font.Size, FontStyle.Regular);

        for (int i = 0; i < _tabBounds.Count && i < _items.Count; i++)
        {
            Rectangle tabRect = _tabBounds[i];
            bool isSelected = i == selectedIndex;
            bool isHovered = enabled && !isSelected && i == _hoverIndex;
            string label = _items[i] ?? string.Empty;

            Color foreground = !enabled
                ? BasaltoTheme.OnSurfaceDisabled
                : isSelected
                    ? BasaltoTheme.OnSurfacePrimary
                    : isHovered
                        ? BasaltoTheme.OnSurfacePrimary
                        : BasaltoTheme.OnSurfaceSecondary;

            if (isHovered)
            {
                using var hoverPath = CreateTopRoundedPath(tabRect, TabCornerRadius);
                using var hoverBrush = new SolidBrush(BasaltoTheme.SurfaceSunken);
                graphics.FillPath(hoverBrush, hoverPath);
            }

            if (isSelected)
            {
                Color indicatorColor = enabled ? BasaltoTheme.SelectionIndicator : BasaltoTheme.OnSurfaceDisabled;
                using var indicatorBrush = new SolidBrush(indicatorColor);
                if (_isVertical)
                {
                    graphics.FillRectangle(
                        indicatorBrush,
                        tabRect.Right - IndicatorHeight,
                        tabRect.Y,
                        IndicatorHeight,
                        tabRect.Height);
                }
                else
                {
                    Rectangle indicator = new(
                        tabRect.X,
                        tabRect.Bottom - IndicatorHeight,
                        tabRect.Width,
                        IndicatorHeight);
                    using var indicatorPath = CreateTopRoundedPath(indicator, 2);
                    graphics.FillPath(indicatorBrush, indicatorPath);
                }
            }

            if (Focused && isSelected)
            {
                Rectangle ringRect = tabRect;
                ringRect.Inflate(-1, -1);
                using var ringPath = _isVertical
                    ? CreateRoundedPath(ringRect, TabCornerRadius)
                    : CreateTopRoundedPath(ringRect, TabCornerRadius);
                using var ringPen = new Pen(BasaltoTheme.FocusRing, 2);
                graphics.DrawPath(ringPen, ringPath);
            }

            Font textFont = isSelected ? activeFont : regularFont;
            TextRenderer.DrawText(
                graphics,
                label,
                textFont,
                tabRect,
                foreground,
                TextFormatFlags.HorizontalCenter
                | TextFormatFlags.VerticalCenter
                | TextFormatFlags.SingleLine
                | TextFormatFlags.EndEllipsis);
        }

        // Baseline separating the tab strip from the content area.
        using var linePen = new Pen(border, 1);
        if (_isVertical)
        {
            int x = Math.Max(0, Width - 1);
            graphics.DrawLine(linePen, x, 0, x, Height);
        }
        else
        {
            int y = Math.Min(Height - 1, TabHeight);
            graphics.DrawLine(linePen, 0, y, Width, y);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);

        if (Enabled)
        {
            Focus();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);

        if (!Enabled || e.Button != MouseButtons.Left)
        {
            return;
        }

        int index = HitTest(e.Location);
        if (index >= 0)
        {
            SelectIndex(index);
        }
    }

    /// <inheritdoc />
    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);

        int index = Enabled ? HitTest(e.Location) : -1;
        Cursor = index >= 0 ? Cursors.Hand : Cursors.Default;
        if (index != _hoverIndex)
        {
            _hoverIndex = index;
            Invalidate();
        }
    }

    /// <inheritdoc />
    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        _hoverIndex = -1;
        Cursor = Cursors.Default;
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
        _hoverIndex = -1;
        Cursor = Cursors.Default;
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);

        if (!Enabled || _items.Count == 0)
        {
            return;
        }

        int current = SelectedIndex;
        int next = current;
        switch (e.KeyCode)
        {
            case Keys.Right:
            case Keys.Down:
                next = current < 0 ? 0 : Math.Min(_items.Count - 1, current + 1);
                break;
            case Keys.Left:
            case Keys.Up:
                next = current < 0 ? 0 : Math.Max(0, current - 1);
                break;
            case Keys.Home:
                next = 0;
                break;
            case Keys.End:
                next = _items.Count - 1;
                break;
            default:
                return;
        }

        SelectIndex(next);
        e.Handled = true;
    }

    /// <inheritdoc />
    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        UpdateTabBounds();
        Invalidate();
    }

    /// <inheritdoc />
    protected override void OnSizeChanged(EventArgs e)
    {
        base.OnSizeChanged(e);
        UpdateTabBounds();
        Invalidate();
    }

    private static GraphicsPath CreateTopRoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddLine(bounds.Right, bounds.Y + diameter, bounds.Right, bounds.Bottom);
        path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
        path.AddLine(bounds.X, bounds.Bottom, bounds.X, bounds.Y + diameter);
        path.CloseFigure();
        return path;
    }

    private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var path = new GraphicsPath();
        int diameter = Math.Max(1, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
