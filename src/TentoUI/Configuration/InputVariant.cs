namespace TentoUI;

/// <summary>
/// Defines visual border and background variants for form entry components.
/// </summary>
public enum InputVariant
{
    /// <summary>Standard outlined input with a full border and surface background.</summary>
    Outlined,

    /// <summary>Filled input with a subtle tinted background and border on focus or status.</summary>
    Filled,

    /// <summary>Borderless input with no border or shadow.</summary>
    Borderless,

    /// <summary>Underlined input with a bottom border only and no side or top borders.</summary>
    Underlined
}
