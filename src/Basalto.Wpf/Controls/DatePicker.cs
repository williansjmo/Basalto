using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using Basalto.Core.Controls;

namespace Basalto.Wpf.Controls;

/// <summary>
/// A date picker with an inline month calendar popup, value binding and Basalto styling.
/// </summary>
[TemplatePart(Name = "PART_Display", Type = typeof(TextBlock))]
[TemplatePart(Name = "PART_Button", Type = typeof(Button))]
[TemplatePart(Name = "PART_Popup", Type = typeof(Popup))]
public class DatePicker : Control
{
    static DatePicker()
    {
        DefaultStyleKeyProperty.OverrideMetadata(typeof(DatePicker), new FrameworkPropertyMetadata(typeof(DatePicker)));
    }

    private TextBlock? _display;
    private Button? _button;
    private Popup? _popup;
    private Grid? _daysGrid;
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
        DependencyProperty.Register(nameof(ErrorText), typeof(string), typeof(DatePicker), new PropertyMetadata(null));

    /// <summary>Gets or sets optional error text.</summary>
    public string? ErrorText
    {
        get => (string?)GetValue(ErrorTextProperty);
        set => SetValue(ErrorTextProperty, value);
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
        _button = GetTemplateChild("PART_Button") as Button;
        _popup = GetTemplateChild("PART_Popup") as Popup;
        _daysGrid = GetTemplateChild("PART_DaysGrid") as Grid;

        if (_button is not null)
        {
            _button.Click -= OnButtonClick;
            _button.Click += OnButtonClick;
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
        var firstDay = new DateTime(_displayDate.Year, _displayDate.Month, 1);
        var lastDay = firstDay.AddMonths(1).AddDays(-1);
        var leading = (int)firstDay.DayOfWeek;
        var total = leading + lastDay.Day;
        var trailing = total % 7 == 0 ? 0 : 7 - (total % 7);
        var rows = (leading + lastDay.Day + trailing + 6) / 7;

        for (var r = 0; r < rows + 1; r++) // +1 for header
        {
            _daysGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
        }

        // Header: month navigation
        var header = new Grid();
        Grid.SetColumnSpan(header, 7);
        Grid.SetRow(header, 0);
        var prevBtn = new Button { Content = "‹", Padding = new Thickness(4), Margin = new Thickness(2) };
        var nextBtn = new Button { Content = "›", Padding = new Thickness(4), Margin = new Thickness(2) };
        var monthText = new TextBlock
        {
            Text = _displayDate.ToString("MMMM yyyy", culture),
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            FontWeight = FontWeights.SemiBold,
        };
        header.Children.Add(prevBtn);
        header.Children.Add(nextBtn);
        header.Children.Add(monthText);
        Grid.SetColumn(prevBtn, 0);
        Grid.SetColumn(monthText, 3);
        Grid.SetColumn(nextBtn, 6);
        prevBtn.Click += (_, _) => { _displayDate = _displayDate.AddMonths(-1); BuildCalendar(); };
        nextBtn.Click += (_, _) => { _displayDate = _displayDate.AddMonths(1); BuildCalendar(); };
        _daysGrid.Children.Add(header);

        // Weekday names
        var weekdays = new[] { "Do", "Lu", "Ma", "Mi", "Ju", "Vi", "Sa" };
        for (var d = 0; d < 7; d++)
        {
            var tb = new TextBlock
            {
                Text = weekdays[d],
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 11,
                Opacity = 0.7,
            };
            Grid.SetColumn(tb, d);
            Grid.SetRow(tb, 1);
            _daysGrid.Children.Add(tb);
        }

        // Days
        var dayIndex = 0;
        for (var row = 2; row < rows + 2; row++)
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
                var btn = new Button
                {
                    Content = dayNumber,
                    Padding = new Thickness(0),
                    Margin = new Thickness(2),
                    HorizontalAlignment = HorizontalAlignment.Stretch,
                    VerticalAlignment = VerticalAlignment.Stretch,
                    ContentTemplate = new DataTemplate(typeof(TextBlock)),
                };
                btn.Content = dayNumber;

                var isToday = dayDate.Date == DateTime.Today.Date;
                var isSelected = Value.HasValue && dayDate.Date == Value.Value.Date;

                btn.Click += (_, _) =>
                {
                    Value = dayDate;
                    ClosePopup();
                };

                if (isSelected)
                {
                    btn.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D5BFF"));
                    btn.Foreground = Brushes.White;
                    btn.FontWeight = FontWeights.Bold;
                }

                if (isToday && !isSelected)
                {
                    btn.BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#2D5BFF"));
                    btn.BorderThickness = new Thickness(1);
                    btn.FontWeight = FontWeights.Bold;
                }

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
