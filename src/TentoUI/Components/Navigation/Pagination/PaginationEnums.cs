namespace TentoUI;

/// <summary>
/// Specifies the placement of a <see cref="Pagination"/> control relative to associated content.
/// </summary>
public enum PaginationPosition
{
    /// <summary>Bottom-right corner.</summary>
    BottomRight,
    /// <summary>Bottom-left corner.</summary>
    BottomLeft,
    /// <summary>Centered at the bottom.</summary>
    BottomCenter,
    /// <summary>Top-right corner.</summary>
    TopRight,
    /// <summary>Top-left corner.</summary>
    TopLeft,
    /// <summary>Centered at the top.</summary>
    TopCenter,
    /// <summary>Displayed at both top and bottom.</summary>
    Both
}

/// <summary>
/// Provides the current item range and total count for custom <see cref="Pagination"/> total templates.
/// </summary>
/// <param name="StartItem">1-based index of the first item on the current page.</param>
/// <param name="EndItem">1-based index of the last item on the current page.</param>
/// <param name="TotalItems">Total number of items across all pages.</param>
public record PaginationRangeContext(int StartItem, int EndItem, int TotalItems);
