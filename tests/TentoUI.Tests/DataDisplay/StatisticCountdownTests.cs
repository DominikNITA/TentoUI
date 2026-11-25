namespace TentoUI.Tests.DataDisplay;

public class StatisticCountdownTests : BunitContext
{
    [Fact]
    public void StatisticCountdown_RendersTitleAndInitialFormattedValue()
    {
        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Title, "Flash Sale Ends In")
            .Add(p => p.Duration, TimeSpan.FromHours(2).Add(TimeSpan.FromMinutes(15)).Add(TimeSpan.FromSeconds(30)))
            .Add(p => p.Format, "HH:mm:ss"));

        cut.Find(".tento-statistic-title").TextContent.Trim().Should().Be("Flash Sale Ends In");
        var valueText = cut.Find(".tento-statistic-value").TextContent.Trim();
        valueText.Should().MatchRegex(@"^02:15:(29|30)$");
    }

    [Fact]
    public void StatisticCountdown_ClampsPastTargetToZero()
    {
        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Value, DateTimeOffset.UtcNow.AddMinutes(-5))
            .Add(p => p.Format, "HH:mm:ss"));

        cut.Find(".tento-statistic-value").TextContent.Trim().Should().Be("00:00:00");
    }

    [Fact]
    public void StatisticCountdown_FormatsDaysHoursMinutesSecondsAndMilliseconds()
    {
        var span = new TimeSpan(days: 2, hours: 5, minutes: 9, seconds: 7, milliseconds: 42);

        StatisticCountdown.FormatRemaining(span, "DD HH:mm:ss.SSS").Should().Be("02 05:09:07.042");
        StatisticCountdown.FormatRemaining(span, "HH:mm:ss").Should().Be("53:09:07");
    }

    [Fact]
    public void StatisticCountdown_RendersPrefixAndSuffix()
    {
        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Duration, TimeSpan.Zero)
            .Add(p => p.Prefix, "T-")
            .Add(p => p.Suffix, "left"));

        cut.Find(".tento-statistic-prefix").TextContent.Trim().Should().Be("T-");
        cut.Find(".tento-statistic-suffix").TextContent.Trim().Should().Be("left");
        cut.Find(".tento-statistic-value").TextContent.Trim().Should().Be("00:00:00");
    }

    [Fact]
    public async Task StatisticCountdown_InvokesOnFinishOnce_WhenReachingZero()
    {
        var finishCount = 0;
        var changeCount = 0;

        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Duration, TimeSpan.FromMilliseconds(120))
            .Add(p => p.Format, "ss.SSS")
            .Add(p => p.OnChange, _ => changeCount++)
            .Add(p => p.OnFinish, () => finishCount++));

        var deadline = DateTime.UtcNow.AddSeconds(3);
        while (finishCount == 0 && DateTime.UtcNow < deadline)
        {
            await Task.Delay(30);
        }

        finishCount.Should().Be(1);
        changeCount.Should().BeGreaterThanOrEqualTo(1);
        cut.Find(".tento-statistic-value").TextContent.Trim().Should().Be("00.000");

        await cut.Instance.DisposeAsync();
    }

    [Fact]
    public async Task StatisticCountdown_DisposesCleanly_WhileTimerActive()
    {
        var cut = Render<StatisticCountdown>(parameters => parameters
            .Add(p => p.Duration, TimeSpan.FromMinutes(10)));

        await cut.Instance.DisposeAsync();
        await cut.Instance.DisposeAsync(); // Idempotent disposal
    }
}
