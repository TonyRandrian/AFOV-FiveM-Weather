using System;

using Afov.Weather.Contracts.Contracts;
using Afov.Weather.Contracts.Dtos;
using Afov.Weather.Core.Clock;

using CitizenFX.Core;

namespace Afov.Weather.Server.Api.Publishers;

internal sealed class ClockPublisher
{
    private readonly StateBag _globalState;
    private readonly int _millisecondsPerGameMinute;
    private int _lastPublishedMinute = -1;


    public ClockPublisher(StateBag globalState, ClockSettings settings)
    {
        _globalState = globalState ?? throw new ArgumentNullException(nameof(globalState));

        if (settings is null)
            throw new ArgumentNullException(nameof(settings));

        _millisecondsPerGameMinute = (int)Math.Round(settings.RealTimePerGameMinute.TotalMilliseconds);
    }

    public void Publish(GameTime time)
    {
        int minuteOfDay = time.Hour * 60 + time.Minute;

        if (minuteOfDay == _lastPublishedMinute)
            return;

        _lastPublishedMinute = minuteOfDay;

        ClockStateDto state = new(time.Hour, time.Minute, time.Second, _millisecondsPerGameMinute);
        _globalState.Set(WeatherStateKeys.Time, state.ToState(), true);
    }
}
