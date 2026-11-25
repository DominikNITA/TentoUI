namespace TentoUI;

/// <summary>
/// Specifies the layout mode of a <see cref="Menu"/> component.
/// </summary>
public enum MenuMode
{
    /// <summary>Horizontal top-bar menu.</summary>
    Horizontal,
    /// <summary>Vertical menu with floating submenus.</summary>
    Vertical,
    /// <summary>Vertical menu with inline expandable submenus.</summary>
    Inline
}

/// <summary>
/// Specifies the color theme of a <see cref="Menu"/> component.
/// </summary>
public enum MenuTheme
{
    /// <summary>Light color theme.</summary>
    Light,
    /// <summary>Dark color theme.</summary>
    Dark
}

/// <summary>
/// Event arguments emitted when a <see cref="Menu"/> item is selected.
/// </summary>
public class MenuSelectEventArgs
{
    /// <summary>Gets or sets the key of the selected menu item.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the associated item data, if any.</summary>
    public object? Item { get; set; }
}

/// <summary>
/// Coordinates selection, open submenus, and keyboard navigation within a <see cref="Menu"/>.
/// </summary>
public class MenuContext
{
    /// <summary>Gets or sets the current menu layout mode.</summary>
    public MenuMode Mode { get; set; } = MenuMode.Inline;

    /// <summary>Gets or sets the current menu color theme.</summary>
    public MenuTheme Theme { get; set; } = MenuTheme.Light;

    /// <summary>Gets or sets the key of the currently selected menu item.</summary>
    public string? SelectedKey { get; set; }

    /// <summary>Gets or sets the list of currently expanded submenu keys.</summary>
    public System.Collections.Generic.List<string> OpenKeys { get; set; } = new();

    /// <summary>Gets or sets a value indicating whether the inline menu is collapsed.</summary>
    public bool Collapsed { get; set; }

    private readonly System.Collections.Generic.List<(string Key, bool Disabled)> _registeredItems = new();

    /// <summary>Gets the registered menu items and their disabled states in registration order.</summary>
    public IReadOnlyList<(string Key, bool Disabled)> RegisteredItems => _registeredItems;

    /// <summary>Occurs when selection or open submenu state changes.</summary>
    public event Action? OnStateChange;

    /// <summary>
    /// Registers a menu item key and its disabled state.
    /// </summary>
    /// <param name="key">Unique key of the menu item.</param>
    /// <param name="disabled">Whether the item is disabled.</param>
    public void RegisterItem(string key, bool disabled)
    {
        if (string.IsNullOrEmpty(key)) return;
        var idx = _registeredItems.FindIndex(i => i.Key == key);
        if (idx >= 0)
        {
            _registeredItems[idx] = (key, disabled);
        }
        else
        {
            _registeredItems.Add((key, disabled));
        }
    }

    /// <summary>
    /// Updates the disabled state of an existing menu item or registers it if absent.
    /// </summary>
    /// <param name="key">Unique key of the menu item.</param>
    /// <param name="disabled">Updated disabled state.</param>
    public void UpdateItem(string key, bool disabled)
    {
        if (string.IsNullOrEmpty(key)) return;
        var idx = _registeredItems.FindIndex(i => i.Key == key);
        if (idx >= 0)
        {
            _registeredItems[idx] = (key, disabled);
        }
        else
        {
            _registeredItems.Add((key, disabled));
        }
    }

    /// <summary>
    /// Removes a menu item from registration.
    /// </summary>
    /// <param name="key">Unique key of the menu item to remove.</param>
    public void UnregisterItem(string key)
    {
        _registeredItems.RemoveAll(i => i.Key == key);
    }

    /// <summary>
    /// Selects the menu item with the specified key and notifies subscribers.
    /// </summary>
    /// <param name="key">Key of the item to select.</param>
    public void SelectKey(string key)
    {
        SelectedKey = key;
        OnStateChange?.Invoke();
    }

    /// <summary>
    /// Selects the next enabled menu item after <paramref name="currentKey"/>.
    /// </summary>
    /// <param name="currentKey">Key of the currently active item.</param>
    public void SelectNext(string currentKey)
    {
        var enabled = _registeredItems.Where(i => !i.Disabled).Select(i => i.Key).ToList();
        if (enabled.Count == 0) return;
        var idx = enabled.IndexOf(currentKey);
        var nextIdx = (idx + 1) % enabled.Count;
        SelectKey(enabled[nextIdx]);
    }

    /// <summary>
    /// Selects the previous enabled menu item before <paramref name="currentKey"/>.
    /// </summary>
    /// <param name="currentKey">Key of the currently active item.</param>
    public void SelectPrevious(string currentKey)
    {
        var enabled = _registeredItems.Where(i => !i.Disabled).Select(i => i.Key).ToList();
        if (enabled.Count == 0) return;
        var idx = enabled.IndexOf(currentKey);
        var prevIdx = (idx - 1 + enabled.Count) % enabled.Count;
        SelectKey(enabled[prevIdx]);
    }

    /// <summary>
    /// Toggles the expanded state of a submenu key and notifies subscribers.
    /// </summary>
    /// <param name="key">Key of the submenu to toggle.</param>
    public void ToggleOpenKey(string key)
    {
        if (OpenKeys.Contains(key))
            OpenKeys.Remove(key);
        else
            OpenKeys.Add(key);
        OnStateChange?.Invoke();
    }

    /// <summary>
    /// Returns whether the specified key is currently selected.
    /// </summary>
    /// <param name="key">Menu item key to check.</param>
    public bool IsSelected(string key) => SelectedKey == key;

    /// <summary>
    /// Returns whether the specified submenu key is currently open.
    /// </summary>
    /// <param name="key">Submenu key to check.</param>
    public bool IsOpen(string key) => OpenKeys.Contains(key);
}
