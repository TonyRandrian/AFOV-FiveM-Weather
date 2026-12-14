using System;

namespace Afov.Weather.Core.Common;

internal static class Guard
{

    public static T NotNull<T>(T? value, string paramName)
        where T : class
    {
        return value ?? throw new ArgumentNullException(paramName);
    }

    public static string NotBlank(string? value, string paramName)
    {
        return string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Value must not be empty.", paramName)
            : value!;
    }

    public static float Finite(float value, string paramName)
    {
        return float.IsNaN(value) || float.IsInfinity(value)
            ? throw new ArgumentOutOfRangeException(paramName, value, "Value must be a finite number.")
            : value;
    }

    public static float NotNegative(float value, string paramName)
    {
        return !(value >= 0f) || float.IsInfinity(value)
            ? throw new ArgumentOutOfRangeException(paramName, value, "Value must be a finite positive number.")
            : value;
    }
}