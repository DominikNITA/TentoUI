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
    /// <summary>Gets or sets the default input placeholder text.</summary>
    public string? Placeholder { get; set; }

    /// <summary>Gets or sets the "Today" quick-select button text.</summary>
    public string? TodayText { get; set; }

    /// <summary>Gets or sets the clear button accessible label or text.</summary>
    public string? ClearText { get; set; }

    internal DatePickerLocale MergeOnto(DatePickerLocale parent) => new()
    {
        Placeholder = Placeholder ?? parent.Placeholder,
        TodayText = TodayText ?? parent.TodayText,
        ClearText = ClearText ?? parent.ClearText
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
