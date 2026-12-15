using System;

namespace Afov.Weather.Core.Clock;

public sealed class ClockSettings
{
    private const int MinutesPerDay = 24 * 60;

    public static readonly TimeSpan MinimumDayDuration = TimeSpan.FromMinutes(1);
    public static readonly TimeSpan MaximumDayDuration = TimeSpan.FromDays(1);

    public TimeSpan DayDuration { get; }
    public TimeSpan RealTimePerGameMinute { get; }
    public double TimeScale { get; }
    public GameTime StartTime { get; }


    public ClockSettings(TimeSpan dayDuration, GameTime startTime)
    {
        if (dayDuration < MinimumDayDuration)
            throw new ArgumentOutOfRangeException(
                nameof(dayDuration), dayDuration, $"A game day must last at least {MinimumDayDuration}.");

        if (dayDuration > MaximumDayDuration)
            throw new ArgumentOutOfRangeException(
                nameof(dayDuration), dayDuration, $"A game day must last at most {MaximumDayDuration}.");

        DayDuration = dayDuration;
        RealTimePerGameMinute = TimeSpan.FromTicks(dayDuration.Ticks / MinutesPerDay);
        TimeScale = (double)TimeSpan.TicksPerDay / dayDuration.Ticks;
        StartTime = startTime;
    }

    public TimeSpan ToGameTime(TimeSpan realElapsed)
    {
        return realElapsed < TimeSpan.Zero
            ? throw new ArgumentOutOfRangeException(nameof(realElapsed), realElapsed, "Elapsed time must not be negative")
            : TimeSpan.FromTicks((long)(realElapsed.Ticks * TimeScale));
    }
}
