namespace TentoUI.Configuration;

/// <summary>
/// Immutable cascading configuration context provided by <see cref="TentoConfigProvider"/>.
/// </summary>
/// <param name="Theme">Active theme token configuration.</param>
/// <param name="DarkMode">Whether dark mode is currently enabled.</param>
/// <param name="ComponentSize">Default size preset for child components.</param>
/// <param name="Direction">Text and layout reading direction.</param>
/// <param name="ThemeMode">Configured theme mode (<see cref="TentoUI.ThemeMode.Light"/>, <see cref="TentoUI.ThemeMode.Dark"/>, or <see cref="TentoUI.ThemeMode.System"/>).</param>
/// <param name="DensityMode">Configured spacing density mode (<see cref="TentoUI.DensityMode.Default"/> or <see cref="TentoUI.DensityMode.Compact"/>).</param>
/// <param name="InputVariant">Default visual variant for form entry components.</param>
/// <param name="Locale">Active localization dictionary for child components.</param>
public record TentoConfigContext(
    TentoTheme Theme,
    bool DarkMode,
    ComponentSize ComponentSize,
    Direction Direction,
    ThemeMode ThemeMode = ThemeMode.System,
    DensityMode DensityMode = DensityMode.Default,
    InputVariant InputVariant = InputVariant.Outlined,
    TentoLocaleOptions? Locale = null
);
