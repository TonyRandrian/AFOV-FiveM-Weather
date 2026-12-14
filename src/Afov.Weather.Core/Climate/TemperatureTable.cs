using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Climate;

public sealed class TemperatureTable
{
    private readonly Dictionary<WeatherType, TemperatureEntry[]> _entriesByWeather;

    public int Count { get; }


    public TemperatureTable(IEnumerable<TemperatureEntry> entries)
    {
        Guard.NotNull(entries, nameof(entries));

        _entriesByWeather = entries
            .Select(entry => Guard.NotNull(entry, nameof(entries)))
            .GroupBy(entry => entry.Weather)
            .ToDictionary(group => group.Key, group => group.OrderBy(entry => entry.Hours.FromHour).ToArray());

        foreach (WeatherType weather in WeatherTypeNames.All)
            EnsureWholeDayCovered(weather);

        Count = _entriesByWeather.Values.Sum(weatherEntries => weatherEntries.Length);
    }

    public float CelsiusAt(WeatherType weather, int hour)
    {
        if (hour < 0 || hour >= HourRange.HoursPerDay)
            throw new ArgumentOutOfRangeException(nameof(hour), hour, "Hour must be between 0 and 23");

        if (!_entriesByWeather.TryGetValue(weather, out TemperatureEntry[]? weatherEntries)
            || weatherEntries is null)
            throw new ArgumentOutOfRangeException(nameof(weather), weather, "Unknown weather type.");

        foreach (TemperatureEntry entry in weatherEntries)
        {
            if (entry.Hours.Contains(hour))
                return entry.Celsius;
        }

        throw new InvalidOperationException($"No temperature for {WeatherTypeNames.ToGameName(weather)} at {hour}h");
    }

    private void EnsureWholeDayCovered(WeatherType weather)
    {
        string name = WeatherTypeNames.ToGameName(weather);

        if (!_entriesByWeather.TryGetValue(weather, out TemperatureEntry[]? weatherEntries)
            || weatherEntries is null)
            throw new ArgumentException($"Weather '{name}' has no temperature entry.");

        int expectedFromHour = 0;

        foreach (TemperatureEntry entry in weatherEntries)
        {
            if (entry.Hours.FromHour < expectedFromHour)
                throw new ArgumentException($"Weather '{name}': {entry.Hours} overlaps the previous range.");

            if (entry.Hours.FromHour > expectedFromHour)
                throw new ArgumentException($"Weather '{name}': no temperature between {expectedFromHour}h and {entry.Hours.FromHour}h.");

            expectedFromHour = entry.Hours.ToHour;
        }

        if (expectedFromHour != HourRange.HoursPerDay)
            throw new ArgumentException($"Weather '{name}': no temperature between {expectedFromHour}h and {HourRange.HoursPerDay}h");
    }
}
