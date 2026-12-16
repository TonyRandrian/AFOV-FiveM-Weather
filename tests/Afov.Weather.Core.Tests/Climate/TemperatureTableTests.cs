using Afov.Weather.Core.Climate;
using Afov.Weather.Core.Clock;
using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Climate;

public class TemperatureTableTests
{
    private static readonly HourRange[] DaySlots = [new(0, 6), new(6, 12), new(12, 18), new(18, 24)];


    [Theory]
    [InlineData(3, 0, 18f)]
    [InlineData(9, 0, 24f)]
    [InlineData(15, 0, 32f)]
    [InlineData(21, 0, 24f)]
    public void Gives_the_matrix_value_at_the_middle_of_each_range(int hour, int minute, float expected)
    {
        TemperatureTable table = new(FullDay(WeatherType.ExtraSunny, 18f, 24f, 32f, 24f));

        Assert.Equal(expected, table.CelsiusAt(WeatherState.Steady(WeatherType.ExtraSunny), GameTime.At(hour, minute)), 3);
    }

    [Theory]
    [InlineData(6, 0, 21f)]
    [InlineData(12, 0, 28f)]
    [InlineData(4, 30, 19.5f)]
    [InlineData(5, 59, 20.98f)]
    public void Moves_linearly_between_two_middles(int hour, int minute, float expected)
    {
        TemperatureTable table = new(FullDay(WeatherType.ExtraSunny, 18f, 24f, 32f, 24f));

        Assert.Equal(expected, table.CelsiusAt(WeatherState.Steady(WeatherType.ExtraSunny), GameTime.At(hour, minute)), 2);
    }

    [Theory]
    [InlineData(0, 0, 21f)]
    [InlineData(23, 0, 22f)]
    [InlineData(1, 0, 20f)]
    public void Moves_linearly_across_midnight(int hour, int minute, float expected)
    {
        TemperatureTable table = new(FullDay(WeatherType.ExtraSunny, 18f, 24f, 32f, 24f));

        Assert.Equal(expected, table.CelsiusAt(WeatherState.Steady(WeatherType.ExtraSunny), GameTime.At(hour, minute)), 3);
    }

    [Fact]
    public void A_single_range_gives_the_same_temperature_all_day()
    {
        List<TemperatureEntry> entries = FullDay().Where(entry => entry.Weather != WeatherType.Smog).ToList();
        entries.Add(new TemperatureEntry(WeatherType.Smog, new HourRange(0, 24), 17f));
        TemperatureTable table = new(entries);

        Assert.Equal(17f, table.CelsiusAt(WeatherState.Steady(WeatherType.Smog), GameTime.At(2)), 3);
        Assert.Equal(17f, table.CelsiusAt(WeatherState.Steady(WeatherType.Smog), GameTime.At(20)), 3);
    }

    [Fact]
    public void Mixes_both_weathers_during_a_transition()
    {
        TemperatureTable table = new(FullDay(WeatherType.ExtraSunny, 18f, 24f, 32f, 24f));
        WeatherState transition = new(WeatherType.ExtraSunny, WeatherType.Clear, 0.25f);

        Assert.Equal(29f, table.CelsiusAt(transition, GameTime.At(15)), 3);
    }

    [Fact]
    public void A_steady_weather_gives_its_own_temperature()
    {
        TemperatureTable table = new(FullDay(WeatherType.ExtraSunny, 18f, 24f, 32f, 24f));

        Assert.Equal(32f, table.CelsiusAt(WeatherState.Steady(WeatherType.ExtraSunny), GameTime.At(15)), 3);
        Assert.Equal(20f, table.CelsiusAt(new WeatherState(WeatherType.ExtraSunny, WeatherType.Clear, 1f), GameTime.At(15)), 3);
    }

    [Fact]
    public void Counts_every_entry()
    {
        TemperatureTable table = new(FullDay());

        Assert.Equal(Enum.GetValues<WeatherType>().Length * DaySlots.Length, table.Count);
    }

    [Fact]
    public void Rejects_a_weather_without_any_entry()
    {
        List<TemperatureEntry> entries = FullDay().Where(entry => entry.Weather != WeatherType.Blizzard).ToList();

        ArgumentException error = Assert.Throws<ArgumentException>(() => new TemperatureTable(entries));
        Assert.Contains("BLIZZARD", error.Message);
    }

    [Fact]
    public void Rejects_a_gap_in_the_day()
    {
        List<TemperatureEntry> entries = FullDay()
            .Where(entry => !(entry.Weather == WeatherType.Rain && entry.Hours.FromHour == 12))
            .ToList();

        ArgumentException error = Assert.Throws<ArgumentException>(() => new TemperatureTable(entries));
        Assert.Contains("RAIN", error.Message);
    }

    [Fact]
    public void Rejects_overlapping_ranges()
    {
        List<TemperatureEntry> entries = FullDay();
        entries.Add(new TemperatureEntry(WeatherType.Clear, new HourRange(10, 14), 22f));

        Assert.Throws<ArgumentException>(() => new TemperatureTable(entries));
    }

    // A complete table where every weather has 4 slots. The given weather gets
    // the given values, the others get 20 °C everywhere.
    private static List<TemperatureEntry> FullDay(WeatherType? weather = null, params float[] values)
    {
        List<TemperatureEntry> entries = [];

        foreach (WeatherType type in Enum.GetValues<WeatherType>())
        {
            for (int slot = 0; slot < DaySlots.Length; slot++)
            {
                float celsius = type == weather ? values[slot] : 20f;
                entries.Add(new TemperatureEntry(type, DaySlots[slot], celsius));
            }
        }

        return entries;
    }
}