using System;

using Afov.Weather.Core.Clock;

using Newtonsoft.Json;

namespace Afov.Weather.Server.Configuration.Json;

internal sealed class ClockJson
{
    [JsonProperty(Required = Required.Always)]
    public TimeSpan DayDuration { get; set; }


    public ClockSettings ToSettings()
    {
        return new ClockSettings(DayDuration);
    }
}
