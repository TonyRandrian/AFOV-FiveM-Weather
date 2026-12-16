using System;

using Afov.Weather.Contracts.Contracts;

using CitizenFX.Core;

namespace Afov.Weather.Server.Api.Publishers;

internal sealed class AmbientTemperaturePublisher
{
    private readonly StateBag _globalState;
    private float? _lastPublished;


    public AmbientTemperaturePublisher(StateBag globalState)
    {
        _globalState = globalState ?? throw new ArgumentNullException(nameof(globalState));
    }

    public void Publish(float celsius)
    {
        float rounded = (float)Math.Round(celsius, 1);

        if (rounded == _lastPublished)
            return;

        _lastPublished = rounded;
        _globalState.Set(WeatherStateKeys.AmbientTemperature, rounded, true);
    }
}
