namespace TentoUI;

/// <summary>
/// Specifies the visual theme for a <see cref="LayoutSider"/> component.
/// </summary>
public enum SiderTheme
{
    /// <summary>Light color theme.</summary>
    Light,
    /// <summary>Dark color theme.</summary>
    Dark
}

/// <summary>
/// Responsive viewport breakpoint thresholds for layout components.
/// </summary>
public enum Breakpoint
{
    /// <summary>No breakpoint constraint.</summary>
    None,
    /// <summary>Extra-small viewport (&lt; 576px).</summary>
    Xs,
    /// <summary>Small viewport (&gt;= 576px).</summary>
    Sm,
    /// <summary>Medium viewport (&gt;= 768px).</summary>
    Md,
    /// <summary>Large viewport (&gt;= 992px).</summary>
    Lg,
    /// <summary>Extra-large viewport (&gt;= 1200px).</summary>
    Xl,
    /// <summary>Extra-extra-large viewport (&gt;= 1600px).</summary>
    Xxl
}

/// <summary>
/// Tracks registered sider components within a <see cref="Layout"/> container.
/// </summary>
public class LayoutContext
{
    private int _siderCount = 0;

    /// <summary>
    /// Occurs when the registered sider count changes.
    /// </summary>
    public event Action? OnChange;

    /// <summary>
    /// Gets a value indicating whether at least one sider is registered in the layout.
    /// </summary>
    public bool HasSider => _siderCount > 0;

    /// <summary>
    /// Registers a sider component with the layout and notifies subscribers.
    /// </summary>
    public void RegisterSider()
    {
        _siderCount++;
        OnChange?.Invoke();
    }

    /// <summary>
    /// Unregisters a sider component from the layout and notifies subscribers.
    /// </summary>
    public void UnregisterSider()
    {
        _siderCount = Math.Max(0, _siderCount - 1);
        OnChange?.Invoke();
    }
}
