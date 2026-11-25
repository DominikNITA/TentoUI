using System.Globalization;
using TentoUI;
using Xunit;

namespace TentoUI.Tests.DataDisplay;

public class TableStateTests
{
    private sealed record Person(int Id, string Name, int Age, string Role);

    private sealed class TestColumnDescriptor<TItem> : ITableColumnDescriptor<TItem>
    {
        public string? Key { get; init; }
        public string? Title { get; init; }
        public bool Visible { get; init; } = true;
        public bool Sortable { get; init; }
        public SortDirection DefaultSortOrder { get; init; } = SortDirection.None;
        public bool Filterable { get; init; }
        public string? FilterValue { get; set; }
        public Comparison<TItem>? CustomSorter { get; init; }
        public Func<TItem, object?>? ValueSelector { get; init; }
        public Func<TItem, string?, bool>? CustomFilterMatcher { get; init; }

        public string EffectiveKey => !string.IsNullOrWhiteSpace(Key)
            ? Key!
            : (!string.IsNullOrWhiteSpace(Title) ? Title! : GetHashCode().ToString(CultureInfo.InvariantCulture));

        public object? GetSortValue(TItem item) => ValueSelector?.Invoke(item);

        public object? GetFilterValue(TItem item) => ValueSelector?.Invoke(item);

        public bool MatchesFilter(TItem item, string? filterText)
        {
            if (string.IsNullOrWhiteSpace(filterText)) return true;
            if (CustomFilterMatcher != null) return CustomFilterMatcher(item, filterText.Trim());

            var value = GetFilterValue(item)?.ToString();
            return !string.IsNullOrEmpty(value) &&
                   value.Contains(filterText.Trim(), StringComparison.OrdinalIgnoreCase);
        }
    }

    private static List<Person> SamplePeople() =>
    [
        new(1, "Alice", 30, "Engineer"),
        new(2, "Bob", 25, "Designer"),
        new(3, "Charlie", 35, "Manager"),
        new(4, "Diana", 28, "Engineer"),
        new(5, "Eve", 22, "Intern")
    ];

    [Fact]
    public void SetColumnFilter_And_ClearAllFilters_FilterItems_And_ResetPageIndex()
    {
        var state = new TableState<Person>
        {
            DataSource = SamplePeople(),
            PageSize = 2,
            PageIndex = 2
        };

        var roleCol = new TestColumnDescriptor<Person>
        {
            Key = "role",
            Title = "Role",
            Filterable = true,
            ValueSelector = p => p.Role
        };
        state.AddColumn(roleCol);

        state.SetColumnFilter(roleCol, "Engineer");

        Assert.Equal(1, state.PageIndex);
        Assert.Equal("Engineer", state.GetColumnFilterValue(roleCol));
        Assert.True(state.HasAnyActiveFilter);
        Assert.Equal([1, 4], state.FilteredItems.Select(p => p.Id));

        state.ChangePage(2);
        state.ClearAllFilters();

        Assert.Equal(1, state.PageIndex);
        Assert.Null(state.GetColumnFilterValue(roleCol));
        Assert.False(state.HasAnyActiveFilter);
        Assert.Equal(5, state.FilteredItems.Count());
    }

    [Fact]
    public void SearchText_FiltersAcrossVisibleColumns_IgnoringHiddenColumns()
    {
        var state = new TableState<Person>
        {
            DataSource = SamplePeople()
        };

        var nameCol = new TestColumnDescriptor<Person>
        {
            Key = "name",
            Title = "Name",
            Visible = true,
            ValueSelector = p => p.Name
        };
        var hiddenRoleCol = new TestColumnDescriptor<Person>
        {
            Key = "role",
            Title = "Role",
            Visible = false,
            ValueSelector = p => p.Role
        };
        state.AddColumn(nameCol);
        state.AddColumn(hiddenRoleCol);

        // Matches visible Name column case-insensitively
        state.SearchText = "ali";
        Assert.Single(state.FilteredItems);
        Assert.Equal("Alice", state.FilteredItems.First().Name);

        // Does not match hidden Role column
        state.SearchText = "Engineer";
        Assert.Empty(state.FilteredItems);
        Assert.True(state.HasAnyActiveFilter);
    }

    [Fact]
    public void ToggleSort_CyclesNoneAscDescNone_AppliesDefaultSortOrder_And_UsesCustomSorter()
    {
        var state = new TableState<Person>
        {
            DataSource = SamplePeople()
        };

        var ageCol = new TestColumnDescriptor<Person>
        {
            Key = "age",
            Title = "Age",
            Sortable = true,
            DefaultSortOrder = SortDirection.Desc,
            ValueSelector = p => p.Age
        };
        var nameCol = new TestColumnDescriptor<Person>
        {
            Key = "name",
            Title = "Name",
            Sortable = true,
            CustomSorter = (a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase),
            ValueSelector = p => p.Name
        };
        var nonSortableCol = new TestColumnDescriptor<Person>
        {
            Key = "role",
            Title = "Role",
            Sortable = false,
            ValueSelector = p => p.Role
        };

        Assert.True(state.AddColumn(ageCol));
        Assert.False(state.AddColumn(ageCol)); // Duplicate add ignored
        state.AddColumn(nameCol);
        state.AddColumn(nonSortableCol);

        // DefaultSortOrder applied on first AddColumn
        Assert.Equal(ageCol, state.SortColumn);
        Assert.Equal(SortDirection.Desc, state.SortDirection);
        Assert.Equal([35, 30, 28, 25, 22], state.SortedItems.Select(p => p.Age));

        // Non-sortable column does not change sort
        state.ToggleSort(nonSortableCol);
        Assert.Equal(ageCol, state.SortColumn);

        // Switch to CustomSorter column -> Asc -> Desc (reversed) -> None
        state.ToggleSort(nameCol);
        Assert.Equal(nameCol, state.SortColumn);
        Assert.Equal(SortDirection.Asc, state.SortDirection);
        Assert.Equal(["Alice", "Bob", "Charlie", "Diana", "Eve"], state.SortedItems.Select(p => p.Name));

        state.ToggleSort(nameCol);
        Assert.Equal(SortDirection.Desc, state.SortDirection);
        Assert.Equal(["Eve", "Diana", "Charlie", "Bob", "Alice"], state.SortedItems.Select(p => p.Name));

        state.ToggleSort(nameCol);
        Assert.Null(state.SortColumn);
        Assert.Equal(SortDirection.None, state.SortDirection);
        Assert.Equal([1, 2, 3, 4, 5], state.SortedItems.Select(p => p.Id));
    }

