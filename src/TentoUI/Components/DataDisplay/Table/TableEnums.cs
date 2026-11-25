using System.Globalization;
using System.Linq.Expressions;
using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Specifies the row selection behavior for <see cref="Table{TItem}"/>.
/// </summary>
public enum RowSelectionMode
{
    /// <summary>Row selection is disabled.</summary>
    None,
    /// <summary>Only a single row can be selected at a time.</summary>
    Single,
    /// <summary>Multiple rows can be selected simultaneously.</summary>
    Multiple
}

/// <summary>
/// Specifies the sort direction for a table column.
/// </summary>
public enum SortDirection
{
    /// <summary>No sorting applied.</summary>
    None,
    /// <summary>Ascending sort order.</summary>
    Asc,
    /// <summary>Descending sort order.</summary>
    Desc
}

/// <summary>
/// Specifies how column filter values are matched against row data.
/// </summary>
public enum ColumnFilterMode
{
    /// <summary>Matches when the cell value contains the filter text.</summary>
    Contains,
    /// <summary>Matches when the cell value starts with the filter text.</summary>
    StartsWith,
    /// <summary>Matches when the cell value ends with the filter text.</summary>
    EndsWith,
    /// <summary>Matches when the cell value equals the filter text.</summary>
    Equals,
    /// <summary>Matches using a predefined set of selectable options.</summary>
    Select,
    /// <summary>Matches using a custom filter predicate or template.</summary>
    Custom
}

/// <summary>
/// Specifies whether a table column is pinned to the left or right edge.
/// </summary>
[Since("1.0.0")]
public enum ColumnFixed
{
    /// <summary>The column scrolls normally with the table.</summary>
    None,
    /// <summary>The column is pinned to the left edge.</summary>
    Left,
    /// <summary>The column is pinned to the right edge.</summary>
    Right
}

/// <summary>
/// Represents a selectable filter option for a table column.
/// </summary>
/// <param name="Label">The display label shown in the filter UI.</param>
/// <param name="Value">The underlying filter value.</param>
public record ColumnFilterOption(string Label, string Value);

/// <summary>
/// Represents an immutable snapshot of a table's pagination, sort, and filter query state.
/// </summary>
/// <param name="PageIndex">The 1-based current page index.</param>
/// <param name="PageSize">The number of items per page.</param>
/// <param name="SortColumnTitle">The title of the currently sorted column, if any.</param>
/// <param name="SortColumnKey">The key of the currently sorted column, if any.</param>
/// <param name="SortDirection">The active sort direction.</param>
/// <param name="Filters">The active column filters keyed by column key.</param>
public record TableQueryState(
    int PageIndex,
    int PageSize,
    string? SortColumnTitle,
    string? SortColumnKey,
    SortDirection SortDirection,
    IReadOnlyDictionary<string, string> Filters);

/// <summary>
/// Provides context and callbacks to a custom column filter template.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
public class ColumnFilterContext<TItem>
{
    /// <summary>Gets the column associated with this filter context.</summary>
    public ColumnBase<TItem> Column { get; }

    /// <summary>Gets the current filter value for the column.</summary>
    public string? FilterValue { get; }

    /// <summary>Gets the callback to apply a new filter value.</summary>
    public Func<string?, Task> ApplyFilterAsync { get; }

    /// <summary>Gets the callback to clear the current filter value.</summary>
    public Func<Task> ClearFilterAsync { get; }

    /// <summary>
    /// Initializes a new instance of <see cref="ColumnFilterContext{TItem}"/>.
    /// </summary>
    /// <param name="column">The column being filtered.</param>
    /// <param name="filterValue">The current filter value.</param>
    /// <param name="applyFilterAsync">The delegate to apply a filter value.</param>
    /// <param name="clearFilterAsync">The delegate to clear the filter.</param>
    public ColumnFilterContext(
        ColumnBase<TItem> column,
        string? filterValue,
        Func<string?, Task> applyFilterAsync,
        Func<Task> clearFilterAsync)
    {
        Column = column;
        FilterValue = filterValue;
        ApplyFilterAsync = applyFilterAsync;
        ClearFilterAsync = clearFilterAsync;
    }
}

