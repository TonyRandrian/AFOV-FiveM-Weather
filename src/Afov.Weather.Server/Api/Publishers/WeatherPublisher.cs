using System;

using Afov.Weather.Contracts.Contracts;
using Afov.Weather.Contracts.Dtos;
using Afov.Weather.Core.Weather;

using CitizenFX.Core;

namespace Afov.Weather.Server.Api.Publishers;

internal sealed class WeatherPublisher
{
    private const float ProgressStep = 0.05f;

    private readonly StateBag _globalState;
    private WeatherState? _lastPublished;


    public WeatherPublisher(StateBag globalState)
    {
        _globalState = globalState ?? throw new ArgumentNullException(nameof(globalState));
    }

    public void Publish(WorldWeather weather)
    {
        WeatherState state = weather.Current;

        if (!HasChangedEnough(state))
            return;

        _lastPublished = state;

        WeatherStateDto dto = new(
            WeatherTypeNames.ToGameName(state.From),
            WeatherTypeNames.ToGameName(state.To),
            state.Progress,
            (float)weather.RemainingTransitionTime.TotalSeconds);

        _globalState.Set(WeatherStateKeys.Weather, dto.ToState(), true);
    }

    private bool HasChangedEnough(WeatherState state)
    {
        if (_lastPublished is not WeatherState last)
            return true;

        return last.From != state.From
            || last.To != state.To
            || last.IsSteady != state.IsSteady
            || state.Progress - last.Progress >= ProgressStep;
    }
}
