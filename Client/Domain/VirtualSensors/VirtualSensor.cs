using System;
using Emulator.Core.Abstractions;
using System.Collections.Generic;
using System.Text;
using Emulator.Core.Models;

namespace Emulator.Domain.VirtualSensors
{
    public abstract class VirtualSensor : IVirtualSensor
    {
        protected VirtualSensor(Guid id, string name, bool isEnabled = true)
        {
            Id = id;
            Name = name;
            IsEnabled = isEnabled;

        }

        public Guid Id { get; }

        public string Name { get; }

        public abstract string SensorType { get; }

        public bool IsEnabled { get; set; }

        public SensorReading Read()
        {
            double rawValue = GenerateValue();

            return new SensorReading(
                Id,
                this.SensorType,
                Math.Round(rawValue, 2),
                DateTime.UtcNow
            );
        }

        protected abstract double GenerateValue();
    }
}
