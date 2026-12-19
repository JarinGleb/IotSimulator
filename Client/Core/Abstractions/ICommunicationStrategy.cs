using Emulator.Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Emulator.Core.Abstractions
{
    public interface ICommunicationStrategy
    {
        Task SendTelemetryAsync(TelemetryData telemetryData, CancellationToken cancellationToken);
    }
}
