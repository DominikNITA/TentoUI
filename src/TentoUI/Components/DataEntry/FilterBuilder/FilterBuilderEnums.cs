namespace TentoUI;

/// <summary>
/// Specifies the logical operator used to combine filter rules.
/// </summary>
public enum FilterLogicalOperator
{
    /// <summary>All rules must match.</summary>
    And,
    /// <summary>At least one rule must match.</summary>
    Or
}

/// <summary>
/// Specifies the comparison operator for an individual filter rule.
/// </summary>
public enum FilterComparisonOperator
{
    /// <summary>Matches when the field contains the value.</summary>
    Contains,
    /// <summary>Matches when the field equals the value.</summary>
    Equals,
    /// <summary>Matches when the field starts with the value.</summary>
    StartsWith,
    /// <summary>Matches when the field ends with the value.</summary>
    EndsWith,
    /// <summary>Matches when the field is greater than the value.</summary>
    GreaterThan,
    /// <summary>Matches when the field is less than the value.</summary>
    LessThan
}

/// <summary>
/// Defines a filterable field available in a FilterBuilder component.
/// </summary>
/// <param name="Key">The unique field key.</param>
/// <param name="Label">The display label for the field.</param>
/// <param name="Options">Optional predefined value options for the field.</param>
public record FilterFieldDefinition(
    string Key,
    string Label,
    string[]? Options = null);

/// <summary>
/// Represents a single filter rule in a FilterBuilder component.
/// </summary>
public class FilterRule
{
    /// <summary>Gets or sets the unique identifier for the rule.</summary>
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    /// <summary>Gets or sets the key of the target field.</summary>
    public string FieldKey { get; set; } = string.Empty;
    /// <summary>Gets or sets the comparison operator.</summary>
    public FilterComparisonOperator Operator { get; set; } = FilterComparisonOperator.Contains;
    /// <summary>Gets or sets the comparison value.</summary>
    public string Value { get; set; } = string.Empty;
}

/// <summary>
/// Rich payload emitted by <see cref="FilterBuilder.OnApplyRules"/> preserving full rules, comparison operators, and logical grouping.
/// </summary>
/// <param name="Rules">Snapshot of the active filter rules including field keys, comparison operators, and values.</param>
/// <param name="LogicalOperator">Whether rules are combined using <see cref="FilterLogicalOperator.And"/> or <see cref="FilterLogicalOperator.Or"/>.</param>
/// <param name="FlatFilters">Flat field-to-value dictionary equivalent to <see cref="FilterBuilder.ToTableFilters"/>.</param>
[Since("1.0.15")]
public record FilterApplyEventArgs(
    IReadOnlyList<FilterRule> Rules,
    FilterLogicalOperator LogicalOperator,
    IReadOnlyDictionary<string, string> FlatFilters);
