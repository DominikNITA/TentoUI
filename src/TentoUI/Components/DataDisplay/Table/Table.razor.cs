using Microsoft.AspNetCore.Components;

namespace TentoUI;

/// <summary>
/// Data table component supporting sorting, filtering, pagination, row selection, expansion, and virtualization.
/// </summary>
/// <typeparam name="TItem">The type of data item displayed in each row.</typeparam>
public partial class Table<TItem> : TentoComponentBase
{
    /// <summary>Gets or sets the collection of data items to display.</summary>
    [Parameter] public IEnumerable<TItem>? DataSource { get; set; }
    /// <summary>Gets or sets the column definitions template.</summary>
    [Parameter] public RenderFragment? Columns { get; set; }
    /// <summary>Gets or sets child content, typically column components.</summary>
    [Parameter] public RenderFragment? ChildContent { get; set; }
    /// <summary>Gets or sets an optional toolbar rendered above the table.</summary>
    [Parameter] public RenderFragment? HeaderToolbar { get; set; }
    /// <summary>Gets or sets the template rendered when a row is expanded.</summary>
    [Parameter] public RenderFragment<TItem>? ExpandedRowTemplate { get; set; }
    /// <summary>Gets or sets a custom template displayed when <see cref="DataSource"/> is empty.</summary>
    [Parameter] public RenderFragment? EmptyTemplate { get; set; }
    /// <summary>Gets or sets the fallback text displayed when <see cref="DataSource"/> is empty and <see cref="EmptyTemplate"/> is null.</summary>
    [Parameter] public string EmptyText { get; set; } = "No data available";

    /// <summary>Gets or sets whether a loading overlay is displayed.</summary>
    [Parameter] public bool Loading { get; set; }
    /// <summary>Gets or sets whether outer and cell borders are rendered.</summary>
    [Parameter] public bool Bordered { get; set; }
    /// <summary>Gets or sets whether alternating row background striping is enabled.</summary>
    [Parameter] public bool Striped { get; set; }
    /// <summary>Gets or sets whether compact cell padding is applied.</summary>
    [Parameter] public bool Compact { get; set; }
    /// <summary>Gets or sets whether the inline column filter row is shown when filterable columns exist.</summary>
    [Parameter] public bool ShowFilterRow { get; set; } = true;
    /// <summary>Gets or sets a global search query applied across searchable columns.</summary>
    [Parameter] public string? SearchText { get; set; }
    /// <summary>Gets or sets whether row virtualization is enabled for large datasets.</summary>
    [Parameter, Since("1.0.0")] public bool Virtualize { get; set; }
    /// <summary>Gets or sets the estimated row height in pixels when <see cref="Virtualize"/> is enabled.</summary>
    [Parameter, Since("1.0.0")] public float ItemSize { get; set; } = 44f;
    /// <summary>Gets or sets the CSS max-height of the scrollable table viewport.</summary>
    [Parameter, Since("1.0.0")] public string? ScrollHeight { get; set; }

    // Pagination parameters
    /// <summary>Gets or sets the number of items displayed per page.</summary>
    [Parameter] public int PageSize { get; set; } = 10;
    /// <summary>Gets or sets the callback invoked when <see cref="PageSize"/> changes.</summary>
    [Parameter] public EventCallback<int> PageSizeChanged { get; set; }
    /// <summary>Gets or sets the selectable page size options.</summary>
    [Parameter] public int[] PageSizeOptions { get; set; } = new[] { 10, 20, 50, 100 };
    /// <summary>Gets or sets whether the page size selector is displayed.</summary>
    [Parameter] public bool ShowSizeChanger { get; set; }
    /// <summary>Gets or sets whether the quick page-number jumper input is displayed.</summary>
    [Parameter] public bool ShowQuickJumper { get; set; }
    /// <summary>Gets or sets the 1-based current page index.</summary>
    [Parameter] public int PageIndex { get; set; } = 1;
    /// <summary>Gets or sets the callback invoked when <see cref="PageIndex"/> changes.</summary>
    [Parameter] public EventCallback<int> PageIndexChanged { get; set; }
    /// <summary>Gets or sets whether pagination controls are forced visible even for a single page.</summary>
    [Parameter] public bool ShowPagination { get; set; }
    /// <summary>Gets or sets the placement of pagination controls relative to the table.</summary>
    [Parameter] public PaginationPosition PaginationPosition { get; set; } = PaginationPosition.BottomRight;
    /// <summary>Gets or sets the total item count for server-side pagination.</summary>
    [Parameter] public int? TotalCount { get; set; }
    /// <summary>Gets or sets the callback invoked when pagination, sorting, or filtering state changes.</summary>
    [Parameter] public EventCallback<TableQueryState> OnQueryChange { get; set; }

