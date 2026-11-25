namespace TentoUI;

/// <summary>
/// Represents a hierarchical option node in a Cascader component.
/// </summary>
public class CascaderOption
{
    /// <summary>Gets or sets the option value.</summary>
    public string Value { get; set; } = string.Empty;
    /// <summary>Gets or sets the display label for the option.</summary>
    public string Label { get; set; } = string.Empty;
    /// <summary>Gets or sets a value indicating whether the option is disabled.</summary>
    public bool Disabled { get; set; }
    /// <summary>Gets or sets the nested child options.</summary>
    public System.Collections.Generic.List<CascaderOption> Children { get; set; } = new();

    /// <summary>
    /// Initializes a new instance of the <see cref="CascaderOption"/> class.
    /// </summary>
    public CascaderOption() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="CascaderOption"/> class with the specified value, label, children, and disabled state.
    /// </summary>
    /// <param name="value">The option value.</param>
    /// <param name="label">The display label.</param>
    /// <param name="children">Optional child options.</param>
    /// <param name="disabled">Whether the option is disabled.</param>
    public CascaderOption(string value, string label, IEnumerable<CascaderOption>? children = null, bool disabled = false)
    {
        Value = value;
        Label = label;
        Disabled = disabled;
        if (children != null)
        {
            Children.AddRange(children);
        }
    }
}
