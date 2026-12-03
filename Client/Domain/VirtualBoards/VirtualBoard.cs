using Emulator.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Domain.VirtualBoards
{
    public class VirtualBoard : IVirtualBoard
    {
        public string Id { get; }
        public bool IsRunning { get; }
        private readonly List<IVirtualSensor> _sensors = new();
        public IEnumerable<IVirtualSensor> Sensors => _sensors;
        private ICommunicationStrategy _communucationStrategy;

        public VirtualBoard(ICommunicationStrategy communicationStrategy, bool IsRunning = true)
        {
            _communucationStrategy = communicationStrategy;
            this.IsRunning = IsRunning;
        }

        public void AttachSensor(IVirtualSensor sensor)
        {
            _sensors.Append(sensor);
        }
        public void DetachSensor(Guid sensorId)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == sensorId);
            if (sensor != null)
            {
                _sensors.Remove(sensor);
            }
        }

        public void SetCommunicationStrategy(ICommunicationStrategy communucationStrategy)
        {
            _communucationStrategy = communucationStrategy;
        }

        public Task StartAsync(CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }
        public Task StopAsync()
        {
            return Task.CompletedTask;
        }
    }
}
