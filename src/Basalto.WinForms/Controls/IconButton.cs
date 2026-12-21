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
    }
}
