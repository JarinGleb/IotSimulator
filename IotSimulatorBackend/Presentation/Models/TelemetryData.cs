using Emulator.Core.Models;

namespace IotSimulatorBackend.Presentation.Models
{
    public record TelemetryData(
        Guid DeviceId,
        IReadOnlyList<SensorReading> Readings,
        DateTime Timestamp
    );
}
