using System;
using System.Collections.Generic;
using System.Globalization;

namespace Afov.Weather.Contracts.Dtos;

public sealed class WeatherStateDto
{
    public string From { get; }
    public string To { get; }
    public float Progress { get; }
    public float RemainingSeconds { get; }

    public bool IsSteady => From == To || Progress >= 1f;


    public WeatherStateDto(string from, string to, float progress, float remainingSeconds)
    {
        From = from;
        To = to;
        Progress = progress;
        RemainingSeconds = remainingSeconds;
    }

    public Dictionary<string, object> ToState()
    {
        return new Dictionary<string, object>
        {
            [nameof(From)] = From,
            [nameof(To)] = To,
            [nameof(Progress)] = Progress,
            [nameof(RemainingSeconds)] = RemainingSeconds,
        };
    }

    public static WeatherStateDto? FromState(object? state)
    {
        if (state is not IDictionary<string, object> fields)
            return null;

        if (!TryReadText(fields, nameof(From), out string from)
            || !TryReadText(fields, nameof(To), out string to)
            || !TryReadFloat(fields, nameof(Progress), out float progress)
            || !TryReadFloat(fields, nameof(RemainingSeconds), out float remainingSeconds))
            return null;

        return new WeatherStateDto(from, to, progress, remainingSeconds);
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
