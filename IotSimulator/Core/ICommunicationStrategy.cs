using IotSimulator.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace IotSimulator.Core
{
    public interface ICommunicationStrategy
    {
        Task ConnectAsync();

        Task SendTelemetryAsync(TelemetryData telemetryData);
    }
}
