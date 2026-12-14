using System;

namespace Afov.Weather.Core.Common;

public interface ILogger
{
    void Info(string message);
    void Warning(string message);
    void Error(string message, Exception? exception = null);
}
