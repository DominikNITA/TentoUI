namespace TentoUI;

/// <summary>
/// Strongly-typed localization dictionary for TentoUI components, cascaded via <see cref="TentoLocale"/> or <see cref="TentoConfigProvider"/>.
/// </summary>
public class TentoLocaleOptions
{
    /// <summary>Gets or sets localized strings for <c>Table</c> components.</summary>
    public TableLocale Table { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Pagination</c> components.</summary>
    public PaginationLocale Pagination { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>DatePicker</c> components.</summary>
    public DatePickerLocale DatePicker { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>DateRangePicker</c> components.</summary>
    [Since("1.0.12")]
    public DateRangePickerLocale DateRangePicker { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Empty</c> components.</summary>
    public EmptyLocale Empty { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Popconfirm</c> components.</summary>
    public PopconfirmLocale Popconfirm { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Modal</c> components.</summary>
    public ModalLocale Modal { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>StepperForm</c> components.</summary>
    [Since("1.0.11")]
    public StepperFormLocale StepperForm { get; set; } = new();

    /// <summary>Gets or sets custom application-specific localization strings.</summary>
    public Dictionary<string, string> CustomStrings { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    internal TentoLocaleOptions MergeOnto(TentoLocaleOptions parent)
    {
        var mergedCustom = new Dictionary<string, string>(parent.CustomStrings, StringComparer.OrdinalIgnoreCase);
        foreach (var (key, value) in CustomStrings)
        {
            mergedCustom[key] = value;
        }

        return new TentoLocaleOptions
        {
            Table = Table.MergeOnto(parent.Table),
            Pagination = Pagination.MergeOnto(parent.Pagination),
            DatePicker = DatePicker.MergeOnto(parent.DatePicker),
            DateRangePicker = DateRangePicker.MergeOnto(parent.DateRangePicker),
            Empty = Empty.MergeOnto(parent.Empty),
            Popconfirm = Popconfirm.MergeOnto(parent.Popconfirm),
            Modal = Modal.MergeOnto(parent.Modal),
            StepperForm = StepperForm.MergeOnto(parent.StepperForm),
            CustomStrings = mergedCustom
        };
    }
}

/// <summary>
/// Localized strings for <c>Table</c> components.
/// </summary>
public class TableLocale
{
    /// <summary>Gets or sets the empty-state text displayed when the table has no rows.</summary>
    public string? EmptyText { get; set; }

    /// <summary>Gets or sets the reset button label in column filter popovers.</summary>
    public string? FilterResetText { get; set; }

    /// <summary>Gets or sets the confirm button label in column filter popovers.</summary>
    public string? FilterConfirmText { get; set; }

    /// <summary>Gets or sets the accessible label for the select-all header checkbox.</summary>
    public string? SelectAllText { get; set; }

    internal TableLocale MergeOnto(TableLocale parent) => new()
    {
        EmptyText = EmptyText ?? parent.EmptyText,
        FilterResetText = FilterResetText ?? parent.FilterResetText,
        FilterConfirmText = FilterConfirmText ?? parent.FilterConfirmText,
        SelectAllText = SelectAllText ?? parent.SelectAllText
    };
}

/// <summary>
/// Localized strings for <c>Pagination</c> components.
/// </summary>
public class PaginationLocale
{
    /// <summary>Gets or sets the suffix displayed after each page size option (e.g., <c>"/ page"</c>).</summary>
    public string? ItemsPerPageText { get; set; }

    /// <summary>Gets or sets the format string for total items (e.g., <c>"Total {0} items"</c>).</summary>
    public string? TotalText { get; set; }

    /// <summary>Gets or sets the label preceding the quick-jumper input (e.g., <c>"Go to"</c>).</summary>
    public string? JumpToText { get; set; }

    internal PaginationLocale MergeOnto(PaginationLocale parent) => new()
    {
        ItemsPerPageText = ItemsPerPageText ?? parent.ItemsPerPageText,
        TotalText = TotalText ?? parent.TotalText,
        JumpToText = JumpToText ?? parent.JumpToText
    };
}

/// <summary>
/// Localized strings for <c>DatePicker</c> components.
/// </summary>
public class DatePickerLocale
{
    /// <summary>Gets or sets the culture name used for calendar labels and date formatting.</summary>
    public string? CultureName { get; set; }

    /// <summary>Gets or sets the default input placeholder text.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets the "Today" quick-select button text.</summary>
    public string? TodayText { get; set; }

    /// <summary>Gets or sets the clear button accessible label or text.</summary>
    public string? ClearText { get; set; }

    /// <summary>Gets or sets the accessible calendar label.</summary>
    public string? CalendarLabel { get; set; }

    /// <summary>Gets or sets the accessible previous-year label.</summary>
    public string? PreviousYearText { get; set; }

    /// <summary>Gets or sets the accessible previous-month label.</summary>
    public string? PreviousMonthText { get; set; }

    /// <summary>Gets or sets the accessible next-month label.</summary>
    public string? NextMonthText { get; set; }

    /// <summary>Gets or sets the accessible next-year label.</summary>
    public string? NextYearText { get; set; }

    /// <summary>Gets or sets the time input label.</summary>
    public string? TimeText { get; set; }

    /// <summary>Gets or sets the time selection confirmation label.</summary>
    public string? ApplyText { get; set; }

    internal DatePickerLocale MergeOnto(DatePickerLocale parent) => new()
    {
        CultureName = CultureName ?? parent.CultureName,
        Placeholder = Placeholder ?? parent.Placeholder,
        TodayText = TodayText ?? parent.TodayText,
        ClearText = ClearText ?? parent.ClearText,
        CalendarLabel = CalendarLabel ?? parent.CalendarLabel,
        PreviousYearText = PreviousYearText ?? parent.PreviousYearText,
        PreviousMonthText = PreviousMonthText ?? parent.PreviousMonthText,
        NextMonthText = NextMonthText ?? parent.NextMonthText,
        NextYearText = NextYearText ?? parent.NextYearText,
        TimeText = TimeText ?? parent.TimeText,
        ApplyText = ApplyText ?? parent.ApplyText
    };
}

/// <summary>
/// Localized strings for <c>DateRangePicker</c> components.
/// </summary>
[Since("1.0.12")]
public class DateRangePickerLocale
{
    /// <summary>Gets or sets the accessible date-range selector label.</summary>
    public string? AriaLabel { get; set; }

    /// <summary>Gets or sets the start-date input placeholder.</summary>
    public string? StartPlaceholder { get; set; }

    /// <summary>Gets or sets the end-date input placeholder.</summary>
    public string? EndPlaceholder { get; set; }

    /// <summary>Gets or sets the start-date input accessible label.</summary>
    public string? StartDateLabel { get; set; }

    /// <summary>Gets or sets the end-date input accessible label.</summary>
    public string? EndDateLabel { get; set; }

    /// <summary>Gets or sets the accessible clear-range label.</summary>
    public string? ClearText { get; set; }

    /// <summary>Gets or sets the quick-preset section label.</summary>
    public string? PresetsText { get; set; }

    /// <summary>Gets or sets the previous-month navigation label.</summary>
    public string? PreviousMonthText { get; set; }

    /// <summary>Gets or sets the next-month navigation label.</summary>
    public string? NextMonthText { get; set; }

    /// <summary>Gets or sets the "Today" preset label.</summary>
    public string? TodayText { get; set; }

    /// <summary>Gets or sets the "Last 7 Days" preset label.</summary>
    public string? Last7DaysText { get; set; }

    /// <summary>Gets or sets the "Last 30 Days" preset label.</summary>
    public string? Last30DaysText { get; set; }

    /// <summary>Gets or sets the "This Month" preset label.</summary>
    public string? ThisMonthText { get; set; }

    internal DateRangePickerLocale MergeOnto(DateRangePickerLocale parent) => new()
    {
        AriaLabel = AriaLabel ?? parent.AriaLabel,
        StartPlaceholder = StartPlaceholder ?? parent.StartPlaceholder,
        EndPlaceholder = EndPlaceholder ?? parent.EndPlaceholder,
        StartDateLabel = StartDateLabel ?? parent.StartDateLabel,
        EndDateLabel = EndDateLabel ?? parent.EndDateLabel,
        ClearText = ClearText ?? parent.ClearText,
        PresetsText = PresetsText ?? parent.PresetsText,
        PreviousMonthText = PreviousMonthText ?? parent.PreviousMonthText,
        NextMonthText = NextMonthText ?? parent.NextMonthText,
        TodayText = TodayText ?? parent.TodayText,
        Last7DaysText = Last7DaysText ?? parent.Last7DaysText,
        Last30DaysText = Last30DaysText ?? parent.Last30DaysText,
        ThisMonthText = ThisMonthText ?? parent.ThisMonthText
    };
}

/// <summary>
/// Localized strings for <c>Empty</c> components.
/// </summary>
public class EmptyLocale
{
    /// <summary>Gets or sets the default empty-state description text.</summary>
    public string? Description { get; set; }

    internal EmptyLocale MergeOnto(EmptyLocale parent) => new()
    {
        Description = Description ?? parent.Description
    };
}

/// <summary>
/// Localized strings for <c>Popconfirm</c> components.
/// </summary>
public class PopconfirmLocale
{
    /// <summary>Gets or sets the default confirmation title.</summary>
    public string? Title { get; set; }

    /// <summary>Gets or sets the confirm button label.</summary>
    public string? OkText { get; set; }

    /// <summary>Gets or sets the cancel button label.</summary>
    public string? CancelText { get; set; }

    internal PopconfirmLocale MergeOnto(PopconfirmLocale parent) => new()
    {
        Title = Title ?? parent.Title,
        OkText = OkText ?? parent.OkText,
        CancelText = CancelText ?? parent.CancelText
    };
}

/// <summary>
/// Localized strings for <c>Modal</c> components.
/// </summary>
public class ModalLocale
{
    /// <summary>Gets or sets the OK button label.</summary>
    public string? OkText { get; set; }

    /// <summary>Gets or sets the Cancel button label.</summary>
    public string? CancelText { get; set; }

    internal ModalLocale MergeOnto(ModalLocale parent) => new()
    {
        OkText = OkText ?? parent.OkText,
        CancelText = CancelText ?? parent.CancelText
    };
}

/// <summary>
/// Localized strings for <c>StepperForm</c> components.
/// </summary>
[Since("1.0.11")]
public class StepperFormLocale
{
    /// <summary>Gets or sets the Previous step button label.</summary>
    public string? PreviousText { get; set; }

    /// <summary>Gets or sets the Next step button label.</summary>
    public string? NextText { get; set; }

    /// <summary>Gets or sets the final-step Submit button label.</summary>
    public string? SubmitText { get; set; }

    internal StepperFormLocale MergeOnto(StepperFormLocale parent) => new()
    {
        PreviousText = PreviousText ?? parent.PreviousText,
        NextText = NextText ?? parent.NextText,
        SubmitText = SubmitText ?? parent.SubmitText
    };
}
