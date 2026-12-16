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
        ClockSettings settings = new(TimeSpan.FromMinutes(dayMinutes), GameTime.At(8));

        Assert.Equal(expectedScale, settings.TimeScale);
    }

    [Fact]
    public void Matches_the_gta_default_of_two_seconds_per_game_minute()
    {
        ClockSettings settings = new(TimeSpan.FromMinutes(48), GameTime.At(8));

        Assert.Equal(TimeSpan.FromSeconds(2), settings.RealTimePerGameMinute);
        Assert.Equal(TimeSpan.FromMinutes(1), settings.ToGameTime(TimeSpan.FromSeconds(2)));
    }

    [Fact]
    public void Converts_real_time_into_game_time()
    {
        ClockSettings settings = new(TimeSpan.FromHours(2), GameTime.At(8));

        Assert.Equal(TimeSpan.FromSeconds(5), settings.RealTimePerGameMinute);
        Assert.Equal(TimeSpan.FromHours(2), settings.ToGameTime(TimeSpan.FromMinutes(10)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-60)]
    [InlineData(59)]
    public void Rejects_a_day_shorter_than_one_minute(int seconds)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ClockSettings(TimeSpan.FromSeconds(seconds), GameTime.At(8)));
    }

    [Theory]
    [InlineData(1441)]
    [InlineData(24 * 24 * 60)]
    public void Rejects_a_day_longer_than_a_real_day(int minutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new ClockSettings(TimeSpan.FromMinutes(minutes), GameTime.At(8)));
    }

    [Fact]
    public void Accepts_a_game_day_as_long_as_a_real_day()
    {
        Assert.Equal(TimeSpan.FromDays(1), new ClockSettings(TimeSpan.FromDays(1), GameTime.At(8)).DayDuration);
    }

    [Fact]
    public void Rejects_a_negative_elapsed_time()
    {
        ClockSettings settings = new(TimeSpan.FromHours(2), GameTime.At(8));

        Assert.Throws<ArgumentOutOfRangeException>(() => settings.ToGameTime(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void Keeps_the_start_time()
    {
        ClockSettings settings = new(TimeSpan.FromHours(2), GameTime.At(6, 30));

        Assert.Equal(GameTime.At(6, 30), settings.StartTime);
    }
}