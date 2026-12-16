using System;
using System.Threading.Tasks;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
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


    public WorldTicker(
        WorldClock clock,
        WorldWeather weather,
        TemperatureTable temperatures,
        ClockPublisher clockPublisher,
        WeatherPublisher weatherPublisher,
        AmbientTemperaturePublisher temperaturePublisher)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _weather = weather ?? throw new ArgumentNullException(nameof(weather));
        _temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
        _clockPublisher = clockPublisher ?? throw new ArgumentNullException(nameof(clockPublisher));
        _weatherPublisher = weatherPublisher ?? throw new ArgumentNullException(nameof(weatherPublisher));
        _temperaturePublisher = temperaturePublisher ?? throw new ArgumentNullException(nameof(temperaturePublisher));
        _lastTickTime = API.GetGameTimer();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        TimeSpan elapsed = TimeSpan.FromMilliseconds(Math.Max(0L, now - _lastTickTime));
        _lastTickTime = now;

        GameTime time = _clock.Advance(elapsed);
        WeatherState weather = _weather.Advance(elapsed);

        _clockPublisher.Publish(_clock.Advance(elapsed));
        _weatherPublisher.Publish(_weather);
        _temperaturePublisher.Publish(_temperatures.CelsiusAt(weather, time));
    }
}
