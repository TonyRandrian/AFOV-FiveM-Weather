using System;

using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;
using Afov.Weather.Server.Api.Commands;
using Afov.Weather.Server.Api.Publishers;
using Afov.Weather.Server.Common;
using Afov.Weather.Server.Configuration;
using Afov.Weather.Server.Configuration.Sources;
using Afov.Weather.Server.Logging;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Bootstrap;

public sealed class ServerMain : BaseScript
{
    private readonly ILogger _logger = new CitizenFxLogger();


    public ServerMain()
    {
        try
        {
            Start();
        }
        catch (Exception exception)
        {
            _logger.Error("Startup failed, weather is disabled.", exception);
        }
    }

    private void Start()
    {
        string resourceName = API.GetCurrentResourceName();

        IWeatherConfigSource configSource =
            new JsonWeatherConfigSource(path => API.LoadResourceFile(resourceName, path));
        WeatherConfig config = configSource.Load();
        WorldClock clock = new(config.Clock, config.Clock.StartTime);

        ClockPublisher clockPublisher = new(GlobalState, config.Clock);
        clockPublisher.Publish(clock.Now);

        WorldWeather weather = new(config.Weather, new SystemRandom());
        WeatherPublisher weatherPublisher = new(GlobalState);
        weatherPublisher.Publish(weather);
        new WeatherCommand(weather, weatherPublisher, Players, _logger).Register();

        float celsius = config.Temperatures.CelsiusAt(weather.Current, clock.Now);
        AmbientTemperaturePublisher temperaturePublisher = new(GlobalState);
        temperaturePublisher.Publish(celsius);
        new WeatherInfoCommand(clock, weather, config.Temperatures, Players, _logger).Register();


        Tick += new WorldTicker(
            clock, weather, config.Temperatures, clockPublisher, weatherPublisher, temperaturePublisher, _logger).OnTickAsync;

        _logger.Info(
            $"Started at {clock.Now} with {weather.Current} ({celsius:0.0} °C): a game day lasts {config.Clock.DayDuration} (x{config.Clock.TimeScale:0.##}), "
            + $"{config.Temperatures.Count} temperature entries loaded.");
    }
}
