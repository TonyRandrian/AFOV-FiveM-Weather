using System;
using System.Collections.Generic;
using System.Globalization;

namespace Afov.Weather.Contracts.Dtos;

public sealed class WeatherStateDto
{
    public string From { get; }
    public string To { get; }
    public float Progress { get; }


    public WeatherStateDto(string from, string to, float progress)
    {
        From = from;
        To = to;
        Progress = progress;
    }

    public Dictionary<string, object> ToState()
    {
        return new Dictionary<string, object>
        {
            [nameof(From)] = From,
            [nameof(To)] = To,
            [nameof(Progress)] = Progress,
        };
    }

    public static WeatherStateDto? FromState(object? state)
    {
        if (state is not IDictionary<string, object> fields)
            return null;

        if (!TryReadText(fields, nameof(From), out string from)
            || !TryReadText(fields, nameof(To), out string to)
            || !TryReadFloat(fields, nameof(Progress), out float progress))
            return null;

        return new WeatherStateDto(from, to, progress);
    }

    private static bool TryReadText(IDictionary<string, object> fields, string name, out string value)
    {
        if (fields.TryGetValue(name, out object? raw) && raw is string text && text.Length > 0)
        {
            value = text;
            return true;
        }

        value = string.Empty;
        return false;
    }

    private static bool TryReadFloat(IDictionary<string, object> fields, string name, out float value)
    {
        if (fields.TryGetValue(name, out object? raw) && raw is IConvertible)
        {
            value = Convert.ToSingle(raw, CultureInfo.InvariantCulture);
            return true;
        }

        value = 0f;
        return false;
    }
}
