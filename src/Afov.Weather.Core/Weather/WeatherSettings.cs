namespace Afov.Weather.Core.Weather;

public sealed class WeatherSettings
{
    public WeatherType StartWeather { get; }


    public WeatherSettings(WeatherType startWeather)
    {
        StartWeather = startWeather;
    }
}
