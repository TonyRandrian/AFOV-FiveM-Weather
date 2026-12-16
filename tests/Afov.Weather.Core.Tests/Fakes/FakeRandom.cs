using Afov.Weather.Core.Common;

namespace Afov.Weather.Core.Tests.Fakes;

// Returns the given values in order, then repeats the last one.
public sealed class FakeRandom : IRandom
{
    private readonly double[] _values;
    private int _index;

    public FakeRandom(params double[] values)
    {
        _values = values.Length > 0 ? values : [0d];
    }

    public double NextDouble()
    {
        double value = _values[Math.Min(_index, _values.Length - 1)];
        _index++;
        return value;
    }
}