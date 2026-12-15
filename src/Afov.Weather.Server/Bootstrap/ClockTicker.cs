using System;
using System.Threading.Tasks;

using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Common;

using CitizenFX.Core;
using CitizenFX.Core.Native;

namespace Afov.Weather.Server.Bootstrap;

internal sealed class ClockTicker
{
    private const int IntervalMilliseconds = 1000;

    private readonly WorldClock _clock;
    private readonly ILogger _logger;
    private long _lastTickTime;
    private int _lastLoggedHour;


    public ClockTicker(WorldClock clock, ILogger logger)
    {
        _clock = clock ?? throw new ArgumentNullException(nameof(clock));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _lastTickTime = API.GetGameTimer();
        _lastLoggedHour = clock.Now.Hour;
    }

    public async Task OnTickAsync()
    {
        await BaseScript.Delay(IntervalMilliseconds);

        long now = API.GetGameTimer();
        TimeSpan elapsed = TimeSpan.FromMilliseconds(Math.Max(0L, now - _lastTickTime));
        _lastTickTime = now;

        GameTime time = _clock.Advance(elapsed);

        if (time.Hour != _lastLoggedHour)
        {
            _lastLoggedHour = time.Hour;
            _logger.Info($"Game time: {time}");
        }
    }
}
