using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Actuators;

internal sealed class WeatherActuator
{
    private string? _weather;


    public void Apply(WeatherStateDto state)
    {
        _weather = state.To;
        ApplyNow(state.To);
    }

    public void Reapply()
    {
        if (_weather is not null)
            ApplyNow(_weather);
    }

    private void ApplyNow(string weather)
    {
        API.ClearOverrideWeather();
        API.ClearWeatherTypePersist();
        API.SetWeatherTypePersist(weather);
        API.SetWeatherTypeNow(weather);
        API.SetWeatherTypeNowPersist(weather);
    }
}
