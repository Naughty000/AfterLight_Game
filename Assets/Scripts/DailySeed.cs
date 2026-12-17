using System;

public static class DailySeed
{
    // UTC so timezone changes don't re-roll the daily mid-day
    public static int Today()
    {
        var d = DateTime.UtcNow.Date;
        return d.Year * 10000 + d.Month * 100 + d.Day;
    }

    // Nice string for debug/UI
    public static string TodayString() => DateTime.UtcNow.ToString("yyyy-MM-dd");
}