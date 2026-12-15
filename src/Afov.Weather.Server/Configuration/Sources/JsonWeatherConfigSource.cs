using System;
using System.Collections.Generic;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Weather;
using Afov.Weather.Server.Configuration.Json;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Sources;

public sealed class JsonWeatherConfigSource : IWeatherConfigSource
{
    private const string ClockFile = "config/clock.json";
    private const string TemperaturesFile = "config/temperatures.json";
    private const string WeatherFile = "config/weather.json";


    private static readonly JsonSerializerSettings Settings = new()
    {
        MissingMemberHandling = MissingMemberHandling.Error
    };

    private readonly Func<string, string?> _readFile;


    public JsonWeatherConfigSource(Func<string, string?> readFile)
    {
        _readFile = readFile ?? throw new ArgumentNullException(nameof(readFile));
    }

    public WeatherConfig Load()
    {
        ClockSettings clock = ReadObject<ClockJson, ClockSettings>(ClockFile, json => json.ToSettings());

        List<TemperatureEntry> entries = ReadEntries<TemperatureEntryJson, TemperatureEntry>(
            TemperaturesFile, json => json.ToEntry());
        TemperatureTable temperatures = Build(TemperaturesFile, () => new TemperatureTable(entries));
        WeatherSettings weather = ReadObject<WeatherJson, WeatherSettings>(WeatherFile, json => json.ToSettings());

        return new WeatherConfig(clock, temperatures, weather);
    }

    private TResult ReadObject<TJson, TResult>(string path, Func<TJson, TResult> convert)
    {
        TJson json = Deserialize<TJson>(path);
        return Build(path, () => convert(json));
    }

    private List<TResult> ReadEntries<TJson, TResult>(string path, Func<TJson, TResult> convert)
    {
        List<TJson> entries = Deserialize<List<TJson>>(path);
        List<TResult> results = [with(entries.Count)];

        for (int i = 0; i < entries.Count; i++)
        {
            TJson entry = entries[i];
            results.Add(Build($"{path}, entry #{i + 1}", () => convert(entry)));
        }

        return results;
    }

    private T Deserialize<T>(string path)
    {
        string? json = _readFile(path);

        if (string.IsNullOrWhiteSpace(json))
            throw new InvalidOperationException($"{path}: file is missing or empty");

        try
        {
            return JsonConvert.DeserializeObject<T>(json!, Settings)
                ?? throw new InvalidOperationException($"{path}: file contains null.");
        }
        catch (JsonException exception)
        {
            throw new InvalidOperationException($"{path}: {exception.Message}", exception);
        }
    }

    private static T Build<T>(string location, Func<T> create)
    {
        try
        {
            return create();
        }
        catch (ArgumentException exception)
        {
            throw new InvalidOperationException($"{location}: {exception.Message}", exception);
        }
    }
}
