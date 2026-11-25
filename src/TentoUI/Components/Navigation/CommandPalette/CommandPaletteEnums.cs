namespace TentoUI;

/// <summary>
/// Represents an actionable item displayed in a <see cref="CommandPalette"/>.
/// </summary>
/// <param name="Key">Unique identifier for the command item.</param>
/// <param name="Title">Primary display title of the command.</param>
/// <param name="Category">Optional group category heading.</param>
/// <param name="Subtitle">Optional secondary descriptive text.</param>
/// <param name="Icon">Optional icon name or markup.</param>
/// <param name="Shortcut">Optional keyboard shortcut hint.</param>
/// <param name="Href">Optional navigation URL.</param>
/// <param name="Disabled">Whether the command item is disabled.</param>
/// <param name="Keywords">Optional search keywords for filtering.</param>
public record CommandItem(
    string Key,
    string Title,
    string? Category = null,
    string? Subtitle = null,
    string? Icon = null,
    string? Shortcut = null,
    string? Href = null,
    bool Disabled = false,
    string[]? Keywords = null);
