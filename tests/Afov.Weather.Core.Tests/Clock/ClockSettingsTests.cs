using Afov.Weather.Core.Clock;

namespace Afov.Weather.Core.Tests.Clock;

public class ClockSettingsTests
{

    [Theory]
    [InlineData(48, 30)]
    [InlineData(120, 12)]
    [InlineData(1440, 1)]
    public void Computes_how_much_faster_than_real_time_the_game_runs(int dayMinutes, double expectedScale)
    {
        ClockSettings settings = new(TimeSpan.FromMinutes(dayMinutes), GameTime.FromTimeOfDay(TimeSpan.FromMinutes(0)));

        Assert.Equal(expectedScale, settings.TimeScale);
    }

    [Fact]
    public void Matches_the_gta_default_of_two_seconds_per_game_minute()
    {
        ClockSettings settings = new(TimeSpan.FromMinutes(48), GameTime.FromTimeOfDay(TimeSpan.FromMinutes(0)));

        Assert.Equal(TimeSpan.FromSeconds(2), settings.RealTimePerGameMinute);
        Assert.Equal(TimeSpan.FromMinutes(1), settings.ToGameTime(TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public void Converts_real_time_into_game_time()
    {
        ClockSettings settings = new(TimeSpan.FromHours(2), GameTime.FromTimeOfDay(TimeSpan.FromMinutes(0)));

        Assert.Equal(TimeSpan.FromSeconds(5), settings.RealTimePerGameMinute);
        Assert.Equal(TimeSpan.FromHours(2), settings.ToGameTime(TimeSpan.FromMinutes(10)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-60)]
    [InlineData(59)]
    public void Rejects_a_day_shorter_than_one_minute(int seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ClockSettings(TimeSpan.FromSeconds(seconds), GameTime.FromTimeOfDay(TimeSpan.FromMinutes(0))));
    }

    [Fact]
    public void Rejects_a_negative_elapsed_time()
    {
        ClockSettings settings = new(TimeSpan.FromHours(2), GameTime.FromTimeOfDay(TimeSpan.FromMinutes(0)));

        Assert.Throws<ArgumentOutOfRangeException>(() => settings.ToGameTime(TimeSpan.FromSeconds(-1)));
    }
}