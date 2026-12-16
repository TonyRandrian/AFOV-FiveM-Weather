using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WeatherPatternTests
{

    [Theory]
    [InlineData(0.0, WeatherType.Clear)]
    [InlineData(0.74, WeatherType.Clear)]
    [InlineData(0.75, WeatherType.Clouds)]
    [InlineData(0.99, WeatherType.Clouds)]
    public void Picks_each_successor_according_to_its_weight(double roll, WeatherType expected)
    {
        WeatherPattern pattern = Pattern(
            (WeatherType.Clear, [(WeatherType.Clear, 3), (WeatherType.Clouds, 1)]),
            (WeatherType.Clouds, [(WeatherType.Clear, 1)]));

        Assert.True(pattern.TryPickNext(WeatherType.Clear, roll, out WeatherType next));
        Assert.Equal(expected, next);
    }

    [Fact]
    public void A_weather_without_successors_is_kept()
    {
        WeatherPattern pattern = Pattern((WeatherType.Clear, [(WeatherType.Clear, 1)]));

        Assert.False(pattern.TryPickNext(WeatherType.Xmas, 0.5, out WeatherType next));
        Assert.Equal(WeatherType.Xmas, next);
    }

    [Fact]
    public void Rejects_a_weight_below_one()
    {
        Assert.Throws<ArgumentException>(() => Pattern((WeatherType.Clear, [(WeatherType.Clear, 0)])));
    }

    [Fact]
    public void Rejects_a_weather_without_successor()
    {
        Assert.Throws<ArgumentException>(() => Pattern((WeatherType.Clear, [])));
    }

    [Fact]
    public void Rejects_a_successor_that_could_never_be_left()
    {
        ArgumentException error = Assert.Throws<ArgumentException>(
            () => Pattern((WeatherType.Clear, [(WeatherType.Rain, 1)])));

        Assert.Contains("RAIN", error.Message);
    }

    [Theory]
    [InlineData(-0.1)]
    [InlineData(1.0)]
    [InlineData(double.NaN)]
    public void Rejects_a_roll_outside_zero_and_one(double roll)
    {
        WeatherPattern pattern = Pattern((WeatherType.Clear, [(WeatherType.Clear, 1)]));

        Assert.Throws<ArgumentOutOfRangeException>(() => pattern.TryPickNext(WeatherType.Clear, roll, out _));
    }

    internal static WeatherPattern Pattern(params (WeatherType Weather, (WeatherType Next, int Weight)[] Successors)[] entries)
    {
        Dictionary<WeatherType, IReadOnlyDictionary<WeatherType, int>> successors = new();

        foreach ((WeatherType weather, (WeatherType Next, int Weight)[] next) in entries)
            successors[weather] = next.ToDictionary(successor => successor.Next, successor => successor.Weight);

        return new WeatherPattern(successors);
    }
}