global using TentoUI.Extensibility;

namespace TentoUI.Extensibility;

/// <summary>
/// Indicates the TentoUI release version in which a component or parameter was introduced.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property | AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Struct | AttributeTargets.Enum, AllowMultiple = false, Inherited = true)]
public sealed class SinceAttribute : Attribute
{
    /// <summary>Gets the release version in which the member was introduced.</summary>
    public string Version { get; }
    /// <summary>Gets or sets optional notes about the introduction or change.</summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Initializes a new instance of <see cref="SinceAttribute"/> with the specified version string.
    /// </summary>
    /// <param name="version">The TentoUI release version string.</param>
    public SinceAttribute(string version)
    {
        Version = version;
    }
}
