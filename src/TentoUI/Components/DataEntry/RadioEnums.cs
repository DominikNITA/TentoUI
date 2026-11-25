namespace TentoUI;

/// <summary>
/// Specifies the visual presentation style of options in a <see cref="RadioGroup{TValue}"/>.
/// </summary>
public enum RadioOptionType
{
    /// <summary>Standard circular radio controls.</summary>
    Default,
    /// <summary>Segmented button-style radio controls.</summary>
    Button
}

/// <summary>
/// Specifies the border and fill style for button-mode radio options.
/// </summary>
public enum RadioButtonStyle
{
    /// <summary>Outlined button appearance with highlighted border when selected.</summary>
    Outline,
    /// <summary>Solid filled background when selected.</summary>
    Solid
}

/// <summary>
/// Represents an option item in a <see cref="RadioGroup{TValue}"/>.
/// </summary>
/// <typeparam name="TValue">The value type of the radio option.</typeparam>
public class RadioOptionItem<TValue>
{
    /// <summary>Gets or sets the option value.</summary>
    public TValue Value { get; set; } = default!;

    /// <summary>Gets or sets the display label for the option.</summary>
    public string Label { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the option is disabled.</summary>
    public bool Disabled { get; set; }
}
