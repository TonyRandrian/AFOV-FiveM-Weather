using System;

using Afov.Weather.Core.Common;

namespace Afov.Weather.Core.Clock;

public sealed class WorldClock
{
    private readonly ClockSettings _settings;

    public GameTime Now { get; private set; }


    public WorldClock(ClockSettings settings, GameTime start)
    {
        _settings = Guard.NotNull(settings, nameof(settings));
        Now = start;
    }

    public GameTime Advance(TimeSpan realElapsed)
    {
        Now = Now.Add(_settings.ToGameTime(realElapsed));

        return Now;
    }
}
