namespace TentoUI;

/// <summary>
/// Represents a date range with optional start and end dates.
/// </summary>
/// <param name="Start">The inclusive start date, or <c>null</c> if unset.</param>
/// <param name="End">The inclusive end date, or <c>null</c> if unset.</param>
public record DateRange(DateTime? Start, DateTime? End);

/// <summary>
/// Represents a date range with optional <see cref="DateOnly"/> start and end dates.
/// </summary>
/// <param name="Start">The inclusive start date, or <c>null</c> if unset.</param>
/// <param name="End">The inclusive end date, or <c>null</c> if unset.</param>
[Since("1.0.12")]
public record DateOnlyRange(DateOnly? Start, DateOnly? End);

/// <summary>
/// Represents a named preset date range for range picker components.
/// </summary>
/// <param name="Label">The display label for the preset.</param>
/// <param name="Start">The preset start date.</param>
/// <param name="End">The preset end date.</param>
public record DateRangePreset(string Label, DateTime Start, DateTime End);

/// <summary>
/// Represents a time-of-day range with optional start and end times.
/// </summary>
/// <param name="Start">The start time, or <c>null</c> if unset.</param>
/// <param name="End">The end time, or <c>null</c> if unset.</param>
public record TimeRange(TimeOnly? Start, TimeOnly? End);