/// <summary>
/// Base component class for defining columns inside <see cref="Table{TItem}"/>.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
public abstract class ColumnBase<TItem> : ComponentBase, ITableColumnDescriptor<TItem>, IDisposable
{
    /// <summary>Gets or sets the parent <see cref="Table{TItem}"/> component.</summary>
    [CascadingParameter] protected Table<TItem>? Table { get; set; }

    /// <summary>Gets or sets the unique key identifying the column.</summary>
    [Parameter] public string? Key { get; set; }

    /// <summary>Gets or sets the column header title text.</summary>
    [Parameter] public string? Title { get; set; }

    /// <summary>Gets or sets a custom render fragment for the column title.</summary>
    [Parameter] public RenderFragment? TitleTemplate { get; set; }

    /// <summary>Gets or sets a custom render fragment for the entire column header.</summary>
    [Parameter] public RenderFragment? HeaderTemplate { get; set; }

    /// <summary>Gets or sets a custom render fragment for the column footer.</summary>
    [Parameter] public RenderFragment? FooterTemplate { get; set; }

    /// <summary>Gets or sets the CSS width of the column.</summary>
    [Parameter] public string? Width { get; set; }

    /// <summary>Gets or sets the CSS minimum width of the column.</summary>
    [Parameter] public string? MinWidth { get; set; }

    /// <summary>Gets or sets the CSS maximum width of the column.</summary>
    [Parameter] public string? MaxWidth { get; set; }

    /// <summary>Gets or sets the horizontal alignment of column content.</summary>
    [Parameter] public Align Align { get; set; } = Align.Left;

    /// <summary>Gets or sets whether the column is visible.</summary>
    [Parameter] public bool Visible { get; set; } = true;

    /// <summary>Gets or sets whether overflowing cell text is truncated with an ellipsis.</summary>
    [Parameter] public bool Ellipsis { get; set; }

    /// <summary>Gets or sets additional CSS classes applied to the column header cell.</summary>
    [Parameter] public string? HeaderClass { get; set; }

    /// <summary>Gets or sets additional CSS classes applied to column body cells.</summary>
    [Parameter] public string? CellClass { get; set; }

    /// <summary>Gets or sets the format string applied to <see cref="IFormattable"/> cell values.</summary>
    [Parameter] public string? Format { get; set; }

    /// <summary>Gets or sets whether the column is pinned to the left or right edge.</summary>
    [Parameter, Since("1.0.0")] public ColumnFixed Fixed { get; set; } = ColumnFixed.None;

    /// <summary>Gets or sets whether the column width can be resized by the user.</summary>
    [Parameter, Since("1.0.0")] public bool Resizable { get; set; }

    // Custom cell display
    /// <summary>Gets or sets a custom template for rendering each cell.</summary>
    [Parameter] public RenderFragment<TItem>? CellTemplate { get; set; }

    /// <summary>Gets or sets child content used as a cell template when <see cref="CellTemplate"/> is not specified.</summary>
    [Parameter] public RenderFragment<TItem>? ChildContent { get; set; }

    // Sorting configuration
    /// <summary>Gets or sets whether the column can be sorted.</summary>
    [Parameter] public bool Sortable { get; set; }

    /// <summary>Gets or sets the default sort direction when the table initializes.</summary>
    [Parameter] public SortDirection DefaultSortOrder { get; set; } = SortDirection.None;

    /// <summary>Gets or sets a custom selector for extracting the sort key.</summary>
    [Parameter] public Func<TItem, object?>? SortBy { get; set; }

    /// <summary>Gets or sets a custom comparison delegate for sorting rows.</summary>
    [Parameter] public Comparison<TItem>? CustomSorter { get; set; }

    // Filtering configuration
    /// <summary>Gets or sets whether the column supports filtering.</summary>
    [Parameter] public bool Filterable { get; set; }

    /// <summary>Gets or sets the matching mode used when filtering this column.</summary>
    [Parameter] public ColumnFilterMode FilterMode { get; set; } = ColumnFilterMode.Contains;

