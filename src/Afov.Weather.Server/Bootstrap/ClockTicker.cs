using System;
using System.Threading.Tasks;

using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Common;
using Afov.Weather.Server.Api.Publishers;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Bootstrap;

internal sealed class ClockTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly WorldClock _clock;
    private readonly ClockPublisher _publisher;
    private long _lastTickTime;


    public ClockTicker(WorldClock clock, ClockPublisher publisher)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _publisher = publisher ?? throw new ArgumentNullException(nameof(publisher));
        _lastTickTime = API.GetGameTimer();
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        TimeSpan elapsed = TimeSpan.FromMilliseconds(Math.Max(0L, now - _lastTickTime));
        _lastTickTime = now;

        GameTime time = _clock.Advance(elapsed);
        _publisher.Publish(time);
    }
}
