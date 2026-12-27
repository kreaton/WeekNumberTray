namespace WeekNumberTray.Tests;

public class WeekTests
{
    [Theory]
    [InlineData(2026, 12, 31, "Week 53 (2026)\nThursday 31 December 2026")]
    [InlineData(2027, 1, 3, "Week 53 (2026)\nSunday 3 January 2027")]      // still last year's week
    [InlineData(2027, 1, 4, "Week 1 (2027)\nMonday 4 January 2027")]
    [InlineData(2025, 12, 29, "Week 1 (2026)\nMonday 29 December 2025")]   // already next year's week
    public void The_tooltip_has_the_iso_week_and_its_year(int year, int month, int day, string text) =>
        Assert.Equal(text, TrayController.Tooltip(new DateTime(year, month, day)));

    [Fact]
    public void The_tooltip_always_fits() =>
        // Windows allows 127 characters and throws above that
        Assert.All(Enumerable.Range(0, 366), i => Assert.InRange(TrayController.Tooltip(new DateTime(2026, 1, 1).AddDays(i)).Length, 1, 127));

    [Theory]
    [InlineData("2026-06-01", "2026-06-01")]      // a Monday
    [InlineData("2026-02-01", "2026-01-26")]      // a Sunday
    [InlineData("2027-01-01", "2026-12-28")]
    public void The_calendar_starts_on_the_monday_before_the_first(string first, string monday) =>
        Assert.Equal(DateTime.Parse(monday), CalendarWindow.MondayOnOrBefore(DateTime.Parse(first)));

    [Fact]
    public void Six_rows_show_every_day_of_any_month()
    {
        for (var month = new DateTime(2020, 1, 1); month.Year < 2032; month = month.AddMonths(1))
        {
            var start = CalendarWindow.MondayOnOrBefore(month);
            Assert.Equal(DayOfWeek.Monday, start.DayOfWeek);
            Assert.True(start <= month && start.AddDays(6 * 7) >= month.AddMonths(1));
        }
    }

    [Fact]
    public void The_first_of_the_month_has_no_time() =>
        Assert.Equal(new DateTime(2026, 5, 1), CalendarWindow.FirstOfMonth(new DateTime(2026, 5, 31, 23, 59, 0)));

    [Theory]
    [InlineData(1)]
    [InlineData(53)]
    public void The_icon_has_white_digits_on_blue(int week)
    {
        var icon = WeekIcon.Create(week);
        try
        {
            using var bitmap = icon.ToBitmap();
            var pixels = Enumerable.Range(0, bitmap.Width * bitmap.Height)
                .Select(i => bitmap.GetPixel(i % bitmap.Width, i / bitmap.Width)).ToList();
            Assert.Equal(bitmap.Width, bitmap.Height);
            Assert.Contains(pixels, p => p is { R: > 200, G: > 200, B: > 200, A: 255 });
            Assert.Contains(pixels, p => p is { R: < 30, B: > 150, A: 255 });
        }
        finally { WeekIcon.Destroy(icon); }
    }

    [Fact]
    public void Freeing_no_icon_is_fine() => WeekIcon.Destroy(null);
}