    /// <summary>Gets or sets the placeholder text for the column filter input.</summary>
    [Parameter] public string? FilterPlaceholder { get; set; }

    /// <summary>Gets or sets the current filter value for the column.</summary>
    [Parameter] public string? FilterValue { get; set; }

    /// <summary>Gets or sets the callback invoked when <see cref="FilterValue"/> changes.</summary>
    [Parameter] public EventCallback<string?> FilterValueChanged { get; set; }

    /// <summary>Gets or sets the selectable filter options when using <see cref="ColumnFilterMode.Select"/>.</summary>
    [Parameter] public IEnumerable<ColumnFilterOption>? FilterOptions { get; set; }

    /// <summary>Gets or sets a custom selector for extracting the value to filter against.</summary>
    [Parameter] public Func<TItem, object?>? FilterBy { get; set; }

    /// <summary>Gets or sets a custom predicate for evaluating whether an item matches the filter text.</summary>
    [Parameter] public Func<TItem, string, bool>? FilterPredicate { get; set; }

    /// <summary>Gets or sets a custom template for rendering the column filter UI.</summary>
    [Parameter] public RenderFragment<ColumnFilterContext<TItem>>? FilterTemplate { get; set; }

    /// <summary>Gets the resolved stable key for the column.</summary>
    public string EffectiveKey => !string.IsNullOrWhiteSpace(Key)
        ? Key!
        : (!string.IsNullOrWhiteSpace(Title) ? Title! : GetHashCode().ToString(CultureInfo.InvariantCulture));

    /// <summary>Renders the cell content for the specified row item.</summary>
    /// <param name="item">The row item to render.</param>
    /// <returns>A <see cref="RenderFragment"/> representing the cell content.</returns>
    public abstract RenderFragment RenderCell(TItem item);

    /// <summary>Extracts the raw value for the specified row item.</summary>
    /// <param name="item">The row item.</param>
    /// <returns>The extracted value, or <c>null</c>.</returns>
    public abstract object? GetValue(TItem item);

    /// <summary>Extracts the sort key value for the specified row item.</summary>
    /// <param name="item">The row item.</param>
    /// <returns>The sort key value, or <c>null</c>.</returns>
    public virtual object? GetSortValue(TItem item)
    {
        if (SortBy != null) return SortBy(item);
        return GetValue(item);
    }

    /// <summary>Extracts the filter value for the specified row item.</summary>
    /// <param name="item">The row item.</param>
    /// <returns>The filter value, or <c>null</c>.</returns>
    public virtual object? GetFilterValue(TItem item)
    {
        if (FilterBy != null) return FilterBy(item);
        if (SortBy != null) return SortBy(item);
        return GetValue(item);
    }

    /// <summary>Determines whether the specified row item matches the given filter text.</summary>
    /// <param name="item">The row item to evaluate.</param>
    /// <param name="filterText">The filter text to match.</param>
    /// <returns><c>true</c> if the item matches; otherwise, <c>false</c>.</returns>
    public virtual bool MatchesFilter(TItem item, string? filterText)
    {
        if (string.IsNullOrWhiteSpace(filterText)) return true;

        var trimmed = filterText.Trim();
        if (FilterPredicate != null)
        {
            return FilterPredicate(item, trimmed);
        }

        var rawValue = GetFilterValue(item);
        if (rawValue == null) return false;

        var formatted = FormatValue(rawValue);
        if (string.IsNullOrEmpty(formatted)) return false;

        return FilterMode switch
        {
            ColumnFilterMode.StartsWith => formatted.StartsWith(trimmed, StringComparison.OrdinalIgnoreCase),
            ColumnFilterMode.EndsWith => formatted.EndsWith(trimmed, StringComparison.OrdinalIgnoreCase),
            ColumnFilterMode.Equals or ColumnFilterMode.Select => string.Equals(formatted, trimmed, StringComparison.OrdinalIgnoreCase),
            _ => formatted.Contains(trimmed, StringComparison.OrdinalIgnoreCase)
        };
    }

