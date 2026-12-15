using System;

namespace Afov.Weather.Core.Weather;

public readonly struct WeatherState
{
    public WeatherType From { get; }
    public WeatherType To { get; }
    public float Progress { get; }

    public bool IsSteady => From == To || Progress >= 1f;


    public WeatherState(WeatherType from, WeatherType to, float progress)
    {
        if (!(progress >= 0f && progress <= 1f))
            throw new ArgumentOutOfRangeException(nameof(progress), progress, "Progress must be between 0 and 1");

        From = from;
        To = to;
        Progress = progress;
    }

    public static WeatherState Steady(WeatherType weather)
    {
        return new WeatherState(weather, weather, 1f);
    }

    public override string ToString()
    {
        return IsSteady
            ? WeatherTypeNames.ToGameName(To)
            : $"{WeatherTypeNames.ToGameName(From)} -> {WeatherTypeNames.ToGameName(To)} ({Progress:P0})";
    }
}
