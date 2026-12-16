using System;

namespace Afov.Weather.Core.Weather;

public sealed class WeatherSettings
{
    public static readonly TimeSpan MaximumTransitionDuration = TimeSpan.FromHours(1);

    public WeatherType StartWeather { get; }
    public TimeSpan TransitionDuration { get; }

    public WeatherCycleSettings Cycle { get; }


    public WeatherSettings(WeatherType startWeather, TimeSpan transitionDuration, WeatherCycleSettings cycle)
    {
        if (transitionDuration < TimeSpan.Zero || transitionDuration > MaximumTransitionDuration)
            throw new ArgumentOutOfRangeException(
                nameof(transitionDuration), transitionDuration,
                $"Transition duration must be between 00:00:00 and {MaximumTransitionDuration}.");

        StartWeather = startWeather;
        TransitionDuration = transitionDuration;
        Cycle = cycle ?? throw new ArgumentNullException(nameof(cycle));
    }
}
