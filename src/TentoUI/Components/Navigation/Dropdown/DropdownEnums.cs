namespace TentoUI;

/// <summary>
/// Specifies the user interaction that opens a <see cref="Dropdown"/> menu.
/// </summary>
public enum DropdownTrigger
{
    /// <summary>Opens the dropdown when the trigger element is clicked.</summary>
    Click,
    /// <summary>Opens the dropdown when the pointer hovers over the trigger element.</summary>
    Hover
}

/// <summary>
/// Specifies the popup placement of a <see cref="Dropdown"/> menu relative to its trigger.
/// </summary>
public enum DropdownPlacement
{
    /// <summary>Aligns the menu below the trigger, flush left.</summary>
    BottomLeft,
    /// <summary>Aligns the menu below the trigger, flush right.</summary>
    BottomRight,
    /// <summary>Centers the menu below the trigger.</summary>
    BottomCenter,
    /// <summary>Aligns the menu above the trigger, flush left.</summary>
    TopLeft,
    /// <summary>Aligns the menu above the trigger, flush right.</summary>
    TopRight,
    /// <summary>Centers the menu above the trigger.</summary>
    TopCenter
}

/// <summary>
/// Represents an item within a <see cref="Dropdown"/> menu.
/// </summary>
/// <param name="Key">Unique identifier for the menu item.</param>
/// <param name="Label">Display text for the menu item.</param>
/// <param name="Icon">Optional icon name.</param>
/// <param name="Disabled">Whether the item is disabled.</param>
/// <param name="Danger">Whether the item represents a destructive action.</param>
/// <param name="DividerBefore">Whether to render a divider above this item.</param>
/// <param name="Shortcut">Optional keyboard shortcut hint.</param>
public record DropdownMenuItem(
    string Key,
    string Label,
    string? Icon = null,
    bool Disabled = false,
    bool Danger = false,
    bool DividerBefore = false,
    string? Shortcut = null);
