namespace TentoUI.Configuration;

/// <summary>
/// Immutable cascading configuration context provided by <see cref="TentoConfigProvider"/>.
/// </summary>
/// <param name="Theme">Active theme token configuration.</param>
/// <param name="DarkMode">Whether dark mode is currently enabled.</param>
/// <param name="ComponentSize">Default size preset for child components.</param>
/// <param name="Direction">Text and layout reading direction.</param>
public record TentoConfigContext(
    TentoTheme Theme,
    bool DarkMode,
    ComponentSize ComponentSize,
    Direction Direction
);
