namespace TentoUI;

/// <summary>
/// Represents an option item in a <see cref="CheckboxGroup{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">The value type of the option.</typeparam>
public class CheckboxOption<TValue>
{
    /// <summary>Gets or sets the option value.</summary>
    public TValue Value { get; set; } = default!;

    /// <summary>Gets or sets the display label for the option.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the option is disabled.</summary>
    public bool Disabled { get; set; }

    /// <summary>Initializes a new instance of <see cref="CheckboxOption{TValue}"/>.</summary>
    public CheckboxOption() { }

    /// <summary>
    /// Initializes a new instance of <see cref="CheckboxOption{TValue}"/> with the specified values.
    /// </summary>
    /// <param name="value">The option value.</param>
    /// <param name="label">The display label.</param>
    /// <param name="disabled">Whether the option is disabled.</param>
    public CheckboxOption(TValue value, string label, bool disabled = false)
    {
        Value = value;
        Label = label;
        Disabled = disabled;
    }
}