    // Selection & Row events
    /// <summary>Gets or sets the row selection mode.</summary>
    [Parameter] public RowSelectionMode RowSelection { get; set; } = RowSelectionMode.None;
    /// <summary>Gets or sets the set of currently selected row items.</summary>
    [Parameter] public HashSet<TItem> SelectedRows { get; set; } = new();
    /// <summary>Gets or sets the callback invoked when <see cref="SelectedRows"/> changes.</summary>
    [Parameter] public EventCallback<HashSet<TItem>> SelectedRowsChanged { get; set; }
    /// <summary>Gets or sets the callback invoked when a table row is clicked.</summary>
    [Parameter] public EventCallback<TItem> OnRowClick { get; set; }

    private readonly TableState<TItem> _state = new();
    private ColumnBase<TItem>? _openFilterColumn;
    private int _lastPageIndex = 1;
    private int _lastPageSize = 10;
    private bool _hasInitializedParams;

    /// <summary>Gets the list of columns registered with this table.</summary>
    public IReadOnlyList<ColumnBase<TItem>> RegisteredColumns => _state.Columns.OfType<ColumnBase<TItem>>().ToList();
    private IReadOnlyList<ColumnBase<TItem>> VisibleColumns => _state.VisibleColumns.OfType<ColumnBase<TItem>>().ToList();
    private int TotalRenderedColumns => Math.Max(1, VisibleColumns.Count + (RowSelection != RowSelectionMode.None ? 1 : 0) + (ExpandedRowTemplate != null ? 1 : 0));

    private int EffectivePageSize => _state.EffectivePageSize;
    private int TotalItems => _state.TotalItems;
    private int TotalPages => _state.TotalPages;
    private int PaginationStartItem => _state.PaginationStartItem;
    private int PaginationEndItem => _state.PaginationEndItem;

    private bool HasPaginationVisible => TotalItems > PageSize || ShowPagination || ShowSizeChanger || ShowQuickJumper;
    private bool ShouldShowTopPagination => HasPaginationVisible &&
        (PaginationPosition is PaginationPosition.TopRight or PaginationPosition.TopLeft or PaginationPosition.TopCenter or PaginationPosition.Both);
    private bool ShouldShowBottomPagination => HasPaginationVisible &&
        (PaginationPosition is PaginationPosition.BottomRight or PaginationPosition.BottomLeft or PaginationPosition.BottomCenter or PaginationPosition.Both);

    private IEnumerable<TItem> SortedItems => _state.SortedItems;
    private IEnumerable<TItem> CurrentPageItems => _state.CurrentPageItems;
    private bool IsAllSelected => _state.IsAllSelected;
    /// <summary>Gets whether any column filter or search query is currently active.</summary>
    public bool HasAnyActiveFilter => _state.HasAnyActiveFilter;

    /// <inheritdoc />
    protected override void OnParametersSet()
    {
        SelectedRows ??= new();

        _state.DataSource = DataSource;
        _state.SearchText = SearchText;
        _state.TotalCount = TotalCount;
        _state.RowSelection = RowSelection;
        _state.SelectedRows = SelectedRows;

        if (!_hasInitializedParams)
        {
            _state.PageSize = PageSize;
            _state.PageIndex = PageIndex;
            _lastPageSize = PageSize;
            _lastPageIndex = PageIndex;
            _hasInitializedParams = true;
        }
        else
        {
            if (PageSize != _lastPageSize)
            {
                _state.PageSize = PageSize;
                _lastPageSize = PageSize;
            }

            if (PageIndex != _lastPageIndex)
            {
                _state.PageIndex = PageIndex;
                _lastPageIndex = PageIndex;
            }
        }
    }

    internal void AddColumn(ColumnBase<TItem> column)
    {
        if (_state.AddColumn(column))
        {
            StateHasChanged();
        }
    }

    internal void NotifyColumnUpdated(ColumnBase<TItem> column)
    {
        _state.NotifyColumnUpdated(column);
        StateHasChanged();
    }

    internal void RemoveColumn(ColumnBase<TItem> column)
    {
        if (_state.RemoveColumn(column))
        {
            StateHasChanged();
        }
    }

    /// <summary>
    /// Gets the active filter value for the specified column.
    /// </summary>
    /// <param name="col">The column to inspect.</param>
    /// <returns>The active filter string, or <c>null</c> if none is set.</returns>
    public string? GetColumnFilterValue(ColumnBase<TItem> col) => _state.GetColumnFilterValue(col);

