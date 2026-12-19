using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Domain.VirtualSensors
{
    public class TemperatureSensor : VirtualSensor
    {
        private readonly double _min;
        private readonly double _max;

        public override string SensorType => "Temperature";

        public TemperatureSensor(Guid id, string name, double min = 18.0, double max = 26.0) : base(id, name)
        {
            _min = min;
            _max = max;
        }

        protected override double GenerateValue()
        {
            return Random.Shared.NextDouble() * (_max - _min) + _min;
        }
    }
}
