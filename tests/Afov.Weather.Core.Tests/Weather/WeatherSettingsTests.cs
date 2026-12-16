using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WeatherSettingsTests
{

    [Theory]
    [InlineData(0)]
    [InlineData(60)]
    [InlineData(3600)]
    public void Accepts_a_transition_between_zero_and_one_hour(int seconds)
    {
        WeatherSettings settings = new(WeatherType.Clear, TimeSpan.FromSeconds(seconds), WeatherCycleTests.Settings(10, 30));

        Assert.Equal(TimeSpan.FromSeconds(seconds), settings.TransitionDuration);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3601)]
    [InlineData(24 * 24 * 3600)]
    public void Rejects_a_transition_outside_zero_and_one_hour(int seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new WeatherSettings(WeatherType.Clear, TimeSpan.FromSeconds(seconds), WeatherCycleTests.Settings(10, 30)));
    }
}