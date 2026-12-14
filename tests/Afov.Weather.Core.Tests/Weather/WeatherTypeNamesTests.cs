using Afov.Weather.Core.Weather;

namespace Afov.Weather.Core.Tests.Weather;

public class WeatherTypeNamesTests
{

    [Fact]
    public void Every_weather_type_has_a_game_name_that_parses_back()
    {
        foreach (WeatherType weather in Enum.GetValues<WeatherType>())
        {
            string gameName = WeatherTypeNames.ToGameName(weather);

            Assert.True(WeatherTypeNames.TryParse(gameName, out WeatherType parsed));
            Assert.Equal(weather, parsed);
        }
    }

    [Theory]
    [InlineData("RAIN_HALLOWEEN", WeatherType.RainHalloween)]
    [InlineData("extrasunny", WeatherType.ExtraSunny)]
    [InlineData(" Thunder ", WeatherType.Thunder)]
    public void Parses_game_names_ignoring_case_and_spaces(string gameName, WeatherType expected)
    {
        Assert.True(WeatherTypeNames.TryParse(gameName, out WeatherType parsed));
        Assert.Equal(expected, parsed);
    }

    [Theory]
    [InlineData("")]
    [InlineData("SUNNY")]
    [InlineData("RainHalloween")]
    public void Rejects_unknown_names(string gameName)
    {
        Assert.False(WeatherTypeNames.TryParse(gameName, out _));
    }

    [Fact]
    public void Rejects_a_missing_name()
    {
        Assert.False(WeatherTypeNames.TryParse(null, out _));
    }
}