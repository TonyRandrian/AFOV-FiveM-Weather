using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Actuators;

internal sealed class WeatherActuator
{

    public void Apply(WeatherStateDto state)
    {
        API.ClearOverrideWeather();
        API.ClearWeatherTypePersist();
        API.SetWeatherTypePersist(state.To);
        API.SetWeatherTypeNow(state.To);
        API.SetWeatherTypeNowPersist(state.To);
    }
}
