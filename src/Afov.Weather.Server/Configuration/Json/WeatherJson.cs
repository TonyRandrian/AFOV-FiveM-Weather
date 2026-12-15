using System;

using Afov.Weather.Core.Weather;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Json;

internal sealed class WeatherJson
{
    [JsonProperty(Required = Required.Always)]
    public string StartWeather { get; set; } = string.Empty;


    public WeatherSettings ToSettings()
    {
        if (!WeatherTypeNames.TryParse(StartWeather, out WeatherType startWeather))
            throw new ArgumentException($"Unknown weather '{StartWeather}'.", nameof(StartWeather));

        return new WeatherSettings(startWeather);
    }
}
