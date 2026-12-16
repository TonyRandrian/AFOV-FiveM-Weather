using Afov.Weather.Core.Climate;

namespace Afov.Weather.Core.Tests.Climate;

public class HourRangeTests
{

    [Theory]
    [InlineData(-1, 6)]
    [InlineData(24, 25)]
    [InlineData(6, 6)]
    [InlineData(12, 6)]
    [InlineData(18, 25)]
    public void Rejects_invalid_ranges(int fromHour, int toHour)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => new HourRange(fromHour, toHour));
    }

    [Fact]
    public void Includes_from_hour_and_excludes_to_hour()
    {
        HourRange morning = new(6, 12);

        Assert.False(morning.Contains(5));
        Assert.True(morning.Contains(6));
        Assert.True(morning.Contains(11));
        Assert.False(morning.Contains(12));
    }
}