namespace Afov.Weather.Core.Weather;

public sealed class WorldWeather
{
    public WeatherState Current { get; private set; }


    public WorldWeather(WeatherType start)
    {
        Current = WeatherState.Steady(start);
    }

    public WeatherState ChangeTo(WeatherType weather)
    {
        Current = WeatherState.Steady(weather);
        return Current;
    }
}
