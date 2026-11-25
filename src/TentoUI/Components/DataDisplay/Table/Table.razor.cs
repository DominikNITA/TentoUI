using Microsoft.AspNetCore.Components;

namespace TentoUI;

public partial class Table<TItem> : TentoComponentBase
{
    [Parameter] public IEnumerable<TItem>? DataSource { get; set; }
    [Parameter] public RenderFragment? Columns { get; set; }
    [Parameter] public RenderFragment? ChildContent { get; set; }
    [Parameter] public RenderFragment? HeaderToolbar { get; set; }
    [Parameter] public RenderFragment<TItem>? ExpandedRowTemplate { get; set; }
    [Parameter] public RenderFragment? EmptyTemplate { get; set; }
    [Parameter] public string EmptyText { get; set; } = "No data available";

    [Parameter] public bool Loading { get; set; }
    [Parameter] public bool Bordered { get; set; }
    [Parameter] public bool Striped { get; set; }
    [Parameter] public bool Compact { get; set; }
    [Parameter] public bool ShowFilterRow { get; set; } = true;
    [Parameter] public string? SearchText { get; set; }
    [Parameter, Since("1.0.0")] public bool Virtualize { get; set; }
    [Parameter, Since("1.0.0")] public float ItemSize { get; set; } = 44f;
    [Parameter, Since("1.0.0")] public string? ScrollHeight { get; set; }

    // Pagination parameters
    [Parameter] public int PageSize { get; set; } = 10;
    [Parameter] public EventCallback<int> PageSizeChanged { get; set; }
    [Parameter] public int[] PageSizeOptions { get; set; } = new[] { 10, 20, 50, 100 };
    [Parameter] public bool ShowSizeChanger { get; set; }
    [Parameter] public bool ShowQuickJumper { get; set; }
    [Parameter] public int PageIndex { get; set; } = 1;
    [Parameter] public EventCallback<int> PageIndexChanged { get; set; }
    [Parameter] public bool ShowPagination { get; set; }
    [Parameter] public PaginationPosition PaginationPosition { get; set; } = PaginationPosition.BottomRight;
    [Parameter] public int? TotalCount { get; set; }
    [Parameter] public EventCallback<TableQueryState> OnQueryChange { get; set; }

    // Selection & Row events
    [Parameter] public RowSelectionMode RowSelection { get; set; } = RowSelectionMode.None;
    [Parameter] public HashSet<TItem> SelectedRows { get; set; } = new();
    [Parameter] public EventCallback<HashSet<TItem>> SelectedRowsChanged { get; set; }
    [Parameter] public EventCallback<TItem> OnRowClick { get; set; }

    private readonly TableState<TItem> _state = new();
    private ColumnBase<TItem>? _openFilterColumn;
    private int _lastPageIndex = 1;
    private int _lastPageSize = 10;
    private bool _hasInitializedParams;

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
    public bool HasAnyActiveFilter => _state.HasAnyActiveFilter;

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

    public string? GetColumnFilterValue(ColumnBase<TItem> col) => _state.GetColumnFilterValue(col);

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

    public async Task ClearColumnFilterAsync(ColumnBase<TItem> col)
    {
        await SetColumnFilterAsync(col, string.Empty);
    }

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

    private string ComputedContainerClass => new CssBuilder("tento-table-container relative overflow-x-auto w-full border border-slate-200 dark:border-slate-700 rounded-lg bg-white dark:bg-slate-900 shadow-sm")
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
        var padding = Compact ? "px-3 py-2" : "px-6 py-3";
        var border = Bordered ? "border-x border-slate-200 dark:border-slate-700 first:border-l-0 last:border-r-0" : "";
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
        var padding = Compact ? "px-3 py-2" : "px-6 py-4";
        var fixedCls = col.Fixed switch
        {
            ColumnFixed.Left => "sticky left-0 z-10 bg-white dark:bg-slate-900",
            ColumnFixed.Right => "sticky right-0 z-10 bg-white dark:bg-slate-900",
            _ => ""
        };

        return new CssBuilder($"{padding} {align}")
            .AddClass("border-x border-slate-200 dark:border-slate-700 first:border-l-0 last:border-r-0", Bordered)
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
            .AddClass("hover:bg-slate-50 dark:hover:bg-slate-800/50 transition-colors", !isSelected)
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
