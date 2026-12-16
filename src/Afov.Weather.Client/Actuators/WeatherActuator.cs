using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Actuators;

internal sealed class WeatherActuator
{
    private WeatherStateDto? _state;


    public void Apply(WeatherStateDto state)
    {
        bool sameTransition = _state is not null && !_state.IsSteady && !state.IsSteady
            && _state.From == state.From && _state.To == state.To;

        _state = state;

        /// The server republishes the progress of a running transition for the players who join
        /// meanwhile: GTA is already animating it here, do not restart it.
        if (sameTransition)
            return;

        ApplyNow(state.To);
    }

    public void Reapply()
    {
        if (_state is not null)
            ApplyNow(_state);
    }

    private void ApplyNow(WeatherStateDto state)
    {
        API.ClearOverrideWeather();
        API.ClearWeatherTypePersist();

        if (state.IsSteady)
        {
            API.SetWeatherTypePersist(state.To);
            API.SetWeatherTypeNow(state.To);
            API.SetWeatherTypeNowPersist(state.To);
            Debug.WriteLine($"[Weather] Weather: {state.To}");
            return;
        }

        API.SetWeatherTypeNow(state.From);
        API.SetWeatherTypeOvertimePersist(state.To, state.RemainingSeconds);
        Debug.WriteLine($"[Weather] Weather: {state.From} -> {state.To} in {state.RemainingSeconds:0}s");
    }
}
