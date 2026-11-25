namespace TentoUI;

/// <summary>
/// Specifies the preferred placement of a tooltip relative to its target element.
/// </summary>
public enum TooltipPlacement
{
    /// <summary>Centered above the target element.</summary>
    Top,

    /// <summary>Centered below the target element.</summary>
    Bottom,

    /// <summary>Centered to the left of the target element.</summary>
    Left,

    /// <summary>Centered to the right of the target element.</summary>
    Right,

    /// <summary>Above the target element, aligned to its left edge.</summary>
    TopLeft,

    /// <summary>Above the target element, aligned to its right edge.</summary>
    TopRight,

    /// <summary>Below the target element, aligned to its left edge.</summary>
    BottomLeft,

    /// <summary>Below the target element, aligned to its right edge.</summary>
    BottomRight
}

/// <summary>
/// Specifies the user interaction that triggers a tooltip to open.
/// </summary>
public enum TooltipTrigger
{
    /// <summary>Opens when the pointer hovers over the target element.</summary>
    Hover,

    /// <summary>Opens when the target element receives focus.</summary>
    Focus,

    /// <summary>Toggles when the target element is clicked.</summary>
    Click
}
