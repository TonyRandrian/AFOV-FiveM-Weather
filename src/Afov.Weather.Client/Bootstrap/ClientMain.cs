using Afov.Weather.Client.Actuators;
using Afov.Weather.Client.Api;

using CitizenFX.Core;

namespace Afov.Weather.Client.Bootstrap;

public sealed class ClientMain : BaseScript
{
    public ClientMain()
    {
        new ClockStateListener(new ClockActuator()).Start(GlobalState);
        new WeatherStateListener(new WeatherActuator()).Start(GlobalState);

        Debug.WriteLine("[Weather] Client started");
    }
}
