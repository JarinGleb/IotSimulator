using Emulator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Abstractions
{
    public interface IVirtualSensor
    {
        Guid Id { get; }
        string Name { get; }
        string SensorType { get; }
        bool IsEnabled { get; set; }

        SensorReading Read();
    }
}
