using Microsoft.VisualBasic;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Abstractions
{
    public interface IVirtualBoard
    {
        Guid Id { get; }
        bool IsRunning { get; }
        IEnumerable<IVirtualSensor> Sensors { get; }
        IVirtualBoard  AttachSensor(IVirtualSensor sensor);
        IVirtualBoard  DetachSensor(Guid sensorId);

        void SetCommunicationStrategy(ICommunicationStrategy strategy);

        Task StartAsync(CancellationToken cancellationToken = default);
        Task StopAsync();
    }
}
