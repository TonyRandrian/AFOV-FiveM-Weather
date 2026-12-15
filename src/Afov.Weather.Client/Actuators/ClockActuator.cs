using Afov.Weather.Contracts.Dtos;

using CitizenFX.Core.Native;

namespace Afov.Weather.Client.Actuators;

internal sealed class ClockActuator
{

    public void Apply(ClockStateDto state)
    {
        API.NetworkOverrideClockMillisecondsPerGameMinute(state.MillisecondsPerGameMinute);
        API.NetworkOverrideClockTime(state.Hour, state.Minute, state.Second);
    }
}
