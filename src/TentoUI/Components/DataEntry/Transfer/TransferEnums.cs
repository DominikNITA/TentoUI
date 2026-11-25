namespace TentoUI;

/// <summary>
/// Represents a transferable item displayed in a Transfer component.
/// </summary>
public class TransferItem
{
    /// <summary>Gets or sets the unique key identifying the item.</summary>
    public string Key { get; set; } = string.Empty;
    /// <summary>Gets or sets the display title of the item.</summary>
    public string Title { get; set; } = string.Empty;
    /// <summary>Gets or sets an optional description for the item.</summary>
    public string? Description { get; set; }
    /// <summary>Gets or sets a value indicating whether the item is disabled.</summary>
    public bool Disabled { get; set; }

    /// <summary>
    /// Initializes a new instance of the <see cref="TransferItem"/> class.
    /// </summary>
    public TransferItem() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="TransferItem"/> class with the specified key, title, description, and disabled state.
    /// </summary>
    /// <param name="key">The unique key identifying the item.</param>
    /// <param name="title">The display title of the item.</param>
    /// <param name="description">An optional description for the item.</param>
    /// <param name="disabled">Whether the item is disabled.</param>
    public TransferItem(string key, string title, string? description = null, bool disabled = false)
    {
        Key = key;
        Title = title;
        Description = description;
        Disabled = disabled;
    }
}
