using System;
using System.Collections.Generic;

using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Api.Commands;

internal sealed class WeatherInfoCommand
{
    private const string Name = "weatherinfo";
    private const int ConsoleSource = 0;

    private readonly WorldClock _clock;
    private readonly WorldWeather _weather;
    private readonly TemperatureTable _temperatures;
    private readonly PlayerList _players;
    private readonly ILogger _logger;


    public WeatherInfoCommand(
        WorldClock clock,
        WorldWeather weather,
        TemperatureTable temperatures,
        PlayerList players,
        ILogger logger
        )
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _weather = weather ?? throw new ArgumentNullException(nameof(weather));
        _temperatures = temperatures ?? throw new ArgumentNullException(nameof(temperatures));
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));

    }

    public void Register()
    {
        API.RegisterCommand(Name, new Action<int, List<object>, string>(OnCommand), true);
    }

    private void OnCommand(int source, List<object> args, string rawCommand)
    {
        float celsius = _temperatures.CelsiusAt(_weather.Current, _clock.Now);

        Reply(source, $"{_clock.Now} | {_weather.Current} | {celsius:0.0} °C");
    }

    private void Reply(int source, string message)
    {
        if (source == ConsoleSource)
        {
            _logger.Info(message);
            return;
        }

        _players[source].TriggerEvent("chat:addMessage", new { args = new[] { "Weather", message } });
    }
}
