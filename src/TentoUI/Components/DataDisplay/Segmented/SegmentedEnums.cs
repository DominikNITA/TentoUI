namespace TentoUI;

/// <summary>Represents an option item in a segmented control.</summary>
/// <typeparam name="TValue">The value type associated with the option.</typeparam>
/// <param name="Value">The underlying value of the option.</param>
/// <param name="Label">Optional display text for the option.</param>
/// <param name="Icon">Optional icon identifier for the option.</param>
/// <param name="Disabled">Whether the option is disabled.</param>
/// <param name="Template">Optional custom render template for the option.</param>
public record SegmentedOption<TValue>(
    TValue Value,
    string? Label = null,
    string? Icon = null,
    bool Disabled = false,
    Microsoft.AspNetCore.Components.RenderFragment? Template = null);
