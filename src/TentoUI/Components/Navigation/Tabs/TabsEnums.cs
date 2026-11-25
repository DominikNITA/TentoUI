using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the visual style of a <see cref="Tabs"/> component.
/// </summary>
public enum TabType
{
    /// <summary>Standard underline tab bar.</summary>
    Line,
    /// <summary>Card-styled tab bar.</summary>
    Card,
    /// <summary>Card-styled tab bar supporting add and close actions.</summary>
    EditableCard
}

/// <summary>
/// Specifies the placement of the tab bar relative to the tab content.
/// </summary>
public enum TabPosition
{
    /// <summary>Tab bar above the content.</summary>
    Top,
    /// <summary>Tab bar below the content.</summary>
    Bottom,
    /// <summary>Tab bar to the left of the content.</summary>
    Left,
    /// <summary>Tab bar to the right of the content.</summary>
    Right
}

/// <summary>
/// Event arguments emitted when a tab is added or removed in an editable <see cref="Tabs"/> component.
/// </summary>
public class TabEditEventArgs
{
    /// <summary>Gets or sets the edit action (<c>"add"</c> or <c>"remove"</c>).</summary>
    public string Action { get; set; } = string.Empty; // "add" or "remove"

    /// <summary>Gets or sets the key of the affected tab, if applicable.</summary>
    public string? Key { get; set; }
}

/// <summary>
/// Describes a registered tab pane within a <see cref="Tabs"/> container.
/// </summary>
public class TabPaneInfo
{
    /// <summary>Gets or sets the unique key identifying this tab pane.</summary>
    public string Key { get; set; } = string.Empty;

    /// <summary>Gets or sets the text label for the tab header.</summary>
    public string? Tab { get; set; }

    /// <summary>Gets or sets a custom render fragment for the tab header.</summary>
    public RenderFragment? TabTemplate { get; set; }

    /// <summary>Gets or sets a custom icon render fragment for the tab header.</summary>
    public RenderFragment? Icon { get; set; }

    /// <summary>Gets or sets a value indicating whether this tab is disabled.</summary>
    public bool Disabled { get; set; }

    /// <summary>Gets or sets a value indicating whether this tab can be closed in editable card mode.</summary>
    public bool Closable { get; set; } = true;

    /// <summary>Gets or sets the body content of the tab pane.</summary>
    public RenderFragment? Content { get; set; }
}

/// <summary>
/// Coordinates registered <see cref="TabPaneInfo"/> items and active tab selection within <see cref="Tabs"/>.
/// </summary>
public class TabsContext
{
    private readonly System.Collections.Generic.List<TabPaneInfo> _panes = new();

    /// <summary>Occurs when the registered panes or active tab key changes.</summary>
    public event Action? OnStateChange;

    /// <summary>Gets the read-only list of registered tab panes.</summary>
    public IReadOnlyList<TabPaneInfo> Panes => _panes.AsReadOnly();

    /// <summary>Gets or sets the key of the currently active tab pane.</summary>
    public string? ActiveKey { get; set; }

    /// <summary>
    /// Registers or replaces a tab pane and selects it if no active tab is set.
    /// </summary>
    /// <param name="pane">Tab pane metadata to register.</param>
    public void RegisterPane(TabPaneInfo pane)
    {
        var existing = _panes.FirstOrDefault(p => p.Key == pane.Key);
        if (existing == pane)
        {
            return;
        }

        if (existing != null)
        {
            _panes.Remove(existing);
        }
        _panes.Add(pane);

        if (string.IsNullOrEmpty(ActiveKey) && !pane.Disabled)
        {
            ActiveKey = pane.Key;
        }

        OnStateChange?.Invoke();
    }

    /// <summary>
    /// Notifies subscribers that a registered pane's properties have changed.
    /// </summary>
    public void NotifyPaneUpdated()
    {
        OnStateChange?.Invoke();
    }

    /// <summary>
    /// Unregisters a tab pane by key and selects an available fallback tab if it was active.
    /// </summary>
    /// <param name="key">Key of the tab pane to remove.</param>
    public void UnregisterPane(string key)
    {
        _panes.RemoveAll(p => p.Key == key);
        if (ActiveKey == key && _panes.Any())
        {
            ActiveKey = _panes.FirstOrDefault(p => !p.Disabled)?.Key;
        }
        OnStateChange?.Invoke();
    }

    /// <summary>
    /// Sets the active tab key and notifies subscribers.
    /// </summary>
    /// <param name="key">Key of the tab pane to activate.</param>
    public void SetActiveKey(string key)
    {
        ActiveKey = key;
        OnStateChange?.Invoke();
    }
}
