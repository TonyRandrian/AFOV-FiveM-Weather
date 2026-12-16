using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Weather.Core.Clock;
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

    public float CelsiusAt(WeatherState weather, GameTime time)
    {
        if (weather.IsSteady)
            return CelsiusAt(weather.To, time);

        float from = CelsiusAt(weather.From, time);
        float to = CelsiusAt(weather.To, time);

        return from + (to - from) * weather.Progress;
    }

    private float CelsiusAt(WeatherType weather, GameTime time)
    {
        if (!_entriesByWeather.TryGetValue(weather, out TemperatureEntry[]? weatherEntries) || weatherEntries is null)
            throw new ArgumentOutOfRangeException(nameof(weather), weather, "Unknown weather type");

        double hour = time.TimeOfDay.TotalHours;

        int next = 0;
        while (next < weatherEntries.Length && Middle(weatherEntries[next]) <= hour)
            next++;

        TemperatureEntry before = weatherEntries[(next - 1 + weatherEntries.Length) % weatherEntries.Length];
        TemperatureEntry after = weatherEntries[next % weatherEntries.Length];

        double beforeMiddle = Middle(before);
        double afterMiddle = Middle(after);

        /// At 01:00AM the before middle is 21:00PM which is >, we substract 24hours to get -3
        if (beforeMiddle > hour)
            beforeMiddle -= HourRange.HoursPerDay;

        /// At 23:00AM the after middle is 03:00AM which is <, we add 24hours to get 27
        if (afterMiddle <= hour)
            afterMiddle += HourRange.HoursPerDay;

        double ratio = (hour - beforeMiddle) / (afterMiddle - beforeMiddle);
        return (float)(before.Celsius + (after.Celsius - before.Celsius) * ratio);
    }

    private static double Middle(TemperatureEntry entry)
    {
        return (entry.Hours.FromHour + entry.Hours.ToHour) / 2.0;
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
