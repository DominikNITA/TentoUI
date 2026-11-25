namespace TentoUI.Extensibility;

/// <summary>
/// Fluent builder for composing inline CSS style declarations.
/// </summary>
public class StyleBuilder
{
    private readonly System.Text.StringBuilder _sb = new();

    /// <summary>
    /// Initializes an empty <see cref="StyleBuilder"/>.
    /// </summary>
    public StyleBuilder() { }

    /// <summary>
    /// Initializes a <see cref="StyleBuilder"/> with an initial CSS style string.
    /// </summary>
    /// <param name="initialStyle">Optional initial inline CSS declaration string.</param>
    public StyleBuilder(string? initialStyle)
    {
        if (!string.IsNullOrWhiteSpace(initialStyle))
        {
            _sb.Append(initialStyle.Trim());
            if (!initialStyle.TrimEnd().EndsWith(';'))
                _sb.Append(';');
        }
    }

    /// <summary>
    /// Appends a raw CSS style declaration when <paramref name="condition"/> is <c>true</c>.
    /// </summary>
    /// <param name="style">The CSS declaration string to append.</param>
    /// <param name="condition">Whether the declaration should be included.</param>
    /// <returns>The current <see cref="StyleBuilder"/> instance for chaining.</returns>
    public StyleBuilder AddStyle(string? style, bool condition = true)
    {
        if (condition && !string.IsNullOrWhiteSpace(style))
        {
            var trimmed = style.Trim();
            if (_sb.Length > 0 && !_sb.ToString().TrimEnd().EndsWith(';'))
                _sb.Append("; ");
            else if (_sb.Length > 0)
                _sb.Append(' ');

            _sb.Append(trimmed);
            if (!trimmed.EndsWith(';'))
                _sb.Append(';');
        }
        return this;
    }

    /// <summary>
    /// Appends a CSS <paramref name="property"/> and <paramref name="value"/> pair when <paramref name="condition"/> is <c>true</c>.
    /// </summary>
    /// <param name="property">The CSS property name.</param>
    /// <param name="value">The CSS property value.</param>
    /// <param name="condition">Whether the declaration should be included.</param>
    /// <returns>The current <see cref="StyleBuilder"/> instance for chaining.</returns>
    public StyleBuilder AddStyle(string property, string? value, bool condition = true)
    {
        if (condition && !string.IsNullOrWhiteSpace(property) && !string.IsNullOrWhiteSpace(value))
        {
            AddStyle($"{property}: {value};");
        }
        return this;
    }

    /// <summary>
    /// Appends a raw CSS style string when <paramref name="condition"/> is <c>true</c>.
    /// </summary>
    /// <param name="rawStyle">The raw CSS declaration string.</param>
    /// <param name="condition">Whether the declaration should be included.</param>
    /// <returns>The current <see cref="StyleBuilder"/> instance for chaining.</returns>
    public StyleBuilder AddRaw(string? rawStyle, bool condition = true) => AddStyle(rawStyle, condition);

    /// <summary>
    /// Builds the final inline CSS style string.
    /// </summary>
    /// <returns>The composed inline CSS style string.</returns>
    public string Build() => _sb.ToString();

    /// <inheritdoc />
    public override string ToString() => Build();
}
