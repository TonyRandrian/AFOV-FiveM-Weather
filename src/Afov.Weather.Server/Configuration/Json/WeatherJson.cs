using System;

using Afov.Weather.Core.Weather;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Json;

internal sealed class WeatherJson
{
    [JsonProperty(Required = Required.Always)]
    public string StartWeather { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public TimeSpan TransitionDuration { get; set; }

    [JsonProperty(Required = Required.Always)]
    public WeatherCycleJson Cycle { get; set; } = new();


    public WeatherSettings ToSettings()
    {
        if (!WeatherTypeNames.TryParse(StartWeather, out WeatherType startWeather))
            throw new ArgumentException($"Unknown weather '{StartWeather}'.", nameof(StartWeather));

        return new WeatherSettings(startWeather, TransitionDuration, Cycle.ToSettings());
    }
}
