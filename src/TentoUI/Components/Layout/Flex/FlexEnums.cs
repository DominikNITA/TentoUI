namespace TentoUI;

/// <summary>
/// Specifies how flex items wrap within a <see cref="Flex"/> container.
/// </summary>
public enum FlexWrap
{
    /// <summary>Items are laid out in a single line without wrapping.</summary>
    NoWrap,
    /// <summary>Items wrap onto multiple lines from top to bottom.</summary>
    Wrap,
    /// <summary>Items wrap onto multiple lines in reverse order.</summary>
    WrapReverse
}

/// <summary>
/// Specifies main-axis alignment of items within a <see cref="Flex"/> container.
/// </summary>
public enum FlexJustify
{
    /// <summary>Packs items toward the start of the main axis.</summary>
    Start,
    /// <summary>Packs items toward the end of the main axis.</summary>
    End,
    /// <summary>Centers items along the main axis.</summary>
    Center,
    /// <summary>Distributes items evenly with the first at the start and last at the end.</summary>
    SpaceBetween,
    /// <summary>Distributes items evenly with equal space around each item.</summary>
    SpaceAround,
    /// <summary>Distributes items with equal space between all items and edges.</summary>
    SpaceEvenly
}

/// <summary>
/// Specifies cross-axis alignment of items within a <see cref="Flex"/> container.
/// </summary>
public enum FlexAlign
{
    /// <summary>Aligns items to the start of the cross axis.</summary>
    Start,
    /// <summary>Centers items along the cross axis.</summary>
    Center,
    /// <summary>Aligns items to the end of the cross axis.</summary>
    End,
    /// <summary>Stretches items to fill the cross axis.</summary>
    Stretch,
    /// <summary>Aligns items along their text baselines.</summary>
    Baseline
}

/// <summary>
/// Specifies preset gap spacing between items in a <see cref="Flex"/> container.
/// </summary>
public enum FlexGap
{
    /// <summary>No gap between items.</summary>
    None,
    /// <summary>Small gap between items.</summary>
    Small,
    /// <summary>Medium gap between items.</summary>
    Middle,
    /// <summary>Large gap between items.</summary>
    Large
}