    /// <summary>Formats a cell value using <see cref="Format"/> when applicable.</summary>
    /// <param name="val">The value to format.</param>
    /// <returns>The formatted string representation, or <c>null</c>.</returns>
    protected string? FormatValue(object? val)
    {
        if (val == null) return null;
        if (!string.IsNullOrEmpty(Format) && val is IFormattable formattable)
        {
            return formattable.ToString(Format, CultureInfo.CurrentCulture);
        }
        return val.ToString();
    }

    /// <summary>Registers this column with the parent <see cref="Table{TItem}"/>.</summary>
    protected override void OnInitialized()
    {
        Table?.AddColumn(this);
    }

    /// <summary>Unregisters this column from the parent <see cref="Table{TItem}"/>.</summary>
    public void Dispose()
    {
        Table?.RemoveColumn(this);
    }
}

/// <summary>
/// Strongly typed table column bound to a property expression on <typeparamref name="TItem"/>.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
/// <typeparam name="TProp">The property value type.</typeparam>
public class PropertyColumn<TItem, TProp> : ColumnBase<TItem>
{
    /// <summary>Gets or sets the property expression used to extract cell values.</summary>
    [Parameter, EditorRequired] public Expression<Func<TItem, TProp>> Property { get; set; } = default!;

    private Func<TItem, TProp>? _compiledProperty;
    private Expression<Func<TItem, TProp>>? _lastProperty;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        if (Property != null && !ReferenceEquals(Property, _lastProperty))
        {
            _compiledProperty = Property.Compile();
            _lastProperty = Property;

            if (string.IsNullOrEmpty(Title) && Property.Body is MemberExpression memberExpr)
            {
                Title = memberExpr.Member.Name;
            }
        }
        base.OnParametersSet();
    }

    /// <inheritdoc />
    public override object? GetValue(TItem item) => _compiledProperty != null && item != null ? _compiledProperty(item) : null;

    /// <inheritdoc />
    public override RenderFragment RenderCell(TItem item) => builder =>
    {
        var template = CellTemplate ?? ChildContent;
        if (template != null)
        {
            builder.AddContent(0, template(item));
            return;
        }

        var val = GetValue(item);
        builder.AddContent(0, FormatValue(val));
    };
}

/// <summary>
/// Flexible table column supporting delegate property accessors, reflection field names, or custom templates.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
public class TemplateColumn<TItem> : ColumnBase<TItem>
{
    /// <summary>Gets or sets a delegate used to extract the cell value for a row item.</summary>
    [Parameter] public Func<TItem, object?>? Property { get; set; }

    /// <summary>Gets or sets the case-insensitive property name used to extract the cell value via reflection.</summary>
    [Parameter, Since("1.0.0")] public string? Field { get; set; }

    /// <inheritdoc />
    public override object? GetValue(TItem item)
    {
        if (Property != null && item != null) return Property(item);
        if (!string.IsNullOrWhiteSpace(Field) && item != null)
        {
            var prop = item.GetType().GetProperty(Field, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.IgnoreCase);
            if (prop != null) return prop.GetValue(item);
        }
        if (SortBy != null && item != null) return SortBy(item);
        if (FilterBy != null && item != null) return FilterBy(item);
        return null;
    }

    /// <inheritdoc />
    public override RenderFragment RenderCell(TItem item) => builder =>
    {
        var template = CellTemplate ?? ChildContent;
        if (template != null)
        {
            builder.AddContent(0, template(item));
            return;
        }

        var val = GetValue(item);
        if (val != null)
        {
            builder.AddContent(0, FormatValue(val));
        }
    };
}

/// <summary>
/// Unified manual column component allowing users to define how a column is displayed
/// (via <see cref="TemplateColumn{TItem}.Property"/>, <see cref="ColumnBase{TItem}.Format"/>, or custom <see cref="ColumnBase{TItem}.ChildContent"/> / <see cref="ColumnBase{TItem}.CellTemplate"/>)
/// and whether the table is sortable or filterable by this column.
/// </summary>
public class TableColumn<TItem> : TemplateColumn<TItem>
{
}

/// <summary>
/// Shorthand alias for <see cref="TableColumn{TItem}"/>.
/// </summary>
public class Column<TItem> : TableColumn<TItem>
{
}
