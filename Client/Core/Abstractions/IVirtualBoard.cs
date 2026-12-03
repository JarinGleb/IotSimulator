using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Abstractions
{
    public interface IVirtualBoard
    {
        string Id { get; }
        bool IsRunning { get; }
        IEnumerable<IVirtualSensor> Sensors { get; }
        void AttachSensor(IVirtualSensor sensor);
        void DetachSensor(Guid sensorId);

        void SetCommunicationStrategy(ICommunicationStrategy strategy);

        Task StartAsync(CancellationToken cancellationToken = default);
        Task StopAsync();
    }
}
