using Afov.Weather.Core.Tests.Fakes;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WorldWeatherTests
{
    private static readonly TimeSpan OneMinute = TimeSpan.FromMinutes(1);


    [Fact]
    public void Starts_with_a_steady_weather()
    {
        WorldWeather weather = Create(WeatherType.Clear);

        Assert.Equal(WeatherState.Steady(WeatherType.Clear), weather.Current);
        Assert.Equal(TimeSpan.Zero, weather.RemainingTransitionTime);
    }

    [Fact]
    public void A_change_starts_a_transition()
    {
        WorldWeather weather = Create(WeatherType.Clear);

        WeatherState state = weather.ChangeTo(WeatherType.Rain);

        Assert.Equal(new WeatherState(WeatherType.Clear, WeatherType.Rain, 0f), state);
        Assert.Equal(OneMinute, weather.RemainingTransitionTime);
    }

    [Fact]
    public void The_transition_progresses_with_real_time_and_ends_steady()
    {
        WorldWeather weather = Create(WeatherType.Clear);
        weather.ChangeTo(WeatherType.Rain);

        WeatherState quarter = weather.Advance(TimeSpan.FromSeconds(15));
        Assert.Equal(0.25f, quarter.Progress, 3);
        Assert.Equal(TimeSpan.FromSeconds(45), weather.RemainingTransitionTime);

        WeatherState end = weather.Advance(TimeSpan.FromSeconds(50));
        Assert.Equal(WeatherState.Steady(WeatherType.Rain), end);
        Assert.Equal(TimeSpan.Zero, weather.RemainingTransitionTime);
    }

    [Fact]
    public void Changing_to_the_current_target_does_nothing()
    {
        WorldWeather weather = Create(WeatherType.Clear);
        weather.ChangeTo(WeatherType.Rain);
        weather.Advance(TimeSpan.FromSeconds(30));

        Assert.Equal(0.5f, weather.ChangeTo(WeatherType.Rain).Progress, 3);
    }

    [Theory]
    [InlineData(10, WeatherType.Clear)]
    [InlineData(40, WeatherType.Rain)]
    public void A_change_during_a_transition_starts_from_the_most_visible_weather(int seconds, WeatherType expectedFrom)
    {
        WorldWeather weather = Create(WeatherType.Clear);
        weather.ChangeTo(WeatherType.Rain);
        weather.Advance(TimeSpan.FromSeconds(seconds));

        Assert.Equal(new WeatherState(expectedFrom, WeatherType.Thunder, 0f), weather.ChangeTo(WeatherType.Thunder));
    }

    [Fact]
    public void Going_back_to_the_most_visible_weather_is_instant()
    {
        WorldWeather weather = Create(WeatherType.Clear);
        weather.ChangeTo(WeatherType.Rain);
        weather.Advance(TimeSpan.FromSeconds(10));

        Assert.Equal(WeatherState.Steady(WeatherType.Clear), weather.ChangeTo(WeatherType.Clear));
    }

    [Fact]
    public void A_zero_duration_makes_changes_instant()
    {
        WorldWeather weather = Create(WeatherType.Clear, TimeSpan.Zero);

        Assert.Equal(WeatherState.Steady(WeatherType.Rain), weather.ChangeTo(WeatherType.Rain));
    }

    [Fact]
    public void The_cycle_changes_the_weather_once_it_has_held_long_enough()
    {
        // Hold 10 minutes exactly (min = max), then CLEAR -> RAIN
        WorldWeather weather = Create(WeatherType.Clear);

        Assert.Equal(WeatherState.Steady(WeatherType.Clear), weather.Advance(TimeSpan.FromMinutes(9)));
        Assert.Equal(new WeatherState(WeatherType.Clear, WeatherType.Rain, 0f), weather.Advance(TimeSpan.FromMinutes(1)));
    }

    [Fact]
    public void The_cycle_does_not_count_while_a_transition_runs()
    {
        WorldWeather weather = Create(WeatherType.Clear);
        weather.ChangeTo(WeatherType.Rain);

        weather.Advance(TimeSpan.FromMinutes(1));   // transition ends
        weather.Advance(TimeSpan.FromMinutes(9));   // RAIN held 9 minutes

        Assert.Equal(WeatherState.Steady(WeatherType.Rain), weather.Current);
    }

    [Fact]
    public void An_admin_change_holds_for_a_whole_duration()
    {
        WorldWeather weather = Create(WeatherType.Clear, TimeSpan.Zero);
        weather.Advance(TimeSpan.FromMinutes(9));

        weather.ChangeTo(WeatherType.Rain);
        weather.Advance(TimeSpan.FromMinutes(9));

        Assert.Equal(WeatherState.Steady(WeatherType.Rain), weather.Current);
    }

    [Fact]
    public void Rejects_a_negative_elapsed_time()
    {
        WorldWeather weather = Create(WeatherType.Clear);

        Assert.Throws<ArgumentOutOfRangeException>(() => weather.Advance(TimeSpan.FromSeconds(-1)));
    }

    private static WorldWeather Create(WeatherType start, TimeSpan? transitionDuration = null)
    {
        WeatherSettings settings = new(start, transitionDuration ?? OneMinute, WeatherCycleTests.Settings(10, 10));
        return new WorldWeather(settings, new FakeRandom(0.0));
    }
}