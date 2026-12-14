using System;
using System.Collections.Generic;
using System.Linq;

namespace Afov.Weather.Core.Weather;

public static class WeatherTypeNames
{
    private static readonly Dictionary<WeatherType, string> GameNames = new()
    {
        [WeatherType.ExtraSunny] = "EXTRASUNNY",
        [WeatherType.Clear] = "CLEAR",
        [WeatherType.Clouds] = "CLOUDS",
        [WeatherType.Smog] = "SMOG",
        [WeatherType.Foggy] = "FOGGY",
        [WeatherType.Overcast] = "OVERCAST",
        [WeatherType.Rain] = "RAIN",
        [WeatherType.Thunder] = "THUNDER",
        [WeatherType.Clearing] = "CLEARING",
        [WeatherType.Neutral] = "NEUTRAL",
        [WeatherType.Snow] = "SNOW",
        [WeatherType.Blizzard] = "BLIZZARD",
        [WeatherType.SnowLight] = "SNOWLIGHT",
        [WeatherType.Xmas] = "XMAS",
        [WeatherType.Halloween] = "HALLOWEEN",
        [WeatherType.RainHalloween] = "RAIN_HALLOWEEN",
        [WeatherType.SnowHalloween] = "SNOW_HALLOWEEN"
    };

    private static readonly Dictionary<string, WeatherType> TypesByGameName =
        GameNames.ToDictionary(pair => pair.Value, pair => pair.Key, StringComparer.OrdinalIgnoreCase);

    public static IReadOnlyCollection<WeatherType> All => GameNames.Keys;

    public static string ToGameName(WeatherType weather)
    {
        return GameNames.TryGetValue(weather, out string? name) && name is not null
            ? name
            : throw new ArgumentOutOfRangeException(nameof(weather), weather, "Unknown weather type.");
    }

    public static bool TryParse(string? gameName, out WeatherType weather)
    {
        if (gameName is not null && TypesByGameName.TryGetValue(gameName.Trim(), out weather))
            return true;

        weather = default;
        return false;
    }
}
