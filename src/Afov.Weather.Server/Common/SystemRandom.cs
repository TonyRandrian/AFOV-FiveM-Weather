using System;

using Afov.Weather.Core.Common;

namespace Afov.Weather.Server.Common;

public sealed class SystemRandom : IRandom
{
    private readonly Random _random = new();


    public double NextDouble()
    {
        return _random.NextDouble();
    }
}
