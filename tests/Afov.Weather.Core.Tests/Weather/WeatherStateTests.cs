using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WeatherStateTests
{

    [Fact]
    public void A_steady_weather_goes_from_and_to_the_same_type()
    {
        WeatherState state = WeatherState.Steady(WeatherType.Rain);

        Assert.Equal(WeatherType.Rain, state.From);
        Assert.Equal(WeatherType.Rain, state.To);
        Assert.Equal(1f, state.Progress);
        Assert.True(state.IsSteady);
        Assert.Equal("RAIN", state.ToString());
    }

    [Fact]
    public void A_transition_in_progress_is_not_steady()
    {
        WeatherState state = new(WeatherType.Clear, WeatherType.Rain, 0.25f);

        Assert.False(state.IsSteady);
        Assert.Contains("CLEAR -> RAIN", state.ToString());
    }

    [Fact]
    public void A_finished_transition_is_steady()
    {
        Assert.True(new WeatherState(WeatherType.Clear, WeatherType.Rain, 1f).IsSteady);
    }

    [Fact]
    public void The_default_value_is_steady()
    {
        Assert.True(default(WeatherState).IsSteady);
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(1.1f)]
    [InlineData(float.NaN)]
    public void Rejects_a_progress_outside_zero_and_one(float progress)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WeatherState(WeatherType.Clear, WeatherType.Rain, progress));
    }
}