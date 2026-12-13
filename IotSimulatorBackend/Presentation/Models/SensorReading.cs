using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Models
{
    public record SensorReading
    (
        Guid SensorId,
        string SensorType,
        object Value,
        DateTime Timestamp
    );
}
