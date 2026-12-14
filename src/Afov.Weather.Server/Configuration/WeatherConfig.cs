using System;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;

namespace Afov.Weather.Server.Configuration;

public sealed class WeatherConfig
{
    public ClockSettings Clock { get; }
    public TemperatureTable Temperatures { get; }


    public WeatherConfig(ClockSettings clock, TemperatureTable temperatures)
    {
        Clock = clock ?? throw new ArgumentNullException(nameof(clock));
        Temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
    }
}
