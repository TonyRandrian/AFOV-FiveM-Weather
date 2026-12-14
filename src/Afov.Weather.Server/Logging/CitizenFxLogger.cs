using System;

using Afov.Weather.Core.Common;

using CitizenFX.Core;

namespace Afov.Weather.Server.Logging;

public sealed class CitizenFxLogger : ILogger
{
    private const string Prefix = "[afov-weather]";
    private const string Yellow = "^3";
    private const string Red = "^1";
    private const string ResetColor = "^7";


    public void Info(string message)
    {
        Debug.WriteLine($"{Prefix} {message}");
    }

    public void Warning(string message)
    {
        Debug.WriteLine($"{Yellow}{Prefix} WARNING {message}{ResetColor}");
    }

    public void Error(string message, Exception? exception = null)
    {
        string details = exception is null ? string.Empty : Environment.NewLine + exception;
        Debug.WriteLine($"{Red}{Prefix} ERROR {message}{details}{ResetColor}");
    }
}
