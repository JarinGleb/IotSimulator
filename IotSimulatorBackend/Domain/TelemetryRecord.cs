using Emulator.Core.Models;
using IotSimulatorBackend.Presentation.Models;

namespace IotSimulatorBackend.Domain
{
    public class TelemetryRecord
    {
        public Guid Id { get; set; }
        public TelemetryData TelemetryData { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public TelemetryRecord(Guid id, TelemetryData telemetryData)
        {
            Id = id;
            TelemetryData = telemetryData;
            CreatedAt = DateTime.UtcNow;
        }
    }
}
