using Basalto.Core.Controls;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Basalto.Blazor.Components;

/// <summary>
/// Date picker with an inline month calendar, value binding, label/helper/error text
/// and accessible focus/state layers.
/// </summary>
public partial class DatePicker : IDisposable
{
    private const string DefaultInputId = "bsl-datepicker";

    /// <summary>Gets or sets the selected date.</summary>
    [Parameter]
    public DateTime? Value { get; set; }

    /// <summary>Gets or sets the callback invoked when the selected date changes.</summary>
    [Parameter]
    public EventCallback<DateTime?> ValueChanged { get; set; }

    /// <summary>Gets or sets the visual density. Defaults to <see cref="DatePickerSize.Medium"/>.</summary>
    [Parameter]
    public DatePickerSize Size { get; set; } = DatePickerSize.Medium;

    /// <summary>Gets or sets the associated label text.</summary>
    [Parameter]
    public string? Label { get; set; }

    /// <summary>Gets or sets the placeholder text shown when no date is selected.</summary>
    [Parameter]
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets optional helper text rendered below the input.</summary>
    [Parameter]
    public string? HelperText { get; set; }

    /// <summary>Gets or sets optional error text. When set, the picker enters the error state.</summary>
    [Parameter]
    public string? ErrorText { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is disabled.</summary>
    [Parameter]
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is read-only.</summary>
    [Parameter]
    public bool ReadOnly { get; set; }

    /// <summary>Gets or sets a value indicating whether the picker is required.</summary>
    [Parameter]
    public bool Required { get; set; }

    /// <summary>Gets or sets the native <c>id</c> attribute. If not provided, a stable auto-generated id is used.</summary>
    [Parameter]
    public string? InputId { get; set; }

    /// <summary>Gets or sets additional attributes rendered on the root element.</summary>
    [Parameter(CaptureUnmatchedValues = true)]
    public IReadOnlyDictionary<string, object>? AdditionalAttributes { get; set; }

    private string ResolvedInputId => InputId ?? DefaultInputId;

    private string? DescribedByIds
    {
        get
        {
            var parts = new List<string>();
            if (!string.IsNullOrEmpty(HelperText))
            {
                parts.Add($"{ResolvedInputId}-helper");
            }
            if (!string.IsNullOrEmpty(ErrorText))
            {
                parts.Add($"{ResolvedInputId}-error");
            }
            return parts.Count > 0 ? string.Join(' ', parts) : null;
        }
    }

    private string CssWrapperClass =>
        $"bsl-datepicker-wrapper bsl-datepicker-wrapper--{SizeModifier(Size)}";

    private string? AriaInvalid => HasError ? "true" : null;

    private string? AriaRequired => Required ? "true" : null;

    private bool HasError => !string.IsNullOrEmpty(ErrorText);

    private bool IsInteractive => !Disabled && !ReadOnly;

    // Calendar state
    private DateTime _displayDate = DateTime.Today;
    private bool _calendarOpen;

    /// <summary>Gets the year/month shown in the calendar header.</summary>
    private string CalendarHeader => _displayDate.ToString("MMMM yyyy", System.Globalization.CultureInfo.CurrentCulture);

    /// <summary>Gets the first day of the displayed month.</summary>
    private DateTime MonthStart => new(_displayDate.Year, _displayDate.Month, 1);

    /// <summary>Gets the last day of the displayed month.</summary>
    private DateTime MonthEnd => MonthStart.AddMonths(1).AddDays(-1);

    /// <summary>Gets the offset (empty cells) before the first day of the month.</summary>
    private int LeadingEmptyCells => (int)MonthStart.DayOfWeek;

    /// <summary>Gets the total number of cells (leading + days + trailing) rounded to a full week.</summary>
    private int TotalCells => LeadingEmptyCells + MonthEnd.Day + TrailingEmptyCells;

    /// <summary>Gets the number of trailing empty cells after the last day of the month.</summary>
    private int TrailingEmptyCells
    {
        get
        {
            var last = MonthEnd;
            var total = LeadingEmptyCells + MonthEnd.Day;
            var remainder = total % 7;
            return remainder == 0 ? 0 : 7 - remainder;
        }
    }

    /// <summary>Gets whether the given date is today.</summary>
    private bool IsToday(DateTime day) => day.Date == DateTime.Today.Date;

    /// <summary>Gets whether the given date is selected.</summary>
    private bool IsSelected(DateTime day) => Value.HasValue && day.Date == Value.Value.Date;

    private static string SizeModifier(DatePickerSize size) => size switch
    {
        DatePickerSize.Small => "sm",
        DatePickerSize.Medium => "md",
        DatePickerSize.Large => "lg",
        _ => throw new ArgumentOutOfRangeException(nameof(size), size, "Unknown date picker size."),
    };

    private static string DayName(DayOfWeek dayOfWeek) => dayOfWeek switch
    {
        DayOfWeek.Sunday => "Do",
        DayOfWeek.Monday => "Lu",
        DayOfWeek.Tuesday => "Ma",
        DayOfWeek.Wednesday => "Mi",
        DayOfWeek.Thursday => "Ju",
        DayOfWeek.Friday => "Vi",
        DayOfWeek.Saturday => "Sa",
        _ => throw new ArgumentOutOfRangeException(nameof(dayOfWeek), dayOfWeek, null),
    };

    private async Task SelectDayAsync(int day)
    {
        if (!IsInteractive)
        {
            return;
        }

        var selected = new DateTime(_displayDate.Year, _displayDate.Month, day);
        if (Value != selected)
        {
            Value = selected;
            await ValueChanged.InvokeAsync(selected);
        }

        _calendarOpen = false;
    }

    private async Task PreviousMonthAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        _displayDate = _displayDate.AddMonths(-1);
    }

    private async Task NextMonthAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        _displayDate = _displayDate.AddMonths(1);
    }

    private async Task ToggleCalendarAsync()
    {
        if (!IsInteractive)
        {
            return;
        }

        _calendarOpen = !_calendarOpen;
        if (_calendarOpen && Value.HasValue)
        {
            _displayDate = Value.Value;
        }
    }

    /// <inheritdoc />
    public void Dispose()
    {
        // No unmanaged resources
    }
}
