using Afov.Weather.Core.Clock;

namespace Afov.Weather.Core.Tests.Clock;

public class GameTimeTests
{

    [Fact]
    public void Exposes_its_components()
    {
        GameTime time = GameTime.At(14, 5, 9);

        Assert.Equal(14, time.Hour);
        Assert.Equal(5, time.Minute);
        Assert.Equal(9, time.Second);
        Assert.Equal("14:05:09", time.ToString());
    }

    [Fact]
    public void Defaults_to_midnight()
    {
        Assert.Equal("00:00:00", default(GameTime).ToString());
    }

    [Theory]
    [InlineData(-1, 0, 0)]
    [InlineData(24, 0, 0)]
    [InlineData(12, 60, 0)]
    [InlineData(12, 0, 60)]
    [InlineData(12, -1, 0)]
    public void Rejects_invalid_components(int hour, int minute, int second)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameTime.At(hour, minute, second));
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(24 * 60)]
    [InlineData(24 * 24 * 60)]
    public void Rejects_a_time_of_day_outside_the_day(int minutes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => GameTime.FromTimeOfDay(TimeSpan.FromMinutes(minutes)));
    }

    [Fact]
    public void Accepts_the_last_second_of_the_day()
    {
        Assert.Equal("23:59:59", GameTime.FromTimeOfDay(new TimeSpan(23, 59, 59)).ToString());
    }

    [Theory]
    [InlineData(8, 0, 90, "09:30:00")]
    [InlineData(23, 30, 60, "00:30:00")]
    [InlineData(0, 30, -60, "23:30:00")]
    [InlineData(10, 0, 49 * 60, "11:00:00")]
    [InlineData(10, 0, -49 * 60, "09:00:00")]
    public void Adds_durations_and_wraps_around_midnight(int hour, int minute, int addedMinutes, string expected)
    {
        GameTime result = GameTime.At(hour, minute).Add(TimeSpan.FromMinutes(addedMinutes));

        Assert.Equal(expected, result.ToString());
    }
}