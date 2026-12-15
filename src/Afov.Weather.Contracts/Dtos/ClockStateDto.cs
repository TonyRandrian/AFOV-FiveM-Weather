using System;
using System.Collections.Generic;
using System.Globalization;

namespace Afov.Weather.Contracts.Dtos;

public sealed class ClockStateDto
{
    public int Hour { get; }
    public int Minute { get; }
    public int Second { get; }
    public int MillisecondsPerGameMinute { get; }


    public ClockStateDto(int hour, int minute, int second, int millisecondsPerGameMinute)
    {
        Hour = hour;
        Minute = minute;
        Second = second;
        MillisecondsPerGameMinute = millisecondsPerGameMinute;
    }

    public Dictionary<string, object> ToState()
    {
        return new Dictionary<string, object>
        {
            [nameof(Hour)] = Hour,
            [nameof(Minute)] = Minute,
            [nameof(Second)] = Second,
            [nameof(MillisecondsPerGameMinute)] = MillisecondsPerGameMinute,
        };
    }

    public static ClockStateDto? FromState(object? state)
    {
        if (state is not IDictionary<string, object> fields)
            return null;

        if (!TryReadInt(fields, nameof(Hour), out int hour)
            || !TryReadInt(fields, nameof(Minute), out int minute)
            || !TryReadInt(fields, nameof(Second), out int second)
            || !TryReadInt(fields, nameof(MillisecondsPerGameMinute), out int millisecondsPerGameMinute))
            return null;

        return new ClockStateDto(hour, minute, second, millisecondsPerGameMinute);
    }

    private static bool TryReadInt(IDictionary<string, object> fields, string name, out int value)
    {
        if (fields.TryGetValue(name, out object? raw) && raw is IConvertible)
        {
            value = Convert.ToInt32(raw, CultureInfo.InvariantCulture);
            return true;
        }

        value = 0;
        return false;
    }
}
