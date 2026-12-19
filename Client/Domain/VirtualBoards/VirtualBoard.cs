using Emulator.Core.Abstractions;
using System;
using System.Collections.Generic;
using System.Text;
using Emulator.Core.Models;
using Emulator.Infrastructure;

namespace Emulator.Domain.VirtualBoards
{
    public class VirtualBoard : IVirtualBoard
    {
        public Guid Id { get; }
        public bool IsRunning { get; }
        private readonly List<IVirtualSensor> _sensors = new();
        public IEnumerable<IVirtualSensor> Sensors => _sensors;
        private ICommunicationStrategy _communicationStrategy;

        public VirtualBoard(Guid Id, ICommunicationStrategy communicationStrategy, bool isRunning = true)
        {
            _communicationStrategy = communicationStrategy;
            this.Id = Id;
            this.IsRunning = isRunning;
        }

        public IVirtualBoard AttachSensor(IVirtualSensor sensor)
        {
            _sensors.Add(sensor);
            return this;
            
        }
        public IVirtualBoard DetachSensor(Guid sensorId)
        {
            var sensor = _sensors.FirstOrDefault(s => s.Id == sensorId);
            if (sensor != null)
            {
                _sensors.Remove(sensor);
            }
            return this;
        }

        public void SetCommunicationStrategy(ICommunicationStrategy communucationStrategy)
        {
            _communicationStrategy = communucationStrategy;
        }

        public virtual async Task StartAsync(CancellationToken cancellationToken = default)
        {
            await using var batcher = new TelemetryBatcher<SensorReading>(
                maxBufferSize: 1000,
                batchSize: 50,
                flushInterval: TimeSpan.FromSeconds(3),
                async (batch, ct) =>
                {
                    await _communicationStrategy.SendTelemetryAsync(
                        new TelemetryData(Id, batch, DateTime.UtcNow), 
                        ct
                    );
                });
            
            using var pollingTimer = new PeriodicTimer(TimeSpan.FromSeconds(1));

            try
            {
                while (await pollingTimer.WaitForNextTickAsync(cancellationToken))
                {
                    foreach (var sensor in _sensors)
                    {
                        var reading = sensor.Read();
                        batcher.Enqueue(reading);
                    }
                }
            }
            catch (OperationCanceledException)
            {
                
            }
        }
        public virtual Task StopAsync()
        {
            return Task.CompletedTask;
        }
    }
}
