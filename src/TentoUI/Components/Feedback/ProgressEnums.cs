namespace TentoUI;

/// <summary>
/// Specifies the visual layout of a progress indicator.
/// </summary>
public enum ProgressType
{
    /// <summary>Renders a horizontal linear progress bar.</summary>
    Line,

    /// <summary>Renders a circular progress ring.</summary>
    Circle
}

/// <summary>
/// Specifies the completion or state style of a progress indicator.
/// </summary>
public enum ProgressStatus
{
    /// <summary>Standard in-progress appearance.</summary>
    Normal,

    /// <summary>Animated active progress appearance.</summary>
    Active,

    /// <summary>Completed successfully appearance.</summary>
    Success,

    /// <summary>Error or failed progress appearance.</summary>
    Exception
}