    /// <summary>
    /// Sets the filter value for the specified column, resets to page 1, and notifies query listeners.
    /// </summary>
    /// <param name="col">The column to filter.</param>
    /// <param name="filterValue">The filter value to apply.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task SetColumnFilterAsync(ColumnBase<TItem> col, string? filterValue)
    {
        _state.SetColumnFilter(col, filterValue);
        if (col.FilterValueChanged.HasDelegate)
        {
            await col.FilterValueChanged.InvokeAsync(filterValue);
        }

        PageIndex = _state.PageIndex;
        _lastPageIndex = _state.PageIndex;
        if (PageIndexChanged.HasDelegate)
        {
            await PageIndexChanged.InvokeAsync(PageIndex);
        }

        await NotifyQueryChangedAsync();
        StateHasChanged();
    }

    /// <summary>
    /// Clears the active filter for the specified column.
    /// </summary>
    /// <param name="col">The column whose filter should be cleared.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ClearColumnFilterAsync(ColumnBase<TItem> col)
    {
        await SetColumnFilterAsync(col, string.Empty);
    }

    /// <summary>
    /// Clears all active column filters, resets to page 1, and notifies query listeners.
    /// </summary>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task ClearAllFiltersAsync()
    {
        _state.ClearAllFilters();
        foreach (var col in RegisteredColumns)
        {
            if (col.FilterValueChanged.HasDelegate)
            {
                await col.FilterValueChanged.InvokeAsync(string.Empty);
            }
        }

        PageIndex = _state.PageIndex;
        _lastPageIndex = _state.PageIndex;
        if (PageIndexChanged.HasDelegate)
        {
            await PageIndexChanged.InvokeAsync(PageIndex);
        }

        await NotifyQueryChangedAsync();
        StateHasChanged();
    }

    private void ToggleFilterPopover(ColumnBase<TItem> col)
    {
        _openFilterColumn = _openFilterColumn == col ? null : col;
    }

    private async Task ToggleSelectAll(ChangeEventArgs e)
    {
        bool selectAll = (bool)(e.Value ?? false);
        _state.ToggleSelectAllOnCurrentPage(selectAll);

        if (SelectedRowsChanged.HasDelegate)
        {
            await SelectedRowsChanged.InvokeAsync(_state.SelectedRows);
        }
    }

    private async Task ToggleSelectRow(TItem item)
    {
        _state.ToggleSelectRow(item);

        if (SelectedRowsChanged.HasDelegate)
        {
            await SelectedRowsChanged.InvokeAsync(_state.SelectedRows);
        }
    }

    private void ToggleExpandRow(TItem item) => _state.ToggleExpandRow(item);

    private bool IsRowExpanded(TItem item) => _state.IsExpanded(item);

    private async Task HandleRowClickAsync(TItem item)
    {
        if (OnRowClick.HasDelegate)
        {
            await OnRowClick.InvokeAsync(item);
        }
    }

    private async Task HandleSortAsync(ColumnBase<TItem> col)
    {
        if (!col.Sortable) return;

        _state.ToggleSort(col);
        await NotifyQueryChangedAsync();
    }

    private async Task ChangePage(int newPage)
    {
        _state.ChangePage(newPage);
        PageIndex = _state.PageIndex;
        _lastPageIndex = _state.PageIndex;

        if (PageIndexChanged.HasDelegate)
        {
            await PageIndexChanged.InvokeAsync(PageIndex);
        }
        await NotifyQueryChangedAsync();
    }

