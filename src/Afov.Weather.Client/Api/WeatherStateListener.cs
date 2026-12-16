using System;

using Afov.Weather.Client.Actuators;
using Afov.Weather.Contracts.Contracts;
using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Api;

internal sealed class WeatherStateListener
{
    private readonly WeatherActuator _actuator;


    public WeatherStateListener(WeatherActuator actuator)
    {
        _actuator = actuator ?? throw new ArgumentNullException(nameof(actuator));
    }

    public void Start(StateBag globalState)
    {
        object? current = globalState.Get(WeatherStateKeys.Weather);
        Apply(current);

        API.AddStateBagChangeHandler(WeatherStateKeys.Weather, "global",
            new Action<string, string, object, int, bool>((_, _, value, _, _) => Apply(value)));
    }

    private void Apply(object? value)
    {
        WeatherStateDto? state = WeatherStateDto.FromState(value);

        if (state is null)
            return;

        _actuator.Apply(state);
        Debug.WriteLine($"[Weather] Weather applied: {state.To}");
    }
}
