using System;

using Afov.Weather.Client.Actuators;
using Afov.Weather.Contracts.Contracts;
using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Api;

internal sealed class ClockStateListener
{
    private readonly ClockActuator _actuator;
    private bool _synced;


    public ClockStateListener(ClockActuator actuator)
    {
        _actuator = actuator ?? throw new ArgumentNullException(nameof(actuator));
    }

    public void Start(StateBag globalState)
    {
        object? current = globalState.Get(WeatherStateKeys.Time);
        Apply(current);

        API.AddStateBagChangeHandler(WeatherStateKeys.Time, "global",
            new Action<string, string, object, int, bool>((_, _, value, _, _) => Apply(value)));
    }

    private void Apply(object? value)
    {
        ClockStateDto? state = ClockStateDto.FromState(value);

        if (state is null)
            return;

        _actuator.Apply(state);

        if (!_synced)
        {
            _synced = true;
            Debug.WriteLine($"[Weather] Clock synced with the server: {state.Hour:00}:{state.Minute:00}");
        }
    }
}