    private async Task HandlePageSizeChange(ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out var newSize) && _state.SetPageSize(newSize))
        {
            PageSize = _state.PageSize;
            _lastPageSize = _state.PageSize;
            PageIndex = _state.PageIndex;
            _lastPageIndex = _state.PageIndex;

            if (PageSizeChanged.HasDelegate)
            {
                await PageSizeChanged.InvokeAsync(PageSize);
            }
            if (PageIndexChanged.HasDelegate)
            {
                await PageIndexChanged.InvokeAsync(PageIndex);
            }
            await NotifyQueryChangedAsync();
        }
    }

    private async Task HandleQuickJump(ChangeEventArgs e)
    {
        if (int.TryParse(e.Value?.ToString(), out var targetPage))
        {
            await ChangePage(targetPage);
        }
    }

    private async Task NotifyQueryChangedAsync()
    {
        if (OnQueryChange.HasDelegate)
        {
            await OnQueryChange.InvokeAsync(_state.BuildQueryState());
        }
    }

    private string ComputedContainerClass => new CssBuilder("tento-table-container relative overflow-x-auto w-full border border-[var(--tento-table-border,var(--tento-border-base,#e2e8f0))] rounded-[var(--tento-table-radius,var(--tento-radius-lg,0.5rem))] bg-[var(--tento-table-bg,var(--tento-bg-surface,#ffffff))] shadow-sm")
        .AddClass(Class)
        .Build();

    private string? ComputeScrollViewportStyle()
    {
        if (!string.IsNullOrWhiteSpace(ScrollHeight))
            return $"max-height: {ScrollHeight};";
        if (Virtualize)
            return "max-height: 420px;";
        return null;
    }

    private string? ComputeColumnStyle(ColumnBase<TItem> col)
    {
        var sb = new StyleBuilder()
            .AddStyle("width", col.Width, !string.IsNullOrWhiteSpace(col.Width))
            .AddStyle("min-width", col.MinWidth, !string.IsNullOrWhiteSpace(col.MinWidth))
            .AddStyle("max-width", col.MaxWidth, !string.IsNullOrWhiteSpace(col.MaxWidth))
            .Build();
        return string.IsNullOrWhiteSpace(sb) ? null : sb;
    }

    private string ComputeHeaderClass(ColumnBase<TItem> col)
    {
        var align = col.Align switch
        {
            Align.Center => "text-center",
            Align.Right => "text-right",
            _ => "text-left"
        };
        var cursor = col.Sortable ? "cursor-pointer select-none" : "";
        var padding = Compact ? "px-3 py-2" : "px-[var(--tento-table-cell-padding-x,1.5rem)] py-[var(--tento-table-cell-padding-y,0.75rem)]";
        var border = Bordered ? "border-x border-[var(--tento-table-border,var(--tento-border-base,#e2e8f0))] first:border-l-0 last:border-r-0" : "";
        var fixedCls = col.Fixed switch
        {
            ColumnFixed.Left => "sticky left-0 z-10 bg-slate-50 dark:bg-slate-800",
            ColumnFixed.Right => "sticky right-0 z-10 bg-slate-50 dark:bg-slate-800",
            _ => ""
        };

        return new CssBuilder($"relative {padding} {align} {cursor}")
            .AddClass(border, Bordered)
            .AddClass(fixedCls, col.Fixed != ColumnFixed.None)
            .AddClass(col.HeaderClass)
            .Build();
    }

    private string ComputeCellClass(ColumnBase<TItem> col)
    {
        var align = col.Align switch
        {
            Align.Center => "text-center",
            Align.Right => "text-right",
            _ => "text-left"
        };
        var padding = Compact ? "px-3 py-2" : "px-[var(--tento-table-cell-padding-x,1.5rem)] py-[var(--tento-table-cell-padding-y,1rem)]";
        var fixedCls = col.Fixed switch
        {
            ColumnFixed.Left => "sticky left-0 z-10 bg-[var(--tento-table-bg,var(--tento-bg-surface,#ffffff))]",
            ColumnFixed.Right => "sticky right-0 z-10 bg-[var(--tento-table-bg,var(--tento-bg-surface,#ffffff))]",
            _ => ""
        };

        return new CssBuilder($"{padding} {align}")
            .AddClass("border-x border-[var(--tento-table-border,var(--tento-border-base,#e2e8f0))] first:border-l-0 last:border-r-0", Bordered)
            .AddClass("truncate max-w-xs", col.Ellipsis)
            .AddClass(fixedCls, col.Fixed != ColumnFixed.None)
            .AddClass(col.CellClass)
            .Build();
    }

    private string ComputeRowClass(bool isSelected, int rowNum)
    {
        return new CssBuilder()
            .AddClass("bg-primary-50/50 dark:bg-primary-950/20", isSelected)
            .AddClass("bg-slate-50/50 dark:bg-slate-800/30", !isSelected && Striped && rowNum % 2 == 0)
            .AddClass("hover:bg-[var(--tento-table-row-hover-bg,var(--tento-bg-subtle,#f8fafc))] transition-colors", !isSelected)
            .AddClass("cursor-pointer", OnRowClick.HasDelegate)
            .Build();
    }

    private string ComputePageBtnClass(bool isCurrent)
    {
        return new CssBuilder("px-2.5 py-1 text-xs border rounded transition-colors")
            .AddClass("border-primary-500 bg-primary-50 text-primary-600 font-bold dark:bg-primary-950/40 dark:text-primary-400", isCurrent)
            .AddClass("border-slate-300 dark:border-slate-700 text-slate-700 dark:text-slate-300 hover:bg-slate-50", !isCurrent)
            .Build();
    }
}
