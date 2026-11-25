namespace TentoUI;

/// <summary>Specifies the chart rendering style for a sparkline.</summary>
public enum SparklineType
{
    /// <summary>Renders a line chart.</summary>
    Line,
    /// <summary>Renders a filled area chart.</summary>
    Area,
    /// <summary>Renders a vertical bar chart.</summary>
    Bar
}

/// <summary>Specifies the trend color direction of a sparkline.</summary>
public enum SparklineTrend
{
    /// <summary>Automatically infers trend from the first and last data points.</summary>
    Auto,
    /// <summary>Indicates an upward positive trend.</summary>
    Up,
    /// <summary>Indicates a downward negative trend.</summary>
    Down,
    /// <summary>Indicates a neutral trend.</summary>
    Neutral
}
