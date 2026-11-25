namespace TentoUI;

/// <summary>
/// Specifies the selection mode of a Select component.
/// </summary>
public enum SelectMode
{
    /// <summary>Allows selecting a single option.</summary>
    Single,
    /// <summary>Allows selecting multiple options.</summary>
    Multiple
}

/// <summary>
/// Represents an individual option item within a Select component.
/// </summary>
/// <typeparam name="TValue">The type of the option value.</typeparam>
public class SelectOptionItem<TValue>
{
    /// <summary>Gets or sets the option value.</summary>
    public TValue Value { get; set; } = default!;
    /// <summary>Gets or sets the display label for the option.</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>Gets or sets a value indicating whether the option is disabled.</summary>
    public bool Disabled { get; set; }
}