    [Fact]
    public void Pagination_ClampsPageSizeAndPageIndex_ResetsOnSetPageSize_And_SupportsServerTotalCountPassthrough()
    {
        var state = new TableState<Person>
        {
            DataSource = SamplePeople(),
            PageSize = 0
        };

        Assert.Equal(1, state.EffectivePageSize);
        Assert.Equal(5, state.TotalPages);

        Assert.False(state.SetPageSize(0));
        Assert.True(state.SetPageSize(2));
        Assert.Equal(2, state.PageSize);
        Assert.Equal(1, state.PageIndex);
        Assert.Equal(3, state.TotalPages);
        Assert.Equal(1, state.PaginationStartItem);
        Assert.Equal(2, state.PaginationEndItem);
        Assert.Equal([1, 2], state.CurrentPageItems.Select(p => p.Id));

        state.ChangePage(99);
        Assert.Equal(3, state.PageIndex);
        Assert.Equal(5, state.PaginationStartItem);
        Assert.Equal(5, state.PaginationEndItem);
        Assert.Equal([5], state.CurrentPageItems.Select(p => p.Id));

        state.ChangePage(-5);
        Assert.Equal(1, state.PageIndex);

        // Server-side pagination passthrough: TotalCount=50, DataSource has 2 items for page 2
        state.DataSource = SamplePeople().Take(2).ToList();
        state.TotalCount = 50;
        state.ChangePage(2);
        Assert.Equal(25, state.TotalPages);
        Assert.Equal([1, 2], state.CurrentPageItems.Select(p => p.Id));
    }

    [Fact]
    public void Selection_And_Expansion_HandleSingleMultipleSelectAllAndToggle()
    {
        var people = SamplePeople();
        var state = new TableState<Person>
        {
            DataSource = people,
            PageSize = 2,
            RowSelection = RowSelectionMode.Single
        };

        state.ToggleSelectRow(people[0]);
        state.ToggleSelectRow(people[1]);
        Assert.Single(state.SelectedRows);
        Assert.Contains(people[1], state.SelectedRows);

        state.RowSelection = RowSelectionMode.Multiple;
        state.ToggleSelectRow(people[0]);
        Assert.Equal(2, state.SelectedRows.Count);
        Assert.True(state.IsAllSelected);

        state.ToggleSelectAllOnCurrentPage(false);
        Assert.Empty(state.SelectedRows);
        Assert.False(state.IsAllSelected);

        // Move to page 2 and select all on page 2 only
        state.ChangePage(2);
        state.ToggleSelectAllOnCurrentPage(true);
        Assert.Equal([people[2], people[3]], state.SelectedRows.OrderBy(p => p.Id));
        Assert.True(state.IsAllSelected);

        // Row expansion
        Assert.True(state.ToggleExpandRow(people[0]));
        Assert.True(state.IsExpanded(people[0]));
        Assert.Contains(people[0], state.ExpandedRows);
        Assert.False(state.ToggleExpandRow(people[0]));
        Assert.False(state.IsExpanded(people[0]));
    }

    [Fact]
    public void BuildQueryState_EmitsSnapshotWithActiveVisibleFiltersAndSort()
    {
        var state = new TableState<Person>
        {
            DataSource = SamplePeople(),
            PageSize = 2
        };

        var nameCol = new TestColumnDescriptor<Person>
        {
            Key = "name",
            Title = "Name",
            Sortable = true,
            Filterable = true,
            ValueSelector = p => p.Name
        };
        var hiddenFilterCol = new TestColumnDescriptor<Person>
        {
            Key = "role",
            Title = "Role",
            Visible = false,
            Filterable = true,
            FilterValue = "Engineer",
            ValueSelector = p => p.Role
        };

        state.AddColumn(nameCol);
        state.AddColumn(hiddenFilterCol);
        state.ToggleSort(nameCol);
        state.SetColumnFilter(nameCol, "Ali");
        state.ChangePage(1);

        var snapshot = state.BuildQueryState();

        Assert.Equal(1, snapshot.PageIndex);
        Assert.Equal(2, snapshot.PageSize);
        Assert.Equal("Name", snapshot.SortColumnTitle);
        Assert.Equal("name", snapshot.SortColumnKey);
        Assert.Equal(SortDirection.Asc, snapshot.SortDirection);
        Assert.Single(snapshot.Filters);
        Assert.Equal("Ali", snapshot.Filters["name"]);
    }
}
