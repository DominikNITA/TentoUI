namespace TentoUI;

/// <summary>
/// Defines the color scheme resolution mode for <see cref="TentoConfigProvider"/>.
/// </summary>
public enum ThemeMode
{
    /// <summary>Always use the light color scheme.</summary>
    Light,

    /// <summary>Always use the dark color scheme.</summary>
    Dark,

    /// <summary>Follow the operating system or browser <c>prefers-color-scheme</c> setting.</summary>
    System
}
