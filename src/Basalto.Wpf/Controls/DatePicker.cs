using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using Basalto.Core.Controls;
using WpfButton = System.Windows.Controls.Button;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A date picker with an inline month calendar popup, value binding and Basalto styling.
/// </summary>
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_Button", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
[TemplatePart(Name = "PART_MonthHeader", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_PrevButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_NextButton", Type = typeof(WpfButton))]
[TemplatePart(Name = "PART_DaysGrid", Type = typeof(Grid))]
public class DatePicker : Control
{
    static DatePicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DatePicker), new FrameworkPropertyMetadata(typeof(DatePicker)));
    }

    private TextBlock? _display;
    private WpfButton? _button;
    private Popup? _popup;
    private Grid? _daysGrid;
    private TextBlock? _monthHeader;
    private WpfButton? _prevButton;
    private WpfButton? _nextButton;
    private DateTime _displayDate = DateTime.Today;

    /// <summary>Gets or sets the selected date.</summary>
    public static readonly DependencyProperty ValueProperty =
        DependencyProperty.Register(nameof(Value), typeof(DateTime?), typeof(DatePicker),
            new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnValueChanged));

    /// <summary>Gets or sets the selected date.</summary>
    public DateTime? Value
    {
        get => (DateTime?)GetValue(ValueProperty);
        set => SetValue(ValueProperty, value);
    }

    /// <summary>Gets or sets the visual density.</summary>
    public static readonly DependencyProperty SizeProperty =
        DependencyProperty.Register(nameof(Size), typeof(DatePickerSize), typeof(DatePicker),
            new PropertyMetadata(DatePickerSize.Medium));

    /// <summary>Gets or sets the visual density.</summary>
    public DatePickerSize Size
    {
        get => (DatePickerSize)GetValue(SizeProperty);
        set => SetValue(SizeProperty, value);
    }

    /// <summary>Gets or sets the associated label text.</summary>
    public static readonly DependencyProperty LabelProperty =
        DependencyProperty.Register(nameof(Label), typeof(string), typeof(DatePicker), new PropertyMetadata(null));

    /// <summary>Gets or sets the associated label text.</summary>
    public string? Label
    {
        get => (string?)GetValue(LabelProperty);
        set => SetValue(LabelProperty, value);
    }

    /// <summary>Gets or sets optional helper text.</summary>
    public static readonly DependencyProperty HelperTextProperty =
        DependencyProperty.Register(nameof(HelperText), typeof(string), typeof(DatePicker), new PropertyMetadata(null));

    /// <summary>Gets or sets optional helper text.</summary>
    public string? HelperText
    {
        get => (string?)GetValue(HelperTextProperty);
        set => SetValue(HelperTextProperty, value);
    }

    /// <summary>Gets or sets optional error text.</summary>
    public static readonly DependencyProperty ErrorTextProperty =
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(DatePicker),
            new PropertyMetadata(null, OnErrorTextChanged));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
    }

    private static readonly DependencyPropertyKey HasErrorPropertyKey =
        DependencyProperty.RegisterReadOnly(nameof(HasError), typeof(bool), typeof(DatePicker), new PropertyMetadata(false));

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public static readonly DependencyProperty HasErrorProperty = HasErrorPropertyKey.DependencyProperty;

    /// <summary>Gets a value indicating whether the field has an error.</summary>
    public bool HasError => (bool)GetValue(HasErrorProperty);

    private static void OnErrorTextChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        if (d is DatePicker picker)
        {
            picker.SetValue(HasErrorPropertyKey, !string.IsNullOrEmpty(picker.ErrorText));
        }
    }

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public static readonly DependencyProperty IsReadOnlyProperty =
        DependencyProperty.Register(nameof(IsReadOnly), typeof(bool), typeof(DatePicker), new PropertyMetadata(false));

    /// <summary>Gets or sets whether the picker is read-only.</summary>
    public bool IsReadOnly
    {
        get => (bool)GetValue(IsReadOnlyProperty);
        set => SetValue(IsReadOnlyProperty, value);
    }

    /// <summary>Gets or sets whether a date is required.</summary>
    public static readonly DependencyProperty IsRequiredProperty =
        DependencyProperty.Register(nameof(IsRequired), typeof(bool), typeof(DatePicker), new PropertyMetadata(false));

    /// <summary>Gets or sets whether a date is required.</summary>
    public bool IsRequired
    {
        get => (bool)GetValue(IsRequiredProperty);
        set => SetValue(IsRequiredProperty, value);
    }

    /// <summary>Gets or sets the placeholder text.</summary>
    public static readonly DependencyProperty PlaceholderProperty =
        DependencyProperty.Register(nameof(Placeholder), typeof(string), typeof(DatePicker),
            new PropertyMetadata("Seleccionar fecha"));

    /// <summary>Gets or sets the placeholder text.</summary>
    public string Placeholder
    {
        get => (string)GetValue(PlaceholderProperty);
        set => SetValue(PlaceholderProperty, value);
    }

    /// <inheritdoc />
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();

        _display = GetTemplateChild("PART_Display") as TextBlock;
        _button = GetTemplateChild("PART_Button") as WpfButton;
        _popup = GetTemplateChild("PART_Popup") as Popup;
        _daysGrid = GetTemplateChild("PART_DaysGrid") as Grid;
        _monthHeader = GetTemplateChild("PART_MonthHeader") as TextBlock;
        _prevButton = GetTemplateChild("PART_PrevButton") as WpfButton;
        _nextButton = GetTemplateChild("PART_NextButton") as WpfButton;

        if (_button is not null)
        {
            _button.Click -= OnButtonClick;
            _button.Click += OnButtonClick;
        }

        if (_prevButton is not null)
        {
            _prevButton.Click -= OnPrevMonthClick;
            _prevButton.Click += OnPrevMonthClick;
        }

        if (_nextButton is not null)
        {
            _nextButton.Click -= OnNextMonthClick;
            _nextButton.Click += OnNextMonthClick;
        }

        UpdateDisplay();
    }

    private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
    {
        var picker = (DatePicker)d;
        picker.UpdateDisplay();
        picker.ClosePopup();
    }

    private void OnButtonClick(object sender, RoutedEventArgs e)
    {
        if (!IsEnabled || IsReadOnly)
        {
            return;
        }

        if (Value.HasValue)
        {
            _displayDate = Value.Value;
        }

        BuildCalendar();
        _popup?.SetCurrentValue(Popup.IsOpenProperty, true);
    }

    private void OnPrevMonthClick(object sender, RoutedEventArgs e)
    {
        _displayDate = _displayDate.AddMonths(-1);
        BuildCalendar();
    }

    private void OnNextMonthClick(object sender, RoutedEventArgs e)
    {
        _displayDate = _displayDate.AddMonths(1);
        BuildCalendar();
    }

    private void ClosePopup()
    {
        _popup?.SetCurrentValue(Popup.IsOpenProperty, false);
    }

    private void UpdateDisplay()
    {
        if (_display is null)
        {
            return;
        }

        _display.Text = Value.HasValue ? Value.Value.ToString("d", CultureInfo.CurrentCulture) : Placeholder;
    }

    private void BuildCalendar()
    {
        if (_daysGrid is null || _popup is null)
        {
            return;
        }

        _daysGrid.Children.Clear();
        _daysGrid.ColumnDefinitions.Clear();
        _daysGrid.RowDefinitions.Clear();

        for (var i = 0; i < 7; i++)
        {
            _daysGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        }

        var culture = CultureInfo.CurrentCulture;
        if (_monthHeader is not null)
        {
            _monthHeader.Text = _displayDate.ToString("MMMM yyyy", culture);
        }

        var firstDay = new DateTime(_displayDate.Year, _displayDate.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);
        var leading = ((int)firstDay.DayOfWeek + 6) % 7;
        var total = leading + lastDay.Day;
        var trailing = total % 7 == 0 ? 0 : 7 - (total % 7);
        var rows = (leading + lastDay.Day + trailing + 6) / 7;

        for (var r = 0; r < rows + 1; r++)
        {
            _daysGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }

        Brush mutedBrush = TryFindResource("BasaltoBrushDatepickerMutedText") as Brush ?? Brushes.Gray;
        Brush textBrush = TryFindResource("BasaltoBrushDatepickerText") as Brush ?? Brushes.Black;
        Style? dayStyle = ThemeResourceLookup.FindStyle(this, "BasaltoCalendarDayButtonStyle");

        // Weekday names
        var weekdays = new[] { "Lu", "Ma", "Mi", "Ju", "Vi", "Sá", "Do" };
        for (var d = 0; d < 7; d++)
        {
            var tb = new TextBlock
            {
                Text = weekdays[d],
                Foreground = mutedBrush,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 11,
                Margin = new Thickness(0, 0, 0, 4),
            };
            Grid.SetColumn(tb, d);
            Grid.SetRow(tb, 0);
            _daysGrid.Children.Add(tb);
        }

        // Days
        var dayIndex = 0;
        for (var row = 1; row < rows + 1; row++)
        {
            for (var col = 0; col < 7; col++)
            {
                if (dayIndex < leading)
                {
                    dayIndex++;
                    continue;
                }

                var dayNumber = dayIndex - leading + 1;
                if (dayNumber > lastDay.Day)
                {
                    break;
                }

                var dayDate = new DateTime(_displayDate.Year, _displayDate.Month, dayNumber);
                var btn = new WpfButton
                {
                    Content = dayNumber,
                    Foreground = textBrush,
                    Style = dayStyle,
                };

                var isToday = dayDate.Date == DateTime.Today.Date;
                var isSelected = Value.HasValue && dayDate.Date == Value.Value.Date;

                if (isSelected)
                {
                    btn.Background = TryFindResource("BasaltoBrushDatepickerSelectedSurface") as Brush
                        ?? TryFindResource("BasaltoBrushAccentDefault") as Brush
                        ?? Brushes.SteelBlue;
                    btn.Foreground = TryFindResource("BasaltoBrushDatepickerSelectedText") as Brush ?? Brushes.White;
                    btn.FontWeight = FontWeights.SemiBold;
                }
                else if (isToday)
                {
                    btn.Background = TryFindResource("BasaltoBrushDatepickerTodaySurface") as Brush ?? Brushes.Transparent;
                    btn.Foreground = TryFindResource("BasaltoBrushDatepickerTodayText") as Brush ?? textBrush;
                    btn.FontWeight = FontWeights.SemiBold;
                }

                btn.Click += (_, _) =>
                {
                    Value = dayDate;
                    ClosePopup();
                };

                Grid.SetColumn(btn, col);
                Grid.SetRow(btn, row);
                _daysGrid.Children.Add(btn);

                dayIndex++;
            }

            if (dayIndex - leading + 1 > lastDay.Day)
            {
                break;
            }
        }
    }
}
