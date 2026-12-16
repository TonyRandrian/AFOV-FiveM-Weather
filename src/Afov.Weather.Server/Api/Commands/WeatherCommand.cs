using System;
using System.Collections.Generic;
using System.Linq;

using Afov.Weather.Core.Common;
using Afov.Weather.Core.Weather;
using Afov.Weather.Server.Api.Publishers;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Api.Commands;

internal sealed class WeatherCommand
{
    private const string Name = "weather";
    private const int ConsoleSource = 0;

    private readonly WorldWeather _weather;
    private readonly WeatherPublisher _publisher;
    private readonly PlayerList _players;
    private readonly ILogger _logger;


    public WeatherCommand(WorldWeather weather, WeatherPublisher publisher, PlayerList players, ILogger logger)
    {
        _weather = weather ?? throw new ArgumentNullException(nameof(weather));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        _players = players ?? throw new ArgumentNullException(nameof(players));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public void Register()
    {
        API.RegisterCommand(Name, new Action<int, List<object>, string>(OnCommand), true);
    }

    private void OnCommand(int source, List<object> args, string rawCommand)
    {
        if (args.Count != 1 || !WeatherTypeNames.TryParse(args[0]?.ToString(), out WeatherType weather))
        {
            string names = string.Join(", ", WeatherTypeNames.All.Select(WeatherTypeNames.ToGameName));
            Reply(source, $"Usage: /{Name} <weather>. Weathers: {names}");
            return;
        }
         
        WeatherState state = _weather.ChangeTo(weather);
        _publisher.Publish(_weather);

        string change = state.IsSteady
            ? $"Weather is now {state}"
            : $"Weather changing to {WeatherTypeNames.ToGameName(state.To)} in {_weather.RemainingTransitionTime:mm\\:ss}";

        string author = source == ConsoleSource ? "the console" : $"player #{source}";
        _logger.Info($"{change} (by {author}).");

        if (source != ConsoleSource)
            Reply(source, $"{change}.");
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
