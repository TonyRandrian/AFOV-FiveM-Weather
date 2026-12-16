using System;

using Afov.Weather.Core.Common;

namespace Afov.Weather.Core.Weather;

public sealed class WorldWeather
{
    private readonly TimeSpan _transitionDuration;
    private readonly WeatherCycle _cycle;
    private TimeSpan _transitionElapsed;

    public WeatherState Current { get; private set; }

    public TimeSpan RemainingTransitionTime =>
        Current.IsSteady ? TimeSpan.Zero : _transitionDuration - _transitionElapsed;


    public WorldWeather(WeatherSettings settings, IRandom random)
    {
        Guard.NotNull(settings, nameof(settings));

        _transitionDuration = settings.TransitionDuration;
        _cycle = new WeatherCycle(settings.Cycle, random);
        Current = WeatherState.Steady(settings.StartWeather);
    }

    public WeatherState ChangeTo(WeatherType target)
    {
        _cycle.Restart();

        if (target == Current.To)
            return Current;

        WeatherType from = Current.Progress < 0.5f ? Current.From : Current.To;
        _transitionElapsed = TimeSpan.Zero;

        Current = from == target || _transitionDuration == TimeSpan.Zero
            ? WeatherState.Steady(target)
            : new WeatherState(from, target, 0f);

        return Current;
    }

    public WeatherState Advance(TimeSpan realElapsed)
    {
        if (realElapsed < TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(realElapsed), realElapsed, "Elapsed time must not be negative");

        if (Current.IsSteady)
        {
            if (_cycle.TryPickNext(Current.To, realElapsed, out WeatherType next))
                ChangeTo(next);

            return Current;
        }

        _transitionElapsed += realElapsed;
        float progress = (float)((double)_transitionElapsed.Ticks / _transitionDuration.Ticks);

        Current = progress >= 1f
            ? WeatherState.Steady(Current.To)
            : new WeatherState(Current.From, Current.To, progress);

        return Current;
    }
}
