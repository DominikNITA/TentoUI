namespace TentoUI;

/// <summary>Specifies the visual status of a gauge or meter.</summary>
[Since("1.0.0")]
public enum GaugeStatus
{
    /// <summary>Default neutral gauge status.</summary>
    Default,
    /// <summary>Success gauge status.</summary>
    Success,
    /// <summary>Warning gauge status.</summary>
    Warning,
    /// <summary>Error gauge status.</summary>
    Error
}

/// <summary>Represents a labeled segment in a multi-segment meter.</summary>
/// <param name="Label">The display label for the segment.</param>
/// <param name="Value">The numeric value of the segment.</param>
/// <param name="ColorClass">An optional CSS color class override for the segment.</param>
[Since("1.0.0")]
public sealed record MeterSegment(
    string Label,
    double Value,
    string? ColorClass = null);
