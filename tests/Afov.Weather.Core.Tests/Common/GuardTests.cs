using Afov.Weather.Core.Common;

namespace Afov.Weather.Core.Tests.Common;

public class GuardTests
{

    [Fact]
    public void NotNull_returns_the_value()
    {
        object value = new();

        Assert.Same(value, Guard.NotNull(value, "value"));
    }

    [Fact]
    public void NotNull_rejects_null_and_names_the_parameter()
    {
        ArgumentNullException error = Assert.Throws<ArgumentNullException>(() => Guard.NotNull<object>(null, "value"));

        Assert.Equal("value", error.ParamName);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void NotBlank_rejects_empty_text(string value)
    {
        Assert.Throws<ArgumentException>(() => Guard.NotBlank(value, "value"));
    }

    [Fact]
    public void NotBlank_rejects_null()
    {
        Assert.Throws<ArgumentException>(() => Guard.NotBlank(null, "value"));
    }

    [Theory]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    [InlineData(float.NegativeInfinity)]
    public void Finite_rejects_values_that_are_not_numbers(float value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.Finite(value, "value"));
    }

    [Fact]
    public void Finite_accepts_negative_numbers()
    {
        Assert.Equal(-12.5f, Guard.Finite(-12.5f, "value"));
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(float.NaN)]
    [InlineData(float.PositiveInfinity)]
    public void NotNegative_rejects_negative_and_invalid_values(float value)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Guard.NotNegative(value, "value"));
    }

    [Theory]
    [InlineData(0f)]
    [InlineData(3f)]
    public void NotNegative_accepts_zero_and_positive_values(float value)
    {
        Assert.Equal(value, Guard.NotNegative(value, "value"));
    }
}