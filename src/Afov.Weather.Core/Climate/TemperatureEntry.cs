using System;

using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Climate;

public sealed class TemperatureEntry
{
    public WeatherType Weather { get; }
    public HourRange Hours { get; }
    public float Celsius { get; }


    public TemperatureEntry(WeatherType weather, HourRange hours, float celsius)
    {
        if (hours.ToHour <= hours.FromHour)
            throw new ArgumentException("Hour range is not initialized.", nameof(hours));

        Weather = weather;
        Hours = hours;
        Celsius = Guard.Finite(celsius, nameof(celsius));
    }
}
