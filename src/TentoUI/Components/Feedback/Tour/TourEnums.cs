namespace TentoUI;

/// <summary>
/// Describes a single step in a guided tour sequence.
/// </summary>
public class TourStepInfo
{
    /// <summary>Gets or sets the step heading displayed in the tour popover.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the optional descriptive body text for the step.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the CSS selector of the target DOM element to highlight.</summary>
    public string? TargetSelector { get; set; }
}

/// <summary>
/// Represents the bounding rectangle and viewport dimensions of a tour target element.
/// </summary>
public class TourTargetRect
{
    /// <summary>Gets or sets the distance in pixels from the left edge of the viewport.</summary>
    public double Left { get; set; }

    /// <summary>Gets or sets the distance in pixels from the top edge of the viewport.</summary>
    public double Top { get; set; }

    /// <summary>Gets or sets the distance in pixels from the left edge of the viewport to the right edge of the element.</summary>
    public double Right { get; set; }

    /// <summary>Gets or sets the distance in pixels from the top edge of the viewport to the bottom edge of the element.</summary>
    public double Bottom { get; set; }

    /// <summary>Gets or sets the width of the target element in pixels.</summary>
    public double Width { get; set; }

    /// <summary>Gets or sets the height of the target element in pixels.</summary>
    public double Height { get; set; }

    /// <summary>Gets or sets the current viewport width in pixels.</summary>
    public double WindowWidth { get; set; }

    /// <summary>Gets or sets the current viewport height in pixels.</summary>
    public double WindowHeight { get; set; }
}
