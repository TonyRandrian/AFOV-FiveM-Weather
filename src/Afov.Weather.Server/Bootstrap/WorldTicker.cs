using System;
using System.Threading.Tasks;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;
using Afov.Weather.Server.Api.Publishers;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Bootstrap;

internal sealed class WorldTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly WorldClock _clock;
    private readonly WorldWeather _weather;
    private readonly TemperatureTable _temperatures;
    private readonly ClockPublisher _clockPublisher;
    private readonly WeatherPublisher _weatherPublisher;
    private readonly AmbientTemperaturePublisher _temperaturePublisher;
    private long _lastTickTime;
    private readonly ILogger _logger;


    public WorldTicker(
        WorldClock clock,
        WorldWeather weather,
        TemperatureTable temperatures,
        ClockPublisher clockPublisher,
        WeatherPublisher weatherPublisher,
        AmbientTemperaturePublisher temperaturePublisher,
        ILogger logger)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _weather = weather ?? throw new ArgumentNullException(nameof(weather));
        _temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
        _clockPublisher = clockPublisher ?? throw new ArgumentNullException(nameof(clockPublisher));
        _weatherPublisher = weatherPublisher ?? throw new ArgumentNullException(nameof(weatherPublisher));
        _temperaturePublisher = temperaturePublisher ?? throw new ArgumentNullException(nameof(temperaturePublisher));
        _lastTickTime = API.GetGameTimer();
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        TimeSpan elapsed = TimeSpan.FromMilliseconds(Math.Max(0L, now - _lastTickTime));
        _lastTickTime = now;

        GameTime time = _clock.Advance(elapsed);
        WeatherType target = _weather.Current.To;
        WeatherState weather = _weather.Advance(elapsed);

        if (weather.To != target)
            _logger.Info($"Weather changing to {WeatherTypeNames.ToGameName(weather.To)} (cycle).");

        _clockPublisher.Publish(_clock.Advance(elapsed));
        _weatherPublisher.Publish(_weather);
        _temperaturePublisher.Publish(_temperatures.CelsiusAt(weather, time));
    }
}
