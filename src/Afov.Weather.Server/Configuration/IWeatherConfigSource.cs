namespace Afov.Weather.Server.Configuration;

public interface IWeatherConfigSource
{
    WeatherConfig Load();
}
