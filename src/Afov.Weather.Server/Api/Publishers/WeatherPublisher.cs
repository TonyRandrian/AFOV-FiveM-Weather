using System;

using Afov.Weather.Contracts.Contracts;
using Afov.Weather.Contracts.Dtos;
using Afov.Weather.Core.Weather;

using CitizenFX.Core;

namespace Afov.Weather.Server.Api.Publishers;

internal sealed class WeatherPublisher
{
    private readonly StateBag _globalState;


    public WeatherPublisher(StateBag globalState)
    {
        _globalState = globalState ?? throw new ArgumentNullException(nameof(globalState));
    }

    public void Publish(WeatherState weather)
    {
        WeatherStateDto state = new(
            WeatherTypeNames.ToGameName(weather.From),
            WeatherTypeNames.ToGameName(weather.To),
            weather.Progress);

        _globalState.Set(WeatherStateKeys.Weather, state.ToState(), true);
    }
}
