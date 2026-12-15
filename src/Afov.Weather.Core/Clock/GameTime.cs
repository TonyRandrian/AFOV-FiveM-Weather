using System;

namespace Afov.Weather.Core.Clock;

public readonly struct GameTime
{
    private readonly long _ticks;

    public int Hour => (int)(_ticks / TimeSpan.TicksPerHour);
    public int Minute => (int)(_ticks / TimeSpan.TicksPerMinute % 60);
    public int Second => (int)(_ticks / TimeSpan.TicksPerSecond % 60);
    public TimeSpan TimeOfDay => TimeSpan.FromTicks(_ticks);


    private GameTime(long ticks)
    {
        _ticks = ticks;
    }

    public static GameTime At(int hour, int minute = 0, int second = 0)
    {
        if (hour < 0 || hour > 23)
            throw new ArgumentOutOfRangeException(nameof(hour), hour, "Hour must be between 0 and 23");

        if (minute < 0 || minute > 59)
            throw new ArgumentOutOfRangeException(nameof(minute), minute, "Minute must be between 0 and 59");

        if (second < 0 || second > 59)
            throw new ArgumentOutOfRangeException(nameof(second), second, "Second must be between 0 and 59");

        return new GameTime(new TimeSpan(hour, minute, second).Ticks);
    }

    public static GameTime FromTimeOfDay(TimeSpan timeOfDay)
    {
        if (timeOfDay < TimeSpan.Zero || timeOfDay.Ticks >= TimeSpan.TicksPerDay)
            throw new ArgumentOutOfRangeException(
                nameof(timeOfDay), timeOfDay, "Time of day must be between 00:00:00 and 23:59:59");

        return new GameTime(timeOfDay.Ticks);
    }

    public GameTime Add(TimeSpan duration)
    {
        long ticks = (_ticks + duration.Ticks % TimeSpan.TicksPerDay) % TimeSpan.TicksPerDay;

        if (ticks < 0)
            ticks += TimeSpan.TicksPerDay;

        return new GameTime(ticks);
    }

    public override string ToString()
    {
        return $"{Hour:00}:{Minute:00}:{Second:00}";
    }
}
