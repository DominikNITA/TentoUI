using Microsoft.Extensions.Localization;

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

    /// <summary>Gets or sets localized strings for <c>Calendar</c> components.</summary>
    [Since("1.0.13")]
    public CalendarLocale Calendar { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Transfer</c> components.</summary>
    [Since("1.0.13")]
    public TransferLocale Transfer { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>TimePicker</c> and <c>TimeRangePicker</c> components.</summary>
    [Since("1.0.13")]
    public TimePickerLocale TimePicker { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>CronBuilder</c> components.</summary>
    [Since("1.0.13")]
    public CronBuilderLocale CronBuilder { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>FilterBuilder</c> components.</summary>
    [Since("1.0.13")]
    public FilterBuilderLocale FilterBuilder { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>FormWizard</c> components.</summary>
    [Since("1.0.13")]
    public FormWizardLocale FormWizard { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Upload</c> and <c>FileDropzone</c> components.</summary>
    [Since("1.0.13")]
    public UploadLocale Upload { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>CopyButton</c> components.</summary>
    [Since("1.0.13")]
    public CopyButtonLocale CopyButton { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>PromptInput</c> components.</summary>
    [Since("1.0.13")]
    public PromptInputLocale PromptInput { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>SignaturePad</c> components.</summary>
    [Since("1.0.13")]
    public SignaturePadLocale SignaturePad { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>MarkdownEditor</c> components.</summary>
    [Since("1.0.13")]
    public MarkdownEditorLocale MarkdownEditor { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Tour</c> components.</summary>
    [Since("1.0.13")]
    public TourLocale Tour { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>CommandPalette</c> components.</summary>
    [Since("1.0.13")]
    public CommandPaletteLocale CommandPalette { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>ChatBubble</c> components.</summary>
    [Since("1.0.13")]
    public ChatBubbleLocale ChatBubble { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>DiffViewer</c> components.</summary>
    [Since("1.0.13")]
    public DiffViewerLocale DiffViewer { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>QRCode</c> components.</summary>
    [Since("1.0.13")]
    public QRCodeLocale QRCode { get; set; } = new();

    /// <summary>Gets or sets localized strings for <c>Carousel</c> components.</summary>
    [Since("1.0.14")]
    public CarouselLocale Carousel { get; set; } = new();

    /// <summary>Gets or sets custom application-specific localization strings.</summary>
    public Dictionary<string, string> CustomStrings { get; set; } = new(StringComparer.OrdinalIgnoreCase);

    /// <summary>
    /// Creates a <see cref="TentoLocaleOptions"/> populated from an ASP.NET Core <see cref="IStringLocalizer"/>
    /// using resource keys of the form <c>TentoUI.{Section}.{Property}</c>, falling back to <paramref name="fallback"/>
    /// (or <see cref="TentoLocale.EnUS"/>) for keys not found.
    /// </summary>
    /// <param name="localizer">The string localizer supplying translated resources.</param>
    /// <param name="fallback">Optional fallback locale options when a key is missing.</param>
    /// <returns>A populated <see cref="TentoLocaleOptions"/> instance.</returns>
    [Since("1.0.13")]
    public static TentoLocaleOptions FromStringLocalizer(IStringLocalizer localizer, TentoLocaleOptions? fallback = null)
    {
        ArgumentNullException.ThrowIfNull(localizer);
        var baseline = fallback ?? TentoLocale.EnUS;
        var overrides = new TentoLocaleOptions();

        foreach (var sectionProp in typeof(TentoLocaleOptions).GetProperties())
        {
            if (sectionProp.PropertyType == typeof(Dictionary<string, string>) || !sectionProp.CanRead || !sectionProp.CanWrite)
                continue;

            var sectionObj = sectionProp.GetValue(overrides);
            if (sectionObj is null) continue;

            foreach (var strProp in sectionProp.PropertyType.GetProperties())
            {
                if (strProp.PropertyType != typeof(string) || !strProp.CanWrite)
                    continue;

                var key = $"TentoUI.{sectionProp.Name}.{strProp.Name}";
                var localized = localizer[key];
                if (!localized.ResourceNotFound && !string.IsNullOrEmpty(localized.Value))
                {
                    strProp.SetValue(sectionObj, localized.Value);
                }
            }
        }

        return overrides.MergeOnto(baseline);
    }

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
            Calendar = Calendar.MergeOnto(parent.Calendar),
            Transfer = Transfer.MergeOnto(parent.Transfer),
            TimePicker = TimePicker.MergeOnto(parent.TimePicker),
            CronBuilder = CronBuilder.MergeOnto(parent.CronBuilder),
            FilterBuilder = FilterBuilder.MergeOnto(parent.FilterBuilder),
            FormWizard = FormWizard.MergeOnto(parent.FormWizard),
            Upload = Upload.MergeOnto(parent.Upload),
            CopyButton = CopyButton.MergeOnto(parent.CopyButton),
            PromptInput = PromptInput.MergeOnto(parent.PromptInput),
            SignaturePad = SignaturePad.MergeOnto(parent.SignaturePad),
            MarkdownEditor = MarkdownEditor.MergeOnto(parent.MarkdownEditor),
            Tour = Tour.MergeOnto(parent.Tour),
            CommandPalette = CommandPalette.MergeOnto(parent.CommandPalette),
            ChatBubble = ChatBubble.MergeOnto(parent.ChatBubble),
            DiffViewer = DiffViewer.MergeOnto(parent.DiffViewer),
            QRCode = QRCode.MergeOnto(parent.QRCode),
            Carousel = Carousel.MergeOnto(parent.Carousel),
            CustomStrings = mergedCustom
        };
    }
}

/// <summary>Localized strings for <c>Table</c> components.</summary>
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

/// <summary>Localized strings for <c>Pagination</c> components.</summary>
public class PaginationLocale
{
    /// <summary>Gets or sets the suffix displayed after each page size option (e.g., <c>"/ page"</c>).</summary>
    public string? ItemsPerPageText { get; set; }
    /// <summary>Gets or sets the format string for total items (e.g., <c>"Total {0} items"</c>).</summary>
    public string? TotalText { get; set; }
    /// <summary>Gets or sets the label preceding the quick-jumper input (e.g., <c>"Go to"</c>).</summary>
    public string? JumpToText { get; set; }
    /// <summary>Gets or sets the accessible label for the previous page button.</summary>
    [Since("1.0.14")]
    public string? PreviousPageText { get; set; }
    /// <summary>Gets or sets the accessible label for the next page button.</summary>
    [Since("1.0.14")]
    public string? NextPageText { get; set; }

    internal PaginationLocale MergeOnto(PaginationLocale parent) => new()
    {
        ItemsPerPageText = ItemsPerPageText ?? parent.ItemsPerPageText,
        TotalText = TotalText ?? parent.TotalText,
        JumpToText = JumpToText ?? parent.JumpToText,
        PreviousPageText = PreviousPageText ?? parent.PreviousPageText,
        NextPageText = NextPageText ?? parent.NextPageText
    };
}

/// <summary>Localized strings for <c>DatePicker</c> components.</summary>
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

/// <summary>Localized strings for <c>DateRangePicker</c> components.</summary>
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

/// <summary>Localized strings for <c>Empty</c> components.</summary>
public class EmptyLocale
{
    /// <summary>Gets or sets the default empty-state description text.</summary>
    public string? Description { get; set; }

    internal EmptyLocale MergeOnto(EmptyLocale parent) => new()
    {
        Description = Description ?? parent.Description
    };
}

/// <summary>Localized strings for <c>Popconfirm</c> components.</summary>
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

/// <summary>Localized strings for <c>Modal</c> components.</summary>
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

/// <summary>Localized strings for <c>StepperForm</c> components.</summary>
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

/// <summary>Localized strings for <c>Calendar</c> components.</summary>
[Since("1.0.13")]
public class CalendarLocale
{
    /// <summary>Gets or sets the culture name used for calendar month and weekday formatting.</summary>
    public string? CultureName { get; set; }
    /// <summary>Gets or sets the "Today" button label.</summary>
    public string? TodayText { get; set; }
    /// <summary>Gets or sets the previous month button accessible label.</summary>
    public string? PreviousMonthText { get; set; }
    /// <summary>Gets or sets the next month button accessible label.</summary>
    public string? NextMonthText { get; set; }

    internal CalendarLocale MergeOnto(CalendarLocale parent) => new()
    {
        CultureName = CultureName ?? parent.CultureName,
        TodayText = TodayText ?? parent.TodayText,
        PreviousMonthText = PreviousMonthText ?? parent.PreviousMonthText,
        NextMonthText = NextMonthText ?? parent.NextMonthText
    };
}

/// <summary>Localized strings for <c>Transfer</c> components.</summary>
[Since("1.0.13")]
public class TransferLocale
{
    /// <summary>Gets or sets the default source panel title.</summary>
    public string? SourceTitle { get; set; }
    /// <summary>Gets or sets the default target panel title.</summary>
    public string? TargetTitle { get; set; }
    /// <summary>Gets or sets the search input placeholder.</summary>
    public string? SearchPlaceholder { get; set; }
    /// <summary>Gets or sets the empty panel text.</summary>
    public string? NotFoundText { get; set; }
    /// <summary>Gets or sets the move right button accessible label.</summary>
    public string? MoveRightLabel { get; set; }
    /// <summary>Gets or sets the move left button accessible label.</summary>
    public string? MoveLeftLabel { get; set; }

    internal TransferLocale MergeOnto(TransferLocale parent) => new()
    {
        SourceTitle = SourceTitle ?? parent.SourceTitle,
        TargetTitle = TargetTitle ?? parent.TargetTitle,
        SearchPlaceholder = SearchPlaceholder ?? parent.SearchPlaceholder,
        NotFoundText = NotFoundText ?? parent.NotFoundText,
        MoveRightLabel = MoveRightLabel ?? parent.MoveRightLabel,
        MoveLeftLabel = MoveLeftLabel ?? parent.MoveLeftLabel
    };
}

/// <summary>Localized strings for <c>TimePicker</c> and <c>TimeRangePicker</c> components.</summary>
[Since("1.0.13")]
public class TimePickerLocale
{
    /// <summary>Gets or sets the default single time picker placeholder.</summary>
    public string? Placeholder { get; set; }
    /// <summary>Gets or sets the start time placeholder.</summary>
    public string? StartPlaceholder { get; set; }
    /// <summary>Gets or sets the end time placeholder.</summary>
    public string? EndPlaceholder { get; set; }
    /// <summary>Gets or sets the "Now" quick-select button label.</summary>
    public string? NowText { get; set; }
    /// <summary>Gets or sets the confirmation ("OK" / "Done") button label.</summary>
    public string? OkText { get; set; }
    /// <summary>Gets or sets the clear time button accessible label.</summary>
    public string? ClearText { get; set; }
    /// <summary>Gets or sets the business hours shortcut button label.</summary>
    public string? BusinessHoursText { get; set; }

    internal TimePickerLocale MergeOnto(TimePickerLocale parent) => new()
    {
        Placeholder = Placeholder ?? parent.Placeholder,
        StartPlaceholder = StartPlaceholder ?? parent.StartPlaceholder,
        EndPlaceholder = EndPlaceholder ?? parent.EndPlaceholder,
        NowText = NowText ?? parent.NowText,
        OkText = OkText ?? parent.OkText,
        ClearText = ClearText ?? parent.ClearText,
        BusinessHoursText = BusinessHoursText ?? parent.BusinessHoursText
    };
}

/// <summary>Localized strings for <c>CronBuilder</c> components.</summary>
[Since("1.0.13")]
public class CronBuilderLocale
{
    /// <summary>Gets or sets the Minutes tab label.</summary>
    public string? MinutesText { get; set; }
    /// <summary>Gets or sets the Hourly tab label.</summary>
    public string? HourlyText { get; set; }
    /// <summary>Gets or sets the Daily tab label.</summary>
    public string? DailyText { get; set; }
    /// <summary>Gets or sets the Weekly tab label.</summary>
    public string? WeeklyText { get; set; }
    /// <summary>Gets or sets the Monthly tab label.</summary>
    public string? MonthlyText { get; set; }
    /// <summary>Gets or sets the Custom tab label.</summary>
    public string? CustomText { get; set; }
    /// <summary>Gets or sets the "Run every" prefix text.</summary>
    public string? EveryText { get; set; }
    /// <summary>Gets or sets the "minute(s)" unit label.</summary>
    public string? MinutesUnitText { get; set; }
    /// <summary>Gets or sets the "At" time prefix label.</summary>
    public string? AtText { get; set; }

    internal CronBuilderLocale MergeOnto(CronBuilderLocale parent) => new()
    {
        MinutesText = MinutesText ?? parent.MinutesText,
        HourlyText = HourlyText ?? parent.HourlyText,
        DailyText = DailyText ?? parent.DailyText,
        WeeklyText = WeeklyText ?? parent.WeeklyText,
        MonthlyText = MonthlyText ?? parent.MonthlyText,
        CustomText = CustomText ?? parent.CustomText,
        EveryText = EveryText ?? parent.EveryText,
        MinutesUnitText = MinutesUnitText ?? parent.MinutesUnitText,
        AtText = AtText ?? parent.AtText
    };
}

/// <summary>Localized strings for <c>FilterBuilder</c> components.</summary>
[Since("1.0.13")]
public class FilterBuilderLocale
{
    /// <summary>Gets or sets the default header title.</summary>
    public string? Title { get; set; }
    /// <summary>Gets or sets the "Add Condition" button label.</summary>
    public string? AddRuleText { get; set; }
    /// <summary>Gets or sets the "Clear All" button label.</summary>
    public string? ClearAllText { get; set; }
    /// <summary>Gets or sets the "Apply Filters" button label.</summary>
    public string? ApplyText { get; set; }
    /// <summary>Gets or sets the empty state hint text.</summary>
    public string? EmptyText { get; set; }
    /// <summary>Gets or sets the value input placeholder.</summary>
    public string? ValuePlaceholder { get; set; }

    internal FilterBuilderLocale MergeOnto(FilterBuilderLocale parent) => new()
    {
        Title = Title ?? parent.Title,
        AddRuleText = AddRuleText ?? parent.AddRuleText,
        ClearAllText = ClearAllText ?? parent.ClearAllText,
        ApplyText = ApplyText ?? parent.ApplyText,
        EmptyText = EmptyText ?? parent.EmptyText,
        ValuePlaceholder = ValuePlaceholder ?? parent.ValuePlaceholder
    };
}

/// <summary>Localized strings for <c>FormWizard</c> components.</summary>
[Since("1.0.13")]
public class FormWizardLocale
{
    /// <summary>Gets or sets the Previous button label.</summary>
    public string? PreviousText { get; set; }
    /// <summary>Gets or sets the Next button label.</summary>
    public string? NextText { get; set; }
    /// <summary>Gets or sets the Finish button label.</summary>
    public string? FinishText { get; set; }
    /// <summary>Gets or sets the Cancel button label.</summary>
    public string? CancelText { get; set; }

    internal FormWizardLocale MergeOnto(FormWizardLocale parent) => new()
    {
        PreviousText = PreviousText ?? parent.PreviousText,
        NextText = NextText ?? parent.NextText,
        FinishText = FinishText ?? parent.FinishText,
        CancelText = CancelText ?? parent.CancelText
    };
}

/// <summary>Localized strings for <c>Upload</c> and <c>FileDropzone</c> components.</summary>
[Since("1.0.13")]
public class UploadLocale
{
    /// <summary>Gets or sets the default upload button label.</summary>
    public string? UploadText { get; set; }
    /// <summary>Gets or sets the drag-and-drop title prompt.</summary>
    public string? DropzoneTitle { get; set; }
    /// <summary>Gets or sets the drag-and-drop active hover prompt.</summary>
    public string? DropHereText { get; set; }
    /// <summary>Gets or sets the drag-and-drop description.</summary>
    public string? DropzoneDescription { get; set; }
    /// <summary>Gets or sets the "Remove all" action label.</summary>
    public string? RemoveAllText { get; set; }
    /// <summary>Gets or sets the ready status label.</summary>
    public string? ReadyText { get; set; }

    internal UploadLocale MergeOnto(UploadLocale parent) => new()
    {
        UploadText = UploadText ?? parent.UploadText,
        DropzoneTitle = DropzoneTitle ?? parent.DropzoneTitle,
        DropHereText = DropHereText ?? parent.DropHereText,
        DropzoneDescription = DropzoneDescription ?? parent.DropzoneDescription,
        RemoveAllText = RemoveAllText ?? parent.RemoveAllText,
        ReadyText = ReadyText ?? parent.ReadyText
    };
}

/// <summary>Localized strings for <c>CopyButton</c> components.</summary>
[Since("1.0.13")]
public class CopyButtonLocale
{
    /// <summary>Gets or sets the default copy label.</summary>
    public string? CopyText { get; set; }
    /// <summary>Gets or sets the copied feedback label.</summary>
    public string? CopiedText { get; set; }

    internal CopyButtonLocale MergeOnto(CopyButtonLocale parent) => new()
    {
        CopyText = CopyText ?? parent.CopyText,
        CopiedText = CopiedText ?? parent.CopiedText
    };
}

/// <summary>Localized strings for <c>PromptInput</c> components.</summary>
[Since("1.0.13")]
public class PromptInputLocale
{
    /// <summary>Gets or sets the default prompt placeholder.</summary>
    public string? Placeholder { get; set; }
    /// <summary>Gets or sets the Send button label.</summary>
    public string? SendText { get; set; }
    /// <summary>Gets or sets the Stop button label.</summary>
    public string? StopText { get; set; }
    /// <summary>Gets or sets the keyboard submit hint text (e.g., <c>"to send"</c>).</summary>
    public string? SubmitHintText { get; set; }

    internal PromptInputLocale MergeOnto(PromptInputLocale parent) => new()
    {
        Placeholder = Placeholder ?? parent.Placeholder,
        SendText = SendText ?? parent.SendText,
        StopText = StopText ?? parent.StopText,
        SubmitHintText = SubmitHintText ?? parent.SubmitHintText
    };
}

/// <summary>Localized strings for <c>SignaturePad</c> components.</summary>
[Since("1.0.13")]
public class SignaturePadLocale
{
    /// <summary>Gets or sets the placeholder prompt inside the canvas.</summary>
    public string? Placeholder { get; set; }
    /// <summary>Gets or sets the Undo button label.</summary>
    public string? UndoText { get; set; }
    /// <summary>Gets or sets the Clear button label.</summary>
    public string? ClearText { get; set; }
    /// <summary>Gets or sets the empty status label.</summary>
    public string? EmptyStatusText { get; set; }

    internal SignaturePadLocale MergeOnto(SignaturePadLocale parent) => new()
    {
        Placeholder = Placeholder ?? parent.Placeholder,
        UndoText = UndoText ?? parent.UndoText,
        ClearText = ClearText ?? parent.ClearText,
        EmptyStatusText = EmptyStatusText ?? parent.EmptyStatusText
    };
}

/// <summary>Localized strings for <c>MarkdownEditor</c> components.</summary>
[Since("1.0.13")]
public class MarkdownEditorLocale
{
    /// <summary>Gets or sets the Write mode tab label.</summary>
    public string? WriteText { get; set; }
    /// <summary>Gets or sets the Preview mode tab label.</summary>
    public string? PreviewText { get; set; }
    /// <summary>Gets or sets the Split mode tab label.</summary>
    public string? SplitText { get; set; }
    /// <summary>Gets or sets the textarea placeholder.</summary>
    public string? Placeholder { get; set; }
    /// <summary>Gets or sets the footer hint (e.g., <c>"Markdown supported"</c>).</summary>
    public string? SupportedHintText { get; set; }
    /// <summary>Gets or sets the words counter unit.</summary>
    public string? WordsText { get; set; }
    /// <summary>Gets or sets the characters counter unit.</summary>
    public string? CharsText { get; set; }
    /// <summary>Gets or sets the empty preview text.</summary>
    public string? EmptyPreviewText { get; set; }

    internal MarkdownEditorLocale MergeOnto(MarkdownEditorLocale parent) => new()
    {
        WriteText = WriteText ?? parent.WriteText,
        PreviewText = PreviewText ?? parent.PreviewText,
        SplitText = SplitText ?? parent.SplitText,
        Placeholder = Placeholder ?? parent.Placeholder,
        SupportedHintText = SupportedHintText ?? parent.SupportedHintText,
        WordsText = WordsText ?? parent.WordsText,
        CharsText = CharsText ?? parent.CharsText,
        EmptyPreviewText = EmptyPreviewText ?? parent.EmptyPreviewText
    };
}

/// <summary>Localized strings for <c>Tour</c> components.</summary>
[Since("1.0.13")]
public class TourLocale
{
    /// <summary>Gets or sets the Previous button label.</summary>
    public string? PreviousText { get; set; }
    /// <summary>Gets or sets the Next button label.</summary>
    public string? NextText { get; set; }
    /// <summary>Gets or sets the Finish button label.</summary>
    public string? FinishText { get; set; }
    /// <summary>Gets or sets the Close tour accessible label.</summary>
    public string? CloseLabel { get; set; }

    internal TourLocale MergeOnto(TourLocale parent) => new()
    {
        PreviousText = PreviousText ?? parent.PreviousText,
        NextText = NextText ?? parent.NextText,
        FinishText = FinishText ?? parent.FinishText,
        CloseLabel = CloseLabel ?? parent.CloseLabel
    };
}

/// <summary>Localized strings for <c>CommandPalette</c> components.</summary>
[Since("1.0.13")]
public class CommandPaletteLocale
{
    /// <summary>Gets or sets the search input placeholder.</summary>
    public string? Placeholder { get; set; }
    /// <summary>Gets or sets the empty results text.</summary>
    public string? EmptyText { get; set; }
    /// <summary>Gets or sets the navigate footer hint.</summary>
    public string? NavigateHint { get; set; }
    /// <summary>Gets or sets the select footer hint.</summary>
    public string? SelectHint { get; set; }
    /// <summary>Gets or sets the close footer hint.</summary>
    public string? CloseHint { get; set; }

    internal CommandPaletteLocale MergeOnto(CommandPaletteLocale parent) => new()
    {
        Placeholder = Placeholder ?? parent.Placeholder,
        EmptyText = EmptyText ?? parent.EmptyText,
        NavigateHint = NavigateHint ?? parent.NavigateHint,
        SelectHint = SelectHint ?? parent.SelectHint,
        CloseHint = CloseHint ?? parent.CloseHint
    };
}

/// <summary>Localized strings for <c>ChatBubble</c> components.</summary>
[Since("1.0.13")]
public class ChatBubbleLocale
{
    /// <summary>Gets or sets the accessible label for the typing indicator.</summary>
    public string? TypingLabel { get; set; }
    /// <summary>Gets or sets the reasoning steps header label.</summary>
    public string? ReasoningLabel { get; set; }
    /// <summary>Gets or sets the helpful feedback accessible label.</summary>
    public string? HelpfulLabel { get; set; }
    /// <summary>Gets or sets the not-helpful feedback accessible label.</summary>
    public string? NotHelpfulLabel { get; set; }

    internal ChatBubbleLocale MergeOnto(ChatBubbleLocale parent) => new()
    {
        TypingLabel = TypingLabel ?? parent.TypingLabel,
        ReasoningLabel = ReasoningLabel ?? parent.ReasoningLabel,
        HelpfulLabel = HelpfulLabel ?? parent.HelpfulLabel,
        NotHelpfulLabel = NotHelpfulLabel ?? parent.NotHelpfulLabel
    };
}

/// <summary>Localized strings for <c>DiffViewer</c> components.</summary>
[Since("1.0.13")]
public class DiffViewerLocale
{
    /// <summary>Gets or sets the default original pane title.</summary>
    public string? OriginalTitle { get; set; }
    /// <summary>Gets or sets the default modified pane title.</summary>
    public string? ModifiedTitle { get; set; }
    /// <summary>Gets or sets the Split view toggle label.</summary>
    public string? SplitText { get; set; }
    /// <summary>Gets or sets the Unified view toggle label.</summary>
    public string? UnifiedText { get; set; }

    internal DiffViewerLocale MergeOnto(DiffViewerLocale parent) => new()
    {
        OriginalTitle = OriginalTitle ?? parent.OriginalTitle,
        ModifiedTitle = ModifiedTitle ?? parent.ModifiedTitle,
        SplitText = SplitText ?? parent.SplitText,
        UnifiedText = UnifiedText ?? parent.UnifiedText
    };
}

/// <summary>Localized strings for <c>QRCode</c> components.</summary>
[Since("1.0.13")]
public class QRCodeLocale
{
    /// <summary>Gets or sets the loading state label.</summary>
    public string? LoadingText { get; set; }
    /// <summary>Gets or sets the expired state label.</summary>
    public string? ExpiredText { get; set; }
    /// <summary>Gets or sets the refresh button label.</summary>
    public string? RefreshText { get; set; }

    internal QRCodeLocale MergeOnto(QRCodeLocale parent) => new()
    {
        LoadingText = LoadingText ?? parent.LoadingText,
        ExpiredText = ExpiredText ?? parent.ExpiredText,
        RefreshText = RefreshText ?? parent.RefreshText
    };
}

/// <summary>Localized strings for <c>Carousel</c> components.</summary>
[Since("1.0.14")]
public class CarouselLocale
{
    /// <summary>Gets or sets the accessible label for the previous slide button.</summary>
    public string? PreviousSlideText { get; set; }
    /// <summary>Gets or sets the accessible label for the next slide button.</summary>
    public string? NextSlideText { get; set; }

    internal CarouselLocale MergeOnto(CarouselLocale parent) => new()
    {
        PreviousSlideText = PreviousSlideText ?? parent.PreviousSlideText,
        NextSlideText = NextSlideText ?? parent.NextSlideText
    };
}
