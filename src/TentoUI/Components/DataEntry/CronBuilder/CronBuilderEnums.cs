namespace TentoUI;

/// <summary>
/// Specifies the schedule frequency mode in a CronBuilder component.
/// </summary>
[Since("1.0.0")]
public enum CronScheduleMode
{
    /// <summary>Runs at an interval of minutes.</summary>
    Minutes,
    /// <summary>Runs at an interval of hours.</summary>
    Hourly,
    /// <summary>Runs daily at a specified time.</summary>
    Daily,
    /// <summary>Runs weekly on selected days.</summary>
    Weekly,
    /// <summary>Runs monthly on selected days.</summary>
    Monthly,
    /// <summary>Uses a custom raw cron expression.</summary>
    Custom
}
