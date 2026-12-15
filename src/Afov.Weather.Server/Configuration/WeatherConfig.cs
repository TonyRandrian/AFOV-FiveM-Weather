using System;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Server.Configuration;

public sealed class WeatherConfig
{
    public ClockSettings Clock { get; }
    public TemperatureTable Temperatures { get; }
    public WeatherSettings Weather { get; }


    public WeatherConfig(ClockSettings clock, TemperatureTable temperatures, WeatherSettings weather)
    {
        Clock = clock ?? throw new ArgumentNullException(nameof(clock));
        Temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
        Weather = weather ?? throw new ArgumentNullException(nameof(weather));
    }
}
