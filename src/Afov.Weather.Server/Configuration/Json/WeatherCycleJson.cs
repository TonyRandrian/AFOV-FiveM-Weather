using System;
using System.Collections.Generic;

using Afov.Weather.Core.Weather;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Json;

internal sealed class WeatherCycleJson
{
    [JsonProperty(Required = Required.Always)]
    public TimeSpan MinimumDuration { get; set; }

    [JsonProperty(Required = Required.Always)]
    public TimeSpan MaximumDuration { get; set; }

    [JsonProperty(Required = Required.Always)]
    public Dictionary<string, Dictionary<string, int>> Next { get; set; } = [];


    public WeatherCycleSettings ToSettings()
    {
        Dictionary<WeatherType, IReadOnlyDictionary<WeatherType, int>> successors = [];

        foreach (KeyValuePair<string, Dictionary<string, int>> entry in Next)
        {
            WeatherType weather = ParseWeather(entry.Key);
            Dictionary<WeatherType, int> weights = [];

            foreach (KeyValuePair<string, int> successor in entry.Value ?? [])
                weights[ParseWeather(successor.Key)] = successor.Value;

            successors[weather] = weights;
        }

        return new WeatherCycleSettings(MinimumDuration, MaximumDuration, new WeatherPattern(successors));
    }

    private static WeatherType ParseWeather(string name)
    {
        return WeatherTypeNames.TryParse(name, out WeatherType weather)
            ? weather
            : throw new ArgumentException($"Unknown weather '{name}' in the cycle.", nameof(Next));
    }
}
