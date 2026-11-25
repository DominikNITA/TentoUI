namespace TentoUI;

/// <summary>
/// Specifies the layout direction of a <see cref="Space"/> container.
/// </summary>
public enum SpaceDirection
{
    /// <summary>Arranges items horizontally in a row.</summary>
    Horizontal,
    /// <summary>Arranges items vertically in a column.</summary>
    Vertical
}

/// <summary>
/// Specifies preset spacing sizes between items in a <see cref="Space"/> container.
/// </summary>
public enum SpaceSize
{
    /// <summary>Small spacing between items.</summary>
    Small,
    /// <summary>Medium spacing between items.</summary>
    Middle,
    /// <summary>Large spacing between items.</summary>
    Large
}

/// <summary>
/// Specifies cross-axis alignment of items within a <see cref="Space"/> container.
/// </summary>
public enum SpaceAlign
{
    /// <summary>Aligns items to the start of the cross axis.</summary>
    Start,
    /// <summary>Aligns items to the end of the cross axis.</summary>
    End,
    /// <summary>Centers items along the cross axis.</summary>
    Center,
    /// <summary>Aligns items along their text baselines.</summary>
    Baseline
}
