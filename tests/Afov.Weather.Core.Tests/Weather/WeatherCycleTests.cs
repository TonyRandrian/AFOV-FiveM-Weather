using Afov.Weather.Core.Tests.Fakes;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WeatherCycleTests
{
    private static readonly WeatherPattern ClearThenRain = WeatherPatternTests.Pattern(
        (WeatherType.Clear, [(WeatherType.Rain, 1)]),
        (WeatherType.Rain, [(WeatherType.Clear, 1)]));


    [Fact]
    public void Holds_for_a_duration_drawn_between_the_minimum_and_the_maximum()
    {
        // 0.5 => hold for 10 + (30 - 10) * 0.5 = 20 minutes
        WeatherCycle cycle = new(Settings(10, 30), new FakeRandom(0.5, 0.0));

        Assert.False(cycle.TryPickNext(WeatherType.Clear, TimeSpan.FromMinutes(19), out _));
        Assert.True(cycle.TryPickNext(WeatherType.Clear, TimeSpan.FromMinutes(1), out WeatherType next));
        Assert.Equal(WeatherType.Rain, next);
    }

    [Fact]
    public void Restart_starts_a_whole_new_duration()
    {
        WeatherCycle cycle = new(Settings(10, 10), new FakeRandom(0.0));

        cycle.TryPickNext(WeatherType.Clear, TimeSpan.FromMinutes(9), out _);
        cycle.Restart();

        Assert.False(cycle.TryPickNext(WeatherType.Clear, TimeSpan.FromMinutes(9), out _));
    }

    [Fact]
    public void A_weather_without_successors_is_never_left()
    {
        WeatherCycle cycle = new(Settings(1, 1), new FakeRandom(0.0));

        Assert.False(cycle.TryPickNext(WeatherType.Xmas, TimeSpan.FromHours(5), out WeatherType next));
        Assert.Equal(WeatherType.Xmas, next);
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(20, 10)]
    [InlineData(10, 2 * 24 * 60)]
    public void Rejects_invalid_durations(int minimumMinutes, int maximumMinutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Settings(minimumMinutes, maximumMinutes));
    }

    internal static WeatherCycleSettings Settings(int minimumMinutes, int maximumMinutes, WeatherPattern? pattern = null)
    {
        return new WeatherCycleSettings(
            TimeSpan.FromMinutes(minimumMinutes), TimeSpan.FromMinutes(maximumMinutes), pattern ?? ClearThenRain);
    }
}