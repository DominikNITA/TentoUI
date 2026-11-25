namespace TentoUI;

/// <summary>
/// Describes a table column's sorting, filtering, and value extraction contract
/// without any dependency on Blazor rendering primitives.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
public interface ITableColumnDescriptor<TItem>
{
    /// <summary>Gets the stable key used to identify the column for filtering and query state.</summary>
    string EffectiveKey { get; }

    /// <summary>Gets the column display title.</summary>
    string? Title { get; }

    /// <summary>Gets whether the column is currently visible.</summary>
    bool Visible { get; }

    /// <summary>Gets whether the column supports sorting.</summary>
    bool Sortable { get; }

    /// <summary>Gets the default sort order applied when the column is first registered.</summary>
    SortDirection DefaultSortOrder { get; }

    /// <summary>Gets whether the column supports filtering.</summary>
    bool Filterable { get; }

    /// <summary>Gets the externally bound filter value for this column, if any.</summary>
    string? FilterValue { get; }

    /// <summary>Gets an optional custom comparison delegate for sorting.</summary>
    Comparison<TItem>? CustomSorter { get; }

    /// <summary>Extracts the sort key value for a row item.</summary>
    object? GetSortValue(TItem item);

    /// <summary>Extracts the filter value for a row item.</summary>
    object? GetFilterValue(TItem item);

    /// <summary>Determines whether the row item matches the given filter text.</summary>
    bool MatchesFilter(TItem item, string? filterText);
}

/// <summary>
/// Pure, Blazor-independent state engine for <see cref="Table{TItem}"/> handling column registration,
/// filtering, sorting, pagination, row selection, and row expansion.
/// </summary>
/// <typeparam name="TItem">The row item type.</typeparam>
public sealed class TableState<TItem>
{
    private readonly List<ITableColumnDescriptor<TItem>> _columns = new();
    private readonly Dictionary<string, string?> _columnFilters = new(StringComparer.OrdinalIgnoreCase);
    private readonly HashSet<TItem> _expandedRows = new();
    private HashSet<TItem> _selectedRows = new();
    private bool _defaultSortApplied;

    /// <summary>Gets all registered columns in registration order.</summary>
    public IReadOnlyList<ITableColumnDescriptor<TItem>> Columns => _columns;

    /// <summary>Gets all currently visible columns.</summary>
    public IReadOnlyList<ITableColumnDescriptor<TItem>> VisibleColumns => _columns.Where(c => c.Visible).ToList();

    /// <summary>Gets or sets the table data source.</summary>
    public IEnumerable<TItem>? DataSource { get; set; }

    /// <summary>Gets or sets the global search text applied across visible columns.</summary>
    public string? SearchText { get; set; }

    /// <summary>Gets or sets the configured page size (defaults to 10).</summary>
    public int PageSize { get; set; } = 10;

    /// <summary>Gets or sets the current 1-based page index.</summary>
    public int PageIndex { get; set; } = 1;

    /// <summary>Gets or sets the optional server-side total item count.</summary>
    public int? TotalCount { get; set; }

    /// <summary>Gets or sets the active row selection mode.</summary>
    public RowSelectionMode RowSelection { get; set; } = RowSelectionMode.None;

    /// <summary>Gets or sets the set of currently selected rows.</summary>
    public HashSet<TItem> SelectedRows
    {
        get => _selectedRows;
        set => _selectedRows = value ?? new();
    }

    /// <summary>Gets the currently active sort column, if any.</summary>
    public ITableColumnDescriptor<TItem>? SortColumn { get; private set; }

    /// <summary>Gets the current sort direction.</summary>
    public SortDirection SortDirection { get; private set; } = SortDirection.None;

    /// <summary>Gets the set of currently expanded row items.</summary>
    public IReadOnlyCollection<TItem> ExpandedRows => _expandedRows;

    /// <summary>Gets the clamped page size (at least 1).</summary>
    public int EffectivePageSize => Math.Max(1, PageSize);

    /// <summary>Gets the total number of items across all pages.</summary>
    public int TotalItems => TotalCount ?? FilteredItems.Count();

    /// <summary>Gets the total number of pages (at least 1).</summary>
    public int TotalPages => Math.Max(1, (int)Math.Ceiling((double)TotalItems / EffectivePageSize));

