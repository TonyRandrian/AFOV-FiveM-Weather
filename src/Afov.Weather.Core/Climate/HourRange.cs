using System;

namespace Afov.Weather.Core.Climate;

public readonly struct HourRange
{
    public const int HoursPerDay = 24;

    public int FromHour { get; }
    public int ToHour { get; }


    public HourRange(int fromHour, int toHour)
    {
        if (fromHour < 0 || fromHour >= HoursPerDay)
            throw new ArgumentOutOfRangeException(nameof(fromHour), fromHour, "From hour must be between 0 and 23.");

        if (toHour <= fromHour || toHour > HoursPerDay)
            throw new ArgumentOutOfRangeException(
                nameof(toHour), toHour, $"To hour must be greater than {fromHour} and at most {HoursPerDay}");

        FromHour = fromHour;
        ToHour = toHour;
    }

    public bool Contains(int hour)
    {
        return hour >= FromHour && hour < ToHour;
    }

    public override string ToString()
    {
        return $"[{FromHour:00}h - {ToHour:00}h[";
    }
}
