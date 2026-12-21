using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A styled checkbox with checked, unchecked and indeterminate states.
/// </summary>
[TemplatePart(Name = "PART_CheckBox", Type = typeof(System.Windows.Controls.CheckBox))]
[TemplatePart(Name = "PART_Label", Type = typeof(TextBlock))]
public class CheckBox : Control
{
    static CheckBox()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(CheckBox), new FrameworkPropertyMetadata(typeof(CheckBox)));
    }

    /// <summary>Gets or sets the checked state (null = indeterminate).</summary>
    public bool? IsChecked
    {
        get => (bool?)GetValue(IsCheckedProperty);
        set => SetValue(IsCheckedProperty, value);
    }

    /// <summary>Identifies the <see cref="IsChecked"/> dependency property.</summary>
    public static readonly DependencyProperty IsCheckedProperty =
        DependencyProperty.Register(nameof(IsChecked), typeof(bool?), typeof(CheckBox),
            new FrameworkPropertyMetadata(false, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

    /// <summary>Gets or sets the label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Identifies the <see cref="Label"/> dependency property.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(CheckBox),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets the size variant.</summary>
    public CheckBoxSize Size
    {
        get => (CheckBoxSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Identifies the <see cref="Size"/> dependency property.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(CheckBoxSize), typeof(CheckBox),
            new FrameworkPropertyMetadata(CheckBoxSize.Medium, FrameworkPropertyMetadataOptions.AffectsRender));

    /// <summary>Gets or sets whether the checkbox is in the indeterminate state.</summary>
    public bool IsIndeterminate
    {
        get => IsChecked == null;
        set
        {
            if (value && IsChecked != null)
            {
                IsChecked = null;
            }
        }
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        if (GetTemplateChild("PART_CheckBox") is System.Windows.Controls.CheckBox inner)
        {
            inner.Checked += (_, _) => IsChecked = true;
            inner.Unchecked += (_, _) => IsChecked = false;
            inner.Indeterminate += (_, _) => IsChecked = null;
        }
    }
}
