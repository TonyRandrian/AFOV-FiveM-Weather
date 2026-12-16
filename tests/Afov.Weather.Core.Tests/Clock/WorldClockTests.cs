using Afov.Weather.Core.Clock;

namespace Afov.Weather.Core.Tests.Clock;

public class WorldClockTests
{
    private static readonly ClockSettings TwoHourDay = new(TimeSpan.FromHours(2), GameTime.At(8));


    [Fact]
    public void Starts_at_the_given_time()
    {
        WorldClock clock = new(TwoHourDay, GameTime.At(8));

        Assert.Equal(GameTime.At(8), clock.Now);
    }

    [Fact]
    public void Advances_at_the_configured_speed()
    {
        WorldClock clock = new(TwoHourDay, GameTime.At(8));

        GameTime now = clock.Advance(TimeSpan.FromMinutes(10));

        Assert.Equal(GameTime.At(10), now);
        Assert.Equal(GameTime.At(10), clock.Now);
    }

    [Fact]
    public void Wraps_around_midnight()
    {
        WorldClock clock = new(TwoHourDay, GameTime.At(23));

        clock.Advance(TimeSpan.FromMinutes(10));

        Assert.Equal(GameTime.At(1), clock.Now);
    }

    [Fact]
    public void Many_small_steps_give_the_same_time_as_one_big_step()
    {
        WorldClock stepByStep = new(TwoHourDay, GameTime.At(6));
        WorldClock oneStep = new(TwoHourDay, GameTime.At(6));

        for (int i = 0; i < 3600; i++)
            stepByStep.Advance(TimeSpan.FromSeconds(1));

        oneStep.Advance(TimeSpan.FromHours(1));

        Assert.Equal(oneStep.Now.ToString(), stepByStep.Now.ToString());
    }

    [Fact]
    public void Rejects_a_negative_elapsed_time()
    {
        WorldClock clock = new(TwoHourDay, GameTime.At(8));

        Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(TimeSpan.FromSeconds(-1)));
    }

    [Fact]
    public void Requires_settings()
    {
        Assert.Throws<ArgumentNullException>(() => new WorldClock(null!, GameTime.At(8)));
    }
}