    /// <summary>Gets the 1-based index of the first item on the current page, or 0 when empty.</summary>
    public int PaginationStartItem => TotalItems == 0 ? 0 : (Math.Max(1, PageIndex) - 1) * EffectivePageSize + 1;

    /// <summary>Gets the 1-based index of the last item on the current page, or 0 when empty.</summary>
    public int PaginationEndItem => TotalItems == 0 ? 0 : Math.Min(Math.Max(1, PageIndex) * EffectivePageSize, TotalItems);

    /// <summary>Gets the items remaining after applying column filters and global search.</summary>
    public IEnumerable<TItem> FilteredItems
    {
        get
        {
            if (DataSource == null) return Enumerable.Empty<TItem>();
            IEnumerable<TItem> query = DataSource;

            foreach (var col in VisibleColumns)
            {
                if (!col.Filterable) continue;
                var filterVal = GetColumnFilterValue(col);
                if (!string.IsNullOrWhiteSpace(filterVal))
                {
                    var capturedCol = col;
                    var capturedVal = filterVal;
                    query = query.Where(item => capturedCol.MatchesFilter(item, capturedVal));
                }
            }

            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                var globalTerm = SearchText.Trim();
                var cols = VisibleColumns;
                if (cols.Count > 0)
                {
                    query = query.Where(item => cols.Any(c =>
                    {
                        var v = c.GetFilterValue(item)?.ToString();
                        return !string.IsNullOrEmpty(v) && v.Contains(globalTerm, StringComparison.OrdinalIgnoreCase);
                    }));
                }
            }

            return query;
        }
    }

    /// <summary>Gets the filtered items ordered by the active sort column and direction.</summary>
    public IEnumerable<TItem> SortedItems
    {
        get
        {
            var source = FilteredItems;
            if (SortColumn == null || SortDirection == SortDirection.None)
                return source;

            if (SortColumn.CustomSorter != null)
            {
                var list = source.ToList();
                list.Sort(SortColumn.CustomSorter);
                if (SortDirection == SortDirection.Desc)
                {
                    list.Reverse();
                }
                return list;
            }

            if (SortDirection == SortDirection.Asc)
            {
                return source.OrderBy(x => SortColumn.GetSortValue(x));
            }
            return source.OrderByDescending(x => SortColumn.GetSortValue(x));
        }
    }

    /// <summary>Gets the slice of items for the current page.</summary>
    public IEnumerable<TItem> CurrentPageItems
    {
        get
        {
            if (DataSource == null) return Enumerable.Empty<TItem>();
            if (TotalCount.HasValue && SortedItems.Count() <= EffectivePageSize)
            {
                return SortedItems;
            }
            return SortedItems.Skip((Math.Max(1, PageIndex) - 1) * EffectivePageSize).Take(EffectivePageSize);
        }
    }

    /// <summary>Gets whether every item on the current page is selected.</summary>
    public bool IsAllSelected => CurrentPageItems.Any() && CurrentPageItems.All(i => SelectedRows.Contains(i));

    /// <summary>Gets whether global search or any visible filterable column has an active filter.</summary>
    public bool HasAnyActiveFilter =>
        !string.IsNullOrWhiteSpace(SearchText) ||
        VisibleColumns.Any(c => c.Filterable && !string.IsNullOrWhiteSpace(GetColumnFilterValue(c)));

    /// <summary>Registers a column if not already present and applies initial filter/sort defaults.</summary>
    public bool AddColumn(ITableColumnDescriptor<TItem> column)
    {
        if (_columns.Contains(column)) return false;

        _columns.Add(column);
        if (!string.IsNullOrEmpty(column.FilterValue))
        {
            _columnFilters[column.EffectiveKey] = column.FilterValue;
        }
        if (!_defaultSortApplied && column.Sortable && column.DefaultSortOrder != SortDirection.None)
        {
            SortColumn = column;
            SortDirection = column.DefaultSortOrder;
            _defaultSortApplied = true;
        }
        return true;
    }

    /// <summary>Syncs updated column filter metadata into the internal filter map.</summary>
    public void NotifyColumnUpdated(ITableColumnDescriptor<TItem> column)
    {
        if (column.FilterValue != null)
        {
            _columnFilters[column.EffectiveKey] = column.FilterValue;
        }
    }

    /// <summary>Removes a column from the registered column list.</summary>
    public bool RemoveColumn(ITableColumnDescriptor<TItem> column) => _columns.Remove(column);

    /// <summary>Gets the active filter value for the specified column.</summary>
    public string? GetColumnFilterValue(ITableColumnDescriptor<TItem> column)
    {
        if (column.FilterValue != null) return column.FilterValue;
        return _columnFilters.TryGetValue(column.EffectiveKey, out var val) ? val : null;
    }

    /// <summary>Sets a column filter value and resets <see cref="PageIndex"/> to 1.</summary>
    public void SetColumnFilter(ITableColumnDescriptor<TItem> column, string? filterValue)
    {
        _columnFilters[column.EffectiveKey] = filterValue;
        PageIndex = 1;
    }

    /// <summary>Clears all column filters and resets <see cref="PageIndex"/> to 1.</summary>
    public void ClearAllFilters()
    {
        _columnFilters.Clear();
        PageIndex = 1;
    }

    /// <summary>Cycles sort state for the given sortable column (<c>None -&gt; Asc -&gt; Desc -&gt; None</c>).</summary>
    public void ToggleSort(ITableColumnDescriptor<TItem> column)
    {
        if (!column.Sortable) return;

        if (SortColumn == column)
        {
            SortDirection = SortDirection switch
            {
                SortDirection.None => SortDirection.Asc,
                SortDirection.Asc => SortDirection.Desc,
                _ => SortDirection.None
            };
            if (SortDirection == SortDirection.None)
            {
                SortColumn = null;
            }
        }
        else
        {
            SortColumn = column;
            SortDirection = SortDirection.Asc;
        }
    }

    /// <summary>Changes <see cref="PageIndex"/>, clamping it within <c>1..TotalPages</c>.</summary>
    public void ChangePage(int newPage)
    {
        PageIndex = Math.Clamp(newPage, 1, TotalPages);
    }

    /// <summary>Updates <see cref="PageSize"/> if positive and resets <see cref="PageIndex"/> to 1.</summary>
    public bool SetPageSize(int newSize)
    {
        if (newSize <= 0) return false;
        PageSize = newSize;
        PageIndex = 1;
        return true;
    }

    /// <summary>Selects or deselects all items on the current page.</summary>
    public void ToggleSelectAllOnCurrentPage(bool selectAll)
    {
        if (selectAll)
        {
            foreach (var item in CurrentPageItems)
            {
                SelectedRows.Add(item);
            }
        }
        else
        {
            foreach (var item in CurrentPageItems)
            {
                SelectedRows.Remove(item);
            }
        }
    }

    /// <summary>Toggles selection for a single row item respecting <see cref="RowSelection"/>.</summary>
    public void ToggleSelectRow(TItem item)
    {
        if (RowSelection == RowSelectionMode.Single)
        {
            SelectedRows.Clear();
            SelectedRows.Add(item);
        }
        else
        {
            if (SelectedRows.Contains(item))
                SelectedRows.Remove(item);
            else
                SelectedRows.Add(item);
        }
    }

    /// <summary>Toggles expansion state for a row item and returns the new expanded state.</summary>
    public bool ToggleExpandRow(TItem item)
    {
        if (!_expandedRows.Remove(item))
        {
            _expandedRows.Add(item);
            return true;
        }
        return false;
    }

    /// <summary>Returns whether the specified row item is currently expanded.</summary>
    public bool IsExpanded(TItem item) => _expandedRows.Contains(item);

    /// <summary>Creates a <see cref="TableQueryState"/> snapshot of the current pagination, sort, and filter state.</summary>
    public TableQueryState BuildQueryState()
    {
        var activeFilters = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var col in VisibleColumns.Where(c => c.Filterable))
        {
            var val = GetColumnFilterValue(col);
            if (!string.IsNullOrWhiteSpace(val))
            {
                activeFilters[col.EffectiveKey] = val;
            }
        }

        return new TableQueryState(
            PageIndex,
            EffectivePageSize,
            SortColumn?.Title,
            SortColumn?.EffectiveKey,
            SortDirection,
            activeFilters);
    }
}
