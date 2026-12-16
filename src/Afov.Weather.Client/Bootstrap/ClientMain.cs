using System;

using Afov.Weather.Client.Actuators;
using Afov.Weather.Client.Api;

using CitizenFX.Core;

namespace Afov.Weather.Client.Bootstrap;

public sealed class ClientMain : BaseScript
{
    private readonly ClockActuator _clockActuator = new();
    private readonly WeatherActuator _weatherActuator = new();


    public ClientMain()
    {
        new ClockStateListener(_clockActuator).Start(GlobalState);
        new WeatherStateListener(_weatherActuator).Start(GlobalState);

        EventHandlers["playerSpawned"] += new Action(OnPlayerSpawned);

        Debug.WriteLine("[Weather] Client started");
    }

    private void OnPlayerSpawned()
    {
        _weatherActuator.Reapply();
    }
}
