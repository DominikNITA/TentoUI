using System;

namespace TentoUI.Tests.DataEntry;

public class DateOnlyPickerTests : BunitContext
{
    public DateOnlyPickerTests()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
    }

    [Fact]
    public void DatePicker_BindsAndSelectsDateOnly()
    {
        DateOnly? selectedDate = new(2026, 4, 17);
        var cut = Render<DatePicker<DateOnly?>>(parameters => parameters
            .Add(x => x.Value, selectedDate)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<DateOnly?>(this, value => selectedDate = value)));

        cut.Find(".tento-datepicker > div").Click();
        cut.FindAll("[role='gridcell']").Single(day => day.TextContent.Trim() == "20").Click();

        selectedDate.Should().Be(new DateOnly(2026, 4, 20));
        cut.Find("input[type='text']").GetAttribute("value").Should().Be("2026-04-20");
    }

    [Fact]
    public void DateRangePicker_BindsDateOnlyEndpointsAndEmitsDateOnlyRange()
    {
        DateOnly? start = null;
        DateOnly? end = null;
        DateOnlyRange? selectedRange = null;

        var cut = Render<DateRangePicker<DateOnly?>>(parameters => parameters
            .Add(x => x.StartDate, start)
            .Add(x => x.StartDateChanged, EventCallback.Factory.Create<DateOnly?>(this, value => start = value))
            .Add(x => x.EndDate, end)
            .Add(x => x.EndDateChanged, EventCallback.Factory.Create<DateOnly?>(this, value => end = value))
            .Add(x => x.OnDateOnlyRangeChange, EventCallback.Factory.Create<DateOnlyRange>(this, value => selectedRange = value)));

        cut.Find("[role='group']").Click();
        cut.FindAll("[role='gridcell']").Single(day => day.TextContent.Trim() == "10").Click();
        cut.FindAll("[role='gridcell']").Single(day => day.TextContent.Trim() == "15").Click();

        start.Should().Be(new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 10));
        end.Should().Be(new DateOnly(DateTime.Today.Year, DateTime.Today.Month, 15));
        selectedRange.Should().Be(new DateOnlyRange(start, end));
    }

    [Fact]
    public void DateRangePicker_UsesPolishPlaceholdersAndPresets()
    {
        var cut = Render<TentoLocale>(parameters => parameters
            .Add(x => x.Value, TentoLocale.PlPL)
            .AddChildContent<DateRangePicker<DateOnly?>>());

        var inputs = cut.FindAll("input[type='text']");
        inputs[0].GetAttribute("placeholder").Should().Be("Data początkowa");
        inputs[1].GetAttribute("placeholder").Should().Be("Data końcowa");

        cut.Find("[role='group']").Click();
        cut.Find(".tento-daterangepicker-presets").TextContent.Should().Contain("Ostatnie 7 dni");
    }

    [Fact]
    public void DatePicker_SelectTime_RetainsAndUpdatesDateTimeValue()
    {
        DateTime? selectedDate = new(2026, 4, 17, 13, 15, 0);
        var cut = Render<DatePicker<DateTime?>>(parameters => parameters
            .Add(x => x.Value, selectedDate)
            .Add(x => x.ValueChanged, EventCallback.Factory.Create<DateTime?>(this, value => selectedDate = value))
            .Add(x => x.SelectTime, true));

        cut.Find("input[type='text']").GetAttribute("value").Should().Be("2026-04-17 13:15");
        cut.Find(".tento-datepicker > div").Click();
        cut.Find("input[type='time']").Change("08:45");

        selectedDate.Should().Be(new DateTime(2026, 4, 17, 8, 45, 0));
        cut.Find(".tento-datepicker-popover").Should().NotBeNull();
    }

    [Fact]
    public void ModalTheme_UsesTheCurrentElevatedSurfaceForItsBackground()
    {
        var theme = new TentoTheme
        {
            Dark = new DarkThemeOptions { ElevatedSurfaceBgColor = "#202938" }
        };

        var css = theme.ToCssStyle(darkMode: true);

        css.Should().Contain("--tento-bg-surface-elevated: #202938;");
        css.Should().NotContain("--tento-modal-bg");

        var cut = Render<TentoConfigProvider>(parameters => parameters
            .Add(x => x.Theme, theme)
            .Add(x => x.DarkMode, true)
            .AddChildContent<Modal>(modal => modal.Add(x => x.Visible, true)));

        cut.Find("[data-theme='dark']").GetAttribute("style").Should().Contain("--tento-bg-surface-elevated: #202938;");
        cut.Find("[role='dialog'] .tento-animate-scale-in").GetAttribute("style")
            .Should().Contain("var(--tento-modal-bg, var(--tento-bg-surface-elevated, #ffffff))");
    }
}
