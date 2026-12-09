namespace TentoUI.Extensibility;

/// <summary>
/// Fluent builder for composing conditional CSS class strings.
/// </summary>
public class CssBuilder
{
    private readonly System.Text.StringBuilder _sb = new();

    /// <summary>
    /// Initializes an empty <see cref="CssBuilder"/>.
    /// </summary>
    public CssBuilder() { }

    /// <summary>
    /// Initializes a <see cref="CssBuilder"/> with an initial CSS class string.
    /// </summary>
    /// <param name="initialClass">Optional initial CSS class or space-delimited classes.</param>
    public CssBuilder(string? initialClass)
    {
        if (!string.IsNullOrWhiteSpace(initialClass))
            _sb.Append(initialClass.Trim());
    }

    /// <summary>
    /// Creates a new <see cref="CssBuilder"/> initialized with <paramref name="initialClass"/>.
    /// </summary>
    /// <param name="initialClass">Optional initial CSS class or space-delimited classes.</param>
    /// <returns>A new <see cref="CssBuilder"/> instance.</returns>
    [Since("1.0.13")]
    public static CssBuilder Default(string? initialClass = null) => new(initialClass);

    /// <summary>
    /// Appends a CSS class when <paramref name="condition"/> is <c>true</c>.
    /// </summary>
    /// <param name="value">The CSS class name(s) to append.</param>
    /// <param name="condition">Whether the class should be included.</param>
    /// <returns>The current <see cref="CssBuilder"/> instance for chaining.</returns>
    public CssBuilder AddClass(string? value, bool condition = true)
    {
        if (condition && !string.IsNullOrWhiteSpace(value))
        {
            if (_sb.Length > 0)
                _sb.Append(' ');
            _sb.Append(value.Trim());
        }
        return this;
    }

    /// <summary>
    /// Appends a CSS class when <paramref name="condition"/> evaluates to <c>true</c>.
    /// </summary>
    /// <param name="value">The CSS class name(s) to append.</param>
    /// <param name="condition">Optional predicate evaluated to determine inclusion.</param>
    /// <returns>The current <see cref="CssBuilder"/> instance for chaining.</returns>
    public CssBuilder AddClass(string? value, Func<bool>? condition) =>
        AddClass(value, condition?.Invoke() ?? false);

    /// <summary>
    /// Appends any <c>class</c> value present in an unmatched attribute dictionary.
    /// </summary>
    /// <param name="attributes">The component attribute dictionary.</param>
    /// <returns>The current <see cref="CssBuilder"/> instance for chaining.</returns>
    public CssBuilder AddClassFromAttributes(IReadOnlyDictionary<string, object>? attributes)
    {
        if (attributes != null && attributes.TryGetValue("class", out var classVal) && classVal != null)
        {
            AddClass(classVal.ToString());
        }
        return this;
    }

    /// <summary>
    /// Builds the final space-delimited CSS class string.
    /// </summary>
    /// <returns>The composed CSS class string.</returns>
    public string Build() => _sb.ToString();

    /// <inheritdoc />
    public override string ToString() => Build();
}
