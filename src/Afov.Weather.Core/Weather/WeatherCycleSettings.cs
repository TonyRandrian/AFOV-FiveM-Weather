using System;

namespace Afov.Weather.Core.Weather;

public sealed class WeatherCycleSettings
{
    public static readonly TimeSpan LowestAllowedDuration = TimeSpan.FromSeconds(1);
    public static readonly TimeSpan HighestAllowedDuration = TimeSpan.FromDays(1);

    public TimeSpan MinimumDuration { get; }
    public TimeSpan MaximumDuration { get; }
    public WeatherPattern Pattern { get; }


    public WeatherCycleSettings(TimeSpan minimumDuration, TimeSpan maximumDuration, WeatherPattern pattern)
    {
        if (minimumDuration < LowestAllowedDuration)
            throw new ArgumentOutOfRangeException(
                nameof(minimumDuration), minimumDuration, $"Minimum duration must be at least {LowestAllowedDuration}.");

        if (maximumDuration < minimumDuration || maximumDuration > HighestAllowedDuration)
            throw new ArgumentOutOfRangeException(
                nameof(maximumDuration), maximumDuration,
                $"Maximum duration must be between the minimum duration and {HighestAllowedDuration}");

        MinimumDuration = minimumDuration;
        MaximumDuration = maximumDuration;
        Pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
    }
}
