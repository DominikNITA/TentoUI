namespace TentoUI;

/// <summary>
/// Specifies horizontal alignment of columns within a <see cref="Row"/>.
/// </summary>
public enum RowJustify
{
    /// <summary>Packs columns toward the start of the row.</summary>
    Start,
    /// <summary>Packs columns toward the end of the row.</summary>
    End,
    /// <summary>Centers columns horizontally within the row.</summary>
    Center,
    /// <summary>Distributes columns evenly with equal space around each column.</summary>
    SpaceAround,
    /// <summary>Distributes columns evenly with the first at the start and last at the end.</summary>
    SpaceBetween,
    /// <summary>Distributes columns with equal space between all columns and edges.</summary>
    SpaceEvenly
}

/// <summary>
/// Specifies vertical alignment of columns within a <see cref="Row"/>.
/// </summary>
public enum RowAlign
{
    /// <summary>Aligns columns to the top of the row.</summary>
    Top,
    /// <summary>Centers columns vertically within the row.</summary>
    Middle,
    /// <summary>Aligns columns to the bottom of the row.</summary>
    Bottom,
    /// <summary>Stretches columns to match the row height.</summary>
    Stretch
}

/// <summary>
/// Cascading gutter configuration shared by a <see cref="Row"/> with its child <see cref="Col"/> components.
/// </summary>
public class RowContext
{
    /// <summary>
    /// Gets or sets the horizontal gutter spacing in pixels.
    /// </summary>
    public int HorizontalGutter { get; set; }

    /// <summary>
    /// Gets or sets the vertical gutter spacing in pixels.
    /// </summary>
    public int VerticalGutter { get; set; }
}

/// <summary>
/// Responsive column sizing and positioning settings for a <see cref="Col"/> component.
/// </summary>
public class ColSpanSettings
{
    /// <summary>
    /// Gets or sets the number of grid columns to span (out of 24).
    /// </summary>
    public int? Span { get; set; }

    /// <summary>
    /// Gets or sets the number of grid columns to offset to the right.
    /// </summary>
    public int? Offset { get; set; }

    /// <summary>
    /// Gets or sets the flex order of the column.
    /// </summary>
    public int? Order { get; set; }

    /// <summary>
    /// Gets or sets the number of grid columns to pull to the left.
    /// </summary>
    public int? Pull { get; set; }

    /// <summary>
    /// Gets or sets the number of grid columns to push to the right.
    /// </summary>
    public int? Push { get; set; }
}
