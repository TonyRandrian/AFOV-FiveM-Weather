using System;

namespace Afov.Weather.Core.Weather;

public sealed class WeatherCycleSettings
{
    public static readonly TimeSpan MinimumHoldDuration = TimeSpan.FromMinutes(1);
    public static readonly TimeSpan MaximumHoldDuration = TimeSpan.FromDays(1);

    public TimeSpan MinimumDuration { get; }
    public TimeSpan MaximumDuration { get; }
    public WeatherPattern Pattern { get; }


    public WeatherCycleSettings(TimeSpan minimumDuration, TimeSpan maximumDuration, WeatherPattern pattern)
    {
        if (minimumDuration < MinimumHoldDuration)
            throw new ArgumentOutOfRangeException(
                nameof(minimumDuration), minimumDuration, $"Minimum duration must be at least {MinimumHoldDuration}.");

        if (maximumDuration < minimumDuration || maximumDuration > MaximumHoldDuration)
            throw new ArgumentOutOfRangeException(
                nameof(maximumDuration), maximumDuration,
                $"Maximum duration must be between the minimum duration and {MaximumHoldDuration}");

        MinimumDuration = minimumDuration;
        MaximumDuration = maximumDuration;
        Pattern = pattern ?? throw new ArgumentNullException(nameof(pattern));
    }
}
