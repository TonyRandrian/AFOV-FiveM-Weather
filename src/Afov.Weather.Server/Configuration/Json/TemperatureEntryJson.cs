using System;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Weather;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Json;

internal sealed class TemperatureEntryJson
{
    [JsonProperty(Required = Required.Always)]
    public string Weather { get; set; } = string.Empty;

    [JsonProperty(Required = Required.Always)]
    public int FromHour { get; set; }

    [JsonProperty(Required = Required.Always)]
    public int ToHour { get; set; }

    [JsonProperty(Required = Required.Always)]
    public float Celsius { get; set; }


    public TemperatureEntry ToEntry()
    {
        return !WeatherTypeNames.TryParse(Weather, out WeatherType weather)
            ? throw new ArgumentException($"Unknown weather '{Weather}'.", nameof(Weather))
            : new TemperatureEntry(weather, new HourRange(FromHour, ToHour), Celsius);
    }
}
