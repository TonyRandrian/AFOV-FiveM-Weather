using System;
using System.Collections.Generic;
using System.Linq;

namespace Afov.Weather.Core.Weather;

public sealed class WeatherPattern
{
    private readonly Dictionary<WeatherType, KeyValuePair<WeatherType, int>[]> _successors;


    public WeatherPattern(IReadOnlyDictionary<WeatherType, IReadOnlyDictionary<WeatherType, int>> successors)
    {
        if (successors is null)
            throw new ArgumentNullException(nameof(successors));

        _successors = [];

        foreach (KeyValuePair<WeatherType, IReadOnlyDictionary<WeatherType, int>> entry in successors)
        {
            string name = WeatherTypeNames.ToGameName(entry.Key);

            if (entry.Value is null || entry.Value.Count == 0)
                throw new ArgumentException($"Weather '{name}' has no successor.", nameof(successors));

            foreach (KeyValuePair<WeatherType, int> successor in entry.Value)
            {
                if (successor.Value < 1)
                    throw new ArgumentException(
                        $"Weather '{name}': the weight of '{WeatherTypeNames.ToGameName(successor.Key)}' must be at least 1.",
                        nameof(successors));

                /// Every weather the cycle can reach must be able to leave, or the cycle gets stuck
                if (!successors.ContainsKey(successor.Key))
                    throw new ArgumentException(
                        $"Weather '{name}' leads to '{WeatherTypeNames.ToGameName(successor.Key)}', which has no successor.",
                        nameof(successors));
            }

            _successors[entry.Key] = [.. entry.Value];
        }
    }

    public bool TryPickNext(WeatherType current, double roll, out WeatherType next)
    {
        if (!(roll >= 0d && roll < 1d))
            throw new ArgumentOutOfRangeException(nameof(roll), roll, "Roll must be between 0 (included) and 1 (excluded).");

        next = current;

        if (!_successors.TryGetValue(current, out KeyValuePair<WeatherType, int>[]? candidates) || candidates is null)
            return false;

        double target = roll * candidates.Sum(candidate => candidate.Value);
        double cumulated = 0d;

        foreach (KeyValuePair<WeatherType, int> candidate in candidates)
        {
            cumulated += candidate.Value;

            if (target < cumulated)
            {
                next = candidate.Key;
                return true;
            }
        }

        next = candidates[candidates.Length - 1].Key;
        return true;
    }
}
