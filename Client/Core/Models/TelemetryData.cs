using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Models
{
    public record TelemetryData(
        Guid DeviceId,
        IReadOnlyList<SensorReading> Readings,
        DateTime Timestamp
    );
}
