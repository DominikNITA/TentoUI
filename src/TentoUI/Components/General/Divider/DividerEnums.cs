namespace TentoUI;

/// <summary>
/// Specifies the layout axis of a divider line.
/// </summary>
public enum DividerType
{
    /// <summary>Horizontal divider separating stacked content.</summary>
    Horizontal,

    /// <summary>Vertical divider separating inline content.</summary>
    Vertical
}

/// <summary>
/// Specifies the horizontal alignment of text embedded within a horizontal divider.
/// </summary>
public enum DividerOrientation
{
    /// <summary>Aligns the divider text toward the left edge.</summary>
    Left,

    /// <summary>Centers the divider text.</summary>
    Center,

    /// <summary>Aligns the divider text toward the right edge.</summary>
    Right
}
