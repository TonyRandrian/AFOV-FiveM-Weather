using System;

using Afov.Weather.Core.Common;

namespace Afov.Weather.Core.Weather;

public sealed class WeatherCycle
{
    private readonly WeatherCycleSettings _settings;
    private readonly IRandom _random;
    private TimeSpan _holdDuration;
    private TimeSpan _held;


    public WeatherCycle(WeatherCycleSettings settings, IRandom random)
    {
        _settings = Guard.NotNull(settings, nameof(settings));
        _random = Guard.NotNull(random, nameof(random));

        Restart();
    }

    public void Restart()
    {
        _held = TimeSpan.Zero;

        TimeSpan range = _settings.MaximumDuration - _settings.MinimumDuration;
        _holdDuration = _settings.MinimumDuration + TimeSpan.FromTicks((long)(range.Ticks * _random.NextDouble()));
    }

    public bool TryPickNext(WeatherType current, TimeSpan realElapsed, out WeatherType next)
    {
        _held += realElapsed;
        next = current;

        if (_held < _holdDuration)
            return false;

        return _settings.Pattern.TryPickNext(current, _random.NextDouble(), out next);
    }
}